namespace ToDoAppp.Domain.Entities;
using System.Text.Json.Serialization;   
public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    [JsonIgnore]
    public ICollection<TodoItem> TodoItems { get; set; } = new List<TodoItem>();
}