namespace ToDoAppp.Domain.Entities;
//using ToDoAppp.Infrastructure.Identity;

public class TodoItem
{
    
    public int Id { get; set; } //Oto artn IP
    public string Title { get; set; } = null!;
    public string? Description { get; set; } //Açıklama
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? DueDate { get; set; }  
   
    //Statu ilişki IsCompleted kalktı- Foreign Key
    public int StatusId { get; set; }
    public TodoStatus Status { get; set; } = null!;
    
    //Category Ekleme
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    
    //Kullanıcı
    public string UserId { get; set; } = null!;
   // public AppUser User { get; set; } = null!;


   public bool IsCompleted => StatusId == 3;
   public bool IsOverdue => DueDate.HasValue && DueDate.Value < DateTime.UtcNow && !IsCompleted;

}