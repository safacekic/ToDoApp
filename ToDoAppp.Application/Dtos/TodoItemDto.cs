namespace ToDoAppp.Application.Dtos;
public class TodoItemDto
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? DueDate { get; set; }
    public int StatusId { get; set; }        // sayıyı tutar
    public string StatusName { get; set; } = null!; // yazı olarak statü adı
    
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = null!;
}
