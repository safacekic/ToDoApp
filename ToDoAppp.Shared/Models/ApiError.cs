namespace ToDoAppp.Shared.Models;

public class ApiError
{
    public string Code { get; set; } = null!;
    public string Message { get; set; } = null!;
    public string? Detail { get; set; }
}