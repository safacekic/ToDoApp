using ToDoAppp.Domain.Entities;
using ToDoAppp.Application.Dtos;
namespace ToDoAppp.Application.Interfaces;

public interface ITodoService
{
    Task<List<TodoItem>> GetAllAsync();
    Task<TodoItem?> GetByIdAsync(int id);
    Task CreateAsync(TodoItem item);
    Task UpdateAsync(TodoItem item);
    Task DeleteAsync(int id);
    
    Task<TodoItem?> GetByIdAndUserAsync(int id, string userId);

    Task<List<TodoItemDto>> GetAllWithStatusAsync(int? statusId, string? sortBy, string? order);
    Task<TodoItemDto> GetByIdWithStatusAsync(int id);
    
   // Task<List<TodoItemDto>> GetAllWithStatusAsync(int? statusId);
   // Task<TodoItemDto?> GetByIdWithStatusAsync(int id);

   // 🔹 Kullanıcıya özel metodlar
   Task<List<TodoItemDto>> GetAllWithStatusByUserAsync(string userId, int? statusId, string? sortBy, string? order);
   Task<TodoItemDto?> GetByIdWithStatusAndUserAsync(int id, string userId);

}