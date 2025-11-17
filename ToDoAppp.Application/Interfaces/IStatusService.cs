using ToDoAppp.Domain.Entities;
using System.Collections.Generic;
using ToDoAppp.Application.Dtos;

namespace ToDoAppp.Application.Interfaces
{
    public interface IStatusService
    {
       // IEnumerable<TodoStatus> GetAll();
       Task<IEnumerable<StatusDto>> GetAllAsync(string userId);
        TodoStatus? GetById(int id);
        TodoStatus Add(TodoStatus status);
        TodoStatus Update(int id, TodoStatus status);
        void Delete(int id);
    }
}