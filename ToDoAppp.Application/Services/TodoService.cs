using Microsoft.EntityFrameworkCore;
using ToDoAppp.Application.Interfaces;
using ToDoAppp.Domain.Entities;
using ToDoAppp.Infrastructure.Data;
using ToDoAppp.Application.Dtos;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ToDoAppp.Application.Services;

public class TodoService : ITodoService
{
    private readonly TodoDbContext _context;

    public TodoService(TodoDbContext context)
    {
        _context = context;
    }

    // --- Tüm görevleri al (Admin veya genel kullanım) ---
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

    // --- Kullanıcıya özel görevler ---
    public async Task<List<TodoItemDto>> GetAllWithStatusByUserAsync(string userId, int? statusId, string? sortBy, string? order)
    {
        var query = _context.TodoItems
            .Include(x => x.Status)
            .Include(x => x.Category)
            .Where(x => x.UserId == userId)
            .AsQueryable();

        if (statusId.HasValue)
            query = query.Where(x => x.StatusId == statusId.Value);

        var sortKey = (sortBy ?? "createdAt").ToLower();
        var sortOrder = (order ?? "desc").ToLower();

        query = sortKey switch
        {
            "title" => sortOrder == "asc"
                ? query.OrderBy(x => x.Title)
                : query.OrderByDescending(x => x.Title),

            "createdat" => sortOrder == "asc"
                ? query.OrderBy(x => x.CreatedAt)
                : query.OrderByDescending(x => x.CreatedAt),

            _ => sortOrder == "asc"
                ? query.OrderBy(x => x.Id)
                : query.OrderByDescending(x => x.Id)
        };

        // EF Core hatası almamak için önce listeyi çekiyoruz
        var todoList = await query.ToListAsync();

        // DTO’ya mapleme
        return todoList.Select(t => new TodoItemDto
        {
            Id = t.Id,
            Title = t.Title,
            Description = t.Description,
            CreatedAt = t.CreatedAt,
            DueDate = t.DueDate,   
            StatusId = t.StatusId,
            StatusName = t.Status.Name,
            CategoryId = t.Category != null ? t.Category.Id : 0,
            CategoryName = t.Category != null ? t.Category.Name : ""
        }).ToList();
    }

    public async Task<TodoItemDto?> GetByIdWithStatusAndUserAsync(int id, string userId)
    {
        var todo = await _context.TodoItems
            .Include(t => t.Status)
            .Include(t => t.Category)
            .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

        if (todo == null) return null;

        return new TodoItemDto
        {
            Id = todo.Id,
            Title = todo.Title,
            Description = todo.Description,
            CreatedAt = todo.CreatedAt,
            DueDate = todo.DueDate,
            StatusId = todo.StatusId,
            StatusName = todo.Status.Name,
            CategoryId = todo.Category != null ? todo.Category.Id : 0,
            CategoryName = todo.Category != null ? todo.Category.Name : ""
        };
    }
    
    // 🔹 Kullanıcıya özel TodoItem entity’sini getir (DTO değil)
    public async Task<TodoItem?> GetByIdAndUserAsync(int id, string userId)
    {
        return await _context.TodoItems
            .Include(t => t.Status)
            .Include(t => t.Category)
            .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
    }


    // --- Genel görevler (Admin veya filtrelenmiş) ---
    public async Task<List<TodoItemDto>> GetAllWithStatusAsync(int? statusId, string? sortBy, string? order)
    {
        var query = _context.TodoItems
            .Include(x => x.Status)
            .Include(x => x.Category)
            .AsQueryable();

        if (statusId.HasValue)
            query = query.Where(x => x.StatusId == statusId.Value);

        var sortKey = (sortBy ?? "createdAt").ToLower();
        var sortOrder = (order ?? "desc").ToLower();

        query = sortKey switch
        {
            "title" => sortOrder == "asc"
                ? query.OrderBy(x => x.Title)
                : query.OrderByDescending(x => x.Title),

            "createdat" => sortOrder == "asc"
                ? query.OrderBy(x => x.CreatedAt)
                : query.OrderByDescending(x => x.CreatedAt),

            _ => sortOrder == "asc"
                ? query.OrderBy(x => x.Id)
                : query.OrderByDescending(x => x.Id)
        };

        var todoList = await query.ToListAsync();

        return todoList.Select(t => new TodoItemDto
        {
            Id = t.Id,
            Title = t.Title,
            Description = t.Description,
            CreatedAt = t.CreatedAt,
            DueDate = t.DueDate,
            StatusId = t.StatusId,
            StatusName = t.Status.Name,
            CategoryId = t.Category != null ? t.Category.Id : 0,
            CategoryName = t.Category != null ? t.Category.Name : ""
        }).ToList();
    }

    public async Task<TodoItemDto> GetByIdWithStatusAsync(int id)
    {
        var todo = await _context.TodoItems
            .Include(t => t.Status)
            .Include(t => t.Category)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (todo == null)
            throw new KeyNotFoundException($"Todo item with Id {id} not found");

        return new TodoItemDto
        {
            Id = todo.Id,
            Title = todo.Title,
            Description = todo.Description,
            CreatedAt = todo.CreatedAt,
            DueDate = todo.DueDate,
            StatusId = todo.StatusId,
            StatusName = todo.Status.Name,
            CategoryId = todo.Category != null ? todo.Category.Id : 0,
            CategoryName = todo.Category != null ? todo.Category.Name : ""
        };
    }
}
