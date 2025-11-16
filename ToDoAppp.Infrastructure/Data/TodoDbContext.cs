using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ToDoAppp.Domain.Entities;
using ToDoAppp.Infrastructure.Identity;

namespace ToDoAppp.Infrastructure.Data;

public class TodoDbContext : IdentityDbContext<AppUser>
{
    public TodoDbContext(DbContextOptions<TodoDbContext> options)
        : base(options) {}

    public DbSet<TodoItem> TodoItems { get; set; }
    public DbSet<TodoStatus> TodoStatuses { get; set; }
    public DbSet<Category> Categories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Seed Status
        modelBuilder.Entity<TodoStatus>().HasData(
            new TodoStatus { Id = 1, Name = "Yapılacak" },
            new TodoStatus { Id = 2, Name = "Devam Ediyor" },
            new TodoStatus { Id = 3, Name = "Tamamlandı" }
        );

        // Seed Category
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "İş" },
            new Category { Id = 2, Name = "Kişisel" },
            new Category { Id = 3, Name = "Sağlık" },
            new Category { Id = 4, Name = "Alışveriş" },
            new Category { Id = 5, Name = "Eğitim" }
        );

        // TodoItem config
        modelBuilder.Entity<TodoItem>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedOnAdd();

            entity.HasOne(t => t.Status)
                .WithMany(t => t.TodoItems)
                .HasForeignKey(t => t.StatusId);

            entity.HasOne(t => t.Category)
                .WithMany(t => t.TodoItems)
                .HasForeignKey(t => t.CategoryId);
        });
    }
}