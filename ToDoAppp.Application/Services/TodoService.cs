using Microsoft.EntityFrameworkCore;
using ToDoAppp.Application.Interfaces;
using ToDoAppp.Domain.Entities;
using ToDoAppp.Infrastructure.Data;
using ToDoAppp.Application.Dtos;
using System.Collections.Generic; // List için eklendi
using System.Linq; // OrderBy, Where, Select gibi metodlar için eklendi
using System.Threading.Tasks; // async/await için eklendi

namespace ToDoAppp.Application.Services;

public class TodoService : ITodoService
{
    private readonly TodoDbContext _context;

    public TodoService(TodoDbContext context)
    {
        _context = context;
    }

    // --- BU METOD DEĞİŞMEDİ ---
    public async Task<List<TodoItem>> GetAllAsync() =>
        await _context.TodoItems.ToListAsync();

    // --- BU METOD DEĞİŞMEDİ ---
    public async Task<TodoItem?> GetByIdAsync(int id) =>
        await _context.TodoItems.FindAsync(id);

    // --- BU METOD DEĞİŞMEDİ ---
    public async Task CreateAsync(TodoItem item)
    {
        _context.TodoItems.Add(item);
        await _context.SaveChangesAsync();
    }

    // --- BU METOD DEĞİŞMEDİ ---
    public async Task UpdateAsync(TodoItem item)
    {
        _context.TodoItems.Update(item);
        await _context.SaveChangesAsync();
    }

    // --- BU METOD DEĞİŞMEDİ ---
    public async Task DeleteAsync(int id)
    {
        var item = await _context.TodoItems.FindAsync(id);
        if (item != null)
        {
            _context.TodoItems.Remove(item);
            await _context.SaveChangesAsync();
        }
    }
    
    // --- BU METOD GÜNCELLENDİ (ANA DEĞİŞİKLİK) ---
    // Artık sortBy ve order parametrelerini alıyor.
    // Sıralama ve mapping işlemleri veritabanı sorgusuna (IQueryable) ekleniyor.
    public async Task<List<TodoItemDto>> GetAllWithStatusAsync(int? statusId, string? sortBy, string? order)
    {
        // 1. Sorguyu IQueryable olarak başlat (Include'lar burada)
        // Sorgu henüz veritabanına GİTMEDİ.
        var query = _context.TodoItems
            .Include(x => x.Status)    // "Include etmek"
            .Include(x => x.Category) // "Include etmek"
            .AsQueryable();

        // 2. Filtreleme
        if (statusId.HasValue)
            query = query.Where(x => x.StatusId == statusId.Value);

        // 3. Sıralama (CONTROLLER'DAN TAŞINAN BLOK)
        // Bu blok artık IQueryable<TodoItem> üzerinde çalışıyor.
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

            _ => sortOrder == "asc" // Varsayılan sıralama
                ? query.OrderBy(x => x.Id)
                : query.OrderByDescending(x => x.Id)
        };

        // 4. DTO'ya Dönüştürme (Mapping)
        // Bu da IQueryable üzerinde yapılır. EF Core bunu anlayıp
        // Sadece DTO için gereken kolonları (SELECT Id, Title, Status.Name...) çeker.
        var dtoQuery = query.Select(t => new TodoItemDto
        {
            Id = t.Id,
            Title = t.Title,
            Description = t.Description,
            CreatedAt = t.CreatedAt,
            StatusId = t.StatusId,
            StatusName = t.Status.Name,
            CategoryId = t.Category != null ? t.Category.Id : 0,
            CategoryName = t.Category != null ? t.Category.Name : ""
        });

        // 5. Sorguyu Çalıştır
        // Filtrelenmiş, sıralanmış ve DTO'ya map'lenmiş sorgu
        // Sadece bu noktada veritabanına gönderilir ve çalıştırılır.
        return await dtoQuery.ToListAsync();
    }


    // --- BU METOD DEĞİŞMEDİ ---
    public async Task<TodoItemDto?> GetByIdWithStatusAsync(int id)
    {
        var todo = await _context.TodoItems
            .Include(t => t.Status)
            .Include(t => t.Category)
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