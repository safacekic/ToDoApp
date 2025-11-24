namespace ToDoAppp.Application.Dtos
{
    public class UpdateTodoDto
    {
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public int StatusId { get; set; }
        public int CategoryId { get; set; }
        public DateTime? DueDate { get; set; }
    }
}