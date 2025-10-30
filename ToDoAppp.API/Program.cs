using Microsoft.EntityFrameworkCore;
using ToDoAppp.Infrastructure.Data;
using ToDoAppp.Application.Interfaces;
using ToDoAppp.Application.Services;
using ToDoAppp.Domain.Entities;

var builder = WebApplication.CreateBuilder(args);

// DbContext
builder.Services.AddDbContext<TodoDbContext>(options =>
    options.UseNpgsql(
        "Host=localhost;Port=5455;Database=postgres;Username=postgres;Password=postgrespw;TrustServerCertificate=false",
        b => b.MigrationsAssembly("ToDoAppp.Infrastructure")
    )
);
// Services
builder.Services.AddScoped<ITodoService, TodoService>();
builder.Services.AddScoped<IStatusService, StatusService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthorization();
app.UseHttpsRedirection();
app.MapControllers();

// ✅ Runtime migration ve seed işlemi
using (var scope = app.Services.CreateScope())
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
}

app.Run();