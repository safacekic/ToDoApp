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
    
    Task<List<TodoItemDto>> GetAllWithStatusAsync(int? statusId, string? sortBy, string? order);
    Task<TodoItemDto> GetByIdWithStatusAsync(int id);
    
   // Task<List<TodoItemDto>> GetAllWithStatusAsync(int? statusId);
   // Task<TodoItemDto?> GetByIdWithStatusAsync(int id);

}