using Microsoft.EntityFrameworkCore;
using ToDoAppp.Application.Interfaces;
using ToDoAppp.Domain.Entities;
using ToDoAppp.Infrastructure.Data;
using ToDoAppp.Application.Dtos;

namespace ToDoAppp.Application.Services;

public class TodoService : ITodoService
{
    private readonly TodoDbContext _context;

    public TodoService(TodoDbContext context)
    {
        _context = context;
    }

    public async Task<List<TodoItem>> GetAllAsync() =>
        await _context.TodoItems.ToListAsync();

    public async Task<TodoItem?> GetByIdAsync(int id) =>
        await _context.TodoItems.FindAsync(id);

    public async Task CreateAsync(TodoItem item)
    {
        _context.TodoItems.Add(item);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(TodoItem item)
    {
        _context.TodoItems.Update(item);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var item = await _context.TodoItems.FindAsync(id);
        if (item != null)
        {
            _context.TodoItems.Remove(item);
            await _context.SaveChangesAsync();
        }
    }
    
    //Yeni metotlar
    
   /* public async Task<List<TodoItemDto>> GetAllWithStatusAsync(int? statusId)
    {
        var query  = _context.TodoItems.AsQueryable();
        
        if (statusId.HasValue)
            query = query.Where(x => x.StatusId == statusId.Value);


        query = query.Include(x => x.Status);
        
        var results = await query.ToListAsync();
        
        return results.Select(t => new TodoItemDto
        {
            Id = t.Id,
            Title = t.Title,
            Description = t.Description,
            CreatedAt = t.CreatedAt,
            StatusId = t.StatusId,
            StatusName = t.Status.Name //  yazı olarak dönüyor
        }).ToList();
    }*/
   
   public async Task<List<TodoItemDto>> GetAllWithStatusAsync(int? statusId)
   {
       var query = _context.TodoItems
           .Include(x => x.Status)
           .Include(x => x.Category) // Category dahil ettik
           .AsQueryable();

       if (statusId.HasValue)
           query = query.Where(x => x.StatusId == statusId.Value);

       var results = await query.ToListAsync();

       return results.Select(t => new TodoItemDto
       {
           Id = t.Id,
           Title = t.Title,
           Description = t.Description,
           CreatedAt = t.CreatedAt,
           StatusId = t.StatusId,
           StatusName = t.Status.Name,
           CategoryId = t.Category != null ? t.Category.Id : 0,
           CategoryName = t.Category != null ? t.Category.Name : ""
       }).ToList();
   }


    public async Task<TodoItemDto?> GetByIdWithStatusAsync(int id)
    {
        var todo = await _context.TodoItems
            .Include(t => t.Status)
            .Include(t=>t.Category)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (todo == null) return null;

        return new TodoItemDto
        {
            Id = todo.Id,
            Title = todo.Title,
            Description = todo.Description,
            CreatedAt = todo.CreatedAt,
            StatusId = todo.StatusId,
            StatusName = todo.Status.Name,
            CategoryId = todo.Category.Id,
            CategoryName = todo.Category.Name
        };
        
    }
    
}