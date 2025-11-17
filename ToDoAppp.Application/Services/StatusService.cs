using ToDoAppp.Application.Interfaces;
using ToDoAppp.Domain.Entities;
using ToDoAppp.Infrastructure.Data;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;              // 🔹 Include() ve ToListAsync() için eklendi
using ToDoAppp.Application.Dtos;
using System.Threading.Tasks;                     // 🔹 async/await için eklendi


namespace ToDoAppp.Application.Services
{
    public class StatusService : IStatusService
    {
        private readonly TodoDbContext _context;

        public StatusService(TodoDbContext context)
        {
            _context = context;
        }
/*
        public IEnumerable<TodoStatus> GetAll()
        {
            return _context.Set<TodoStatus>().ToList();
        }
*/
        public async Task<IEnumerable<StatusDto>> GetAllAsync(string userId)
        {
            // 🔹 EF Core ile Status ve ilişkili TodoItem'ları alıyoruz
            var statuses = await _context.TodoStatuses
                .Include(s => s.TodoItems)
                .ToListAsync();

            // 🔹 Veritabanı nesnelerini (entities) DTO'ya dönüştürüyoruz
            var result = statuses.Select(s => new StatusDto
            {
                Id = s.Id,
                Name = s.Name,
                TodoItems = s.TodoItems.Where(t=>t.UserId.ToString()==userId).Select(t=>new SimpleTodoDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    Description = t.Description,
                    CreatedAt = t.CreatedAt,
                    StatusId = t.StatusId
                }).ToList()
            });

            // 🔹 Sonuç artık sade: sadece Status ve TodoItem bilgileri
            return result;
        }

        public TodoStatus? GetById(int id)
        {
            return _context.Set<TodoStatus>().Find(id);
        }

        public TodoStatus Add(TodoStatus status)
        {
            _context.Set<TodoStatus>().Add(status);
            _context.SaveChanges();
            return status;
        }

        public TodoStatus Update(int id, TodoStatus status)
        {
            var existing = _context.Set<TodoStatus>().Find(id);
            if (existing == null)
                throw new KeyNotFoundException("Status not found");

            existing.Name = status.Name;
            _context.SaveChanges();
            return existing;
        }

        public void Delete(int id)
        {
            var status = _context.Set<TodoStatus>().Find(id);
            if (status != null)
            {
                _context.Set<TodoStatus>().Remove(status);
                _context.SaveChanges();
            }
        }
    }
}