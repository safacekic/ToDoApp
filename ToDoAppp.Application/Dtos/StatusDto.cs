namespace ToDoAppp.Application.Dtos
{
    public class StatusDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public List<SimpleTodoDto> TodoItems { get; set; } = new();
    }

    public class SimpleTodoDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public int StatusId { get; set; }
    }
}