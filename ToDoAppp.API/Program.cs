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
using Microsoft.OpenApi.Models; // 🔥 EKLENDİ: Swagger OpenApi namespace

var builder = WebApplication.CreateBuilder(args);

// DbContext
builder.Services.AddDbContext<TodoDbContext>(options =>
    options.UseNpgsql(
        "Host=localhost;Port=5455;Database=todo;Username=postgres;Password=postgrespw;TrustServerCertificate=false",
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
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)
            )
        };
    });

// Services
builder.Services.AddScoped<ITodoService, TodoService>();
builder.Services.AddScoped<IStatusService, StatusService>();
builder.Services.AddScoped<IReportService, ReportService>();

builder.Services.AddControllers()
 .AddJsonOptions(options =>
{
    options.JsonSerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "ToDo API",
        Version = "v1"
    });

    // 🔥 ADD: Swagger JWT Authorize ekleme
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header kullan. 'Bearer {token}' formatında gir.",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });

    // Controller başlıklarını değiştirme
    c.TagActionsBy(api =>
    {
        var controllerName = api.ActionDescriptor.RouteValues["controller"];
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
app.UseHttpsRedirection();

// 🔥 ADD: Authentication middleware
app.UseAuthentication();

app.UseAuthorization();


app.MapControllers();

// Runtime migration
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<TodoDbContext>();
    context.Database.Migrate();
}

app.Run();

//eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiJ0ZXN0QG91dGxvb2suY29tIiwianRpIjoiZWM4N2U5ZjEtYTY0Ny00ZGRhLTk2NTktNDBmNjk2Zjc3NzgxIiwiaHR0cDovL3NjaGVtYXMueG1sc29hcC5vcmcvd3MvMjAwNS8wNS9pZGVudGl0eS9jbGFpbXMvbmFtZWlkZW50aWZpZXIiOiI5MTkwMzIzMC1hYzVlLTRmMzYtOGM3Ni1hNzZlMmUxM2FiNDkiLCJleHAiOjE3NjMzNDAwMjZ9.sEm6tVCpCIdmq3943xTmkgBROv6QFJL5wGDmMdaUwR0
//test@outlook.com Test123!