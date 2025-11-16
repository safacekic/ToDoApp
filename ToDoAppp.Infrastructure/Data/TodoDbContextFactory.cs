using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Design; 

    namespace ToDoAppp.Infrastructure.Data
    {
      public class TodoDbContextFactory : IDesignTimeDbContextFactory<TodoDbContext>
      {
        public TodoDbContext CreateDbContext(string[] args)
        {
          var optionsBuilder = new DbContextOptionsBuilder<TodoDbContext>();

          optionsBuilder.UseNpgsql(
            "Host=localhost;Port=5455;Database=postgres;Username=postgres;Password=postgrespw;TrustServerCertificate=true",
            b => b.MigrationsAssembly("ToDoAppp.Infrastructure")
          );

          return new TodoDbContext(optionsBuilder.Options);
        }
      }
    }
