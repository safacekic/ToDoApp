namespace ToDoAppp.Application.Dtos;

public class TodoStatusDto
{
    public int Total { get; set; }
    public int Completed { get; set; }
    public int Pending { get; set; } //bekleyen
    public int Overdue { get; set; }
    public List<TodoListDto> Items { get; set; } = new();
}

public class TodoListDto
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? DueDate { get; set; }
    public bool IsCompleted { get; set; }
    public bool IsOverdue { get; set; } //gecmis
}

public class DashboardDto
{
    public PerformanceDto Last7Days { get; set; } = new();
    public PerformanceDto Last30Days { get; set; } = new();
    public int Upcoming5Days { get; set; }
    public int OverdueCount { get; set; }
}

public class PerformanceDto
{
    public int Total { get; set; }
    public int Completed { get; set; }
    public int Pending { get; set; }
    public int Overdue { get; set; }
    public double CompletionRate { get; set; }
}
