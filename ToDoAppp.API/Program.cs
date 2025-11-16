using Microsoft.EntityFrameworkCore;
using ToDoAppp.Infrastructure.Data;
using ToDoAppp.Application.Interfaces;
using ToDoAppp.Application.Services;
using ToDoAppp.Domain.Entities;
using System.Text;
using ToDoAppp.Infrastructure.Identity;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;

var builder = WebApplication.CreateBuilder(args);

// DbContext
builder.Services.AddDbContext<TodoDbContext>(options =>
    options.UseNpgsql(
        "Host=localhost;Port=5455;Database=postgres;Username=postgres;Password=postgrespw;TrustServerCertificate=false",
        b => b.MigrationsAssembly("ToDoAppp.Infrastructure")
    )
);
// 🔥 ADD: Identity
builder.Services.AddIdentity<AppUser, IdentityRole>()
    .AddEntityFrameworkStores<TodoDbContext>()
    .AddDefaultTokenProviders();

// 🔥 ADD: JWT Authentication
builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = "JwtBearer";
        options.DefaultChallengeScheme = "JwtBearer";
    })
    .AddJwtBearer("JwtBearer", options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateAudience = false,
            ValidateIssuer = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes("super-secret-key-123")
            )
        };
    });

// Services
builder.Services.AddScoped<ITodoService, TodoService>();
builder.Services.AddScoped<IStatusService, StatusService>();

//builder.Services.AddControllers();
builder.Services.AddControllers()       // Bu kısımda tüm null ve error kısımlarını body'den kaldırmak için şimdilik sadece error gizlendi.
 .AddJsonOptions(options =>
{
    options.JsonSerializerOptions.DefaultIgnoreCondition =System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "ToDo API",
        Version = "v1"
    });

    // Controller başlıklarını değiştirme
    c.TagActionsBy(api =>
    {
        var controllerName = api.ActionDescriptor.RouteValues["controller"];

        // Manuel çoğullaştırma
        return new[]
        {
            controllerName switch
            {
                "Todo" => "Todos",
                "Status" => "Statuses",
                "Category" => "Categories",
                _ => controllerName
            }
        };
    });

    c.DocInclusionPredicate((_, _) => true);
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

// 🔥 ADD:
app.UseAuthentication();

app.UseAuthorization();

app.UseHttpsRedirection();
app.MapControllers();

app.UseAuthorization();
app.UseHttpsRedirection();
app.MapControllers();

// Runtime migration
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<TodoDbContext>();
    context.Database.Migrate();
}

// ✅ Runtime migration ve seed işlemi
/*using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<TodoDbContext>();

    // 💡 Bu satır eklendi: eksik tablolar varsa oluşturur
    context.Database.Migrate();

    // Seed verileri
    if (!context.Set<TodoStatus>().Any())
    {
        context.Set<TodoStatus>().AddRange(
            new TodoStatus { Name = "To Do" },
            new TodoStatus { Name = "In Progress" },
            new TodoStatus { Name = "Completed" }
        );
        context.SaveChanges();
    }
    if (!context.Set<Category>().Any())
    {
        context.Set<Category>().AddRange(
            new Category { Name = "İş" },
            new Category { Name = "Kişisel" },
            new Category { Name = "Sağlık" },
            new Category { Name = "Alışveriş" },
            new Category { Name = "Eğitim" }
        );
        context.SaveChanges();
    }
}*/

app.Run();