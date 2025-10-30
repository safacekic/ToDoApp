using ToDoAppp.Application.Interfaces;
using ToDoAppp.Domain.Entities;
using ToDoAppp.Infrastructure.Data;
using System.Collections.Generic;
using System.Linq;

namespace ToDoAppp.Application.Services
{
    public class StatusService : IStatusService
    {
        private readonly TodoDbContext _context;

        public StatusService(TodoDbContext context)
        {
            _context = context;
        }

        public IEnumerable<TodoStatus> GetAll()
        {
            return _context.Set<TodoStatus>().ToList();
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