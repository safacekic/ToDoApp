using ToDoAppp.Domain.Entities;
using System.Collections.Generic;

namespace ToDoAppp.Application.Interfaces
{
    public interface IStatusService
    {
        IEnumerable<TodoStatus> GetAll();
        TodoStatus? GetById(int id);
        TodoStatus Add(TodoStatus status);
        TodoStatus Update(int id, TodoStatus status);
        void Delete(int id);
    }
}