namespace ToDoAppp.Shared.Models;
//using System.Text.Json.Serialization;


public class ApiResponse<T>
{
    public bool Success { get; set; }
    public long Timestamp { get; set; }
    public string? Message { get; set; }
    public T? Result { get; set; }
  //  [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] sadece Error gizlemek istersem bunu kullan

    public ApiError? Error { get; set; }
}