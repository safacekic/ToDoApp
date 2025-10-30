namespace ToDoAppp.Shared.Models;

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public long Timestamp { get; set; }
    public string? Message { get; set; }
    public T? Result { get; set; }
    public ApiError? Error { get; set; }
}