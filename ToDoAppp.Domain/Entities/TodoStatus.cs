namespace ToDoAppp.Domain.Entities;

public class TodoStatus
{
    public int Id { get; set; }
    public string Name { get; set; } = null!; // Örn: "Pending", "In Progress", "Completed"

    // Navigation
    public ICollection<TodoItem>? TodoItems { get; set; }
}