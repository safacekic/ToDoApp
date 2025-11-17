using Microsoft.AspNetCore.Mvc;
using ToDoAppp.Application.Interfaces;
using ToDoAppp.Domain.Entities;
using ToDoAppp.Shared.Helpers;
using ToDoAppp.Application.Dtos;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

[ApiController]
[Route("api/todos")]
[Produces("application/json")]
[Authorize] // Tüm metotlar için yetkilendirme

public class TodosController : ControllerBase
{
    private readonly ITodoService _service;

    public TodosController(ITodoService service)
    {
        _service = service;
    }   

    [HttpGet]
    public async Task<IActionResult> Get(
        [FromQuery] int? statusId,                 
        [FromQuery] string? sortBy = "createdAt",  
        [FromQuery] string? order = "desc"         
    )
    {
        // 🔹 Kullanıcı ID'yi JWT token'dan al
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
            return Unauthorized(ApiResponseHelper.Fail<string>("unauthorized", "Kullanıcı doğrulanamadı"));

        // 🔹 Kullanıcıya özel görevleri al
        var items = await _service.GetAllWithStatusByUserAsync(userId, statusId, sortBy, order);

        return Ok(ApiResponseHelper.SuccessWithData(items));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        // 🔹 Kullanıcı ID
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
            return Unauthorized(ApiResponseHelper.Fail<string>("unauthorized", "Kullanıcı doğrulanamadı"));

        // 🔹 Kullanıcıya özel görev alma
        var item = await _service.GetByIdWithStatusAndUserAsync(id, userId);
        if (item == null)
            return NotFound(ApiResponseHelper.Fail<TodoItem>("not_found", "Bu görev size ait değil veya bulunamadı"));

        return Ok(ApiResponseHelper.SuccessWithData(item));
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] CreateTodoDto dto)
    {
        // 🔹 Kullanıcı ID
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
            return Unauthorized(ApiResponseHelper.Fail<string>("unauthorized", "Kullanıcı doğrulanamadı"));

        var todo = new TodoItem
        {
            Title = dto.Title,
            Description = dto.Description,
            StatusId = dto.StatusId,
            CategoryId = dto.CategoryId,
            CreatedAt = DateTime.UtcNow,
            // 🔹 UserId ekledik
            UserId = userId 
        };

        await _service.CreateAsync(todo);

        return Ok(ApiResponseHelper.SuccessMessage("Başarıyla eklendi"));
    }

   /* [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, [FromBody] UpdateTodoDto dto)
    {
        // 🔹 Kullanıcı ID
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
            return Unauthorized(ApiResponseHelper.Fail<string>("unauthorized", "Kullanıcı doğrulanamadı"));

        // 🔹 Kullanıcıya özel görev kontrol
        var existing = await _service.GetByIdWithStatusAndUserAsync(id, userId);
        if (existing == null)
            return NotFound(ApiResponseHelper.Fail<TodoItem>("not_found", "Bu görev size ait değil veya bulunamadı"));

        var todoToUpdate = new TodoItem
        {
            Id = existing.Id,
            Title = dto.Title,
            Description = dto.Description,
            StatusId = dto.StatusId,
            CategoryId = dto.CategoryId,
            // 🔹 UserId korundu
            UserId = userId
        };

        await _service.UpdateAsync(todoToUpdate);
        return Ok(ApiResponseHelper.SuccessMessage("Güncellendi"));
    }*/
   [HttpPut("{id}")]
   public async Task<IActionResult> Put(int id, [FromBody] UpdateTodoDto dto)
   {
       var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
       if (string.IsNullOrEmpty(userId))
           return Unauthorized(ApiResponseHelper.Fail<string>("unauthorized", "Kullanıcı doğrulanamadı"));

       // 🔹 TodoItem entity'sini kullanıcıya özel olarak getir
       var existing = await _service.GetByIdAndUserAsync(id, userId);
       if (existing == null)
           return NotFound(ApiResponseHelper.Fail<TodoItem>("not_found", "Bu görev size ait değil veya bulunamadı"));

       // 🔹 Mevcut entity üzerinden alanları güncelle
       existing.Title = dto.Title;
       existing.Description = dto.Description;
       existing.StatusId = dto.StatusId;
       existing.CategoryId = dto.CategoryId;

       // 🔹 Servis üzerinden güncelle
       await _service.UpdateAsync(existing);

       return Ok(ApiResponseHelper.SuccessMessage("Güncellendi"));
   }



    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        // 🔹 Kullanıcı ID
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
            return Unauthorized(ApiResponseHelper.Fail<string>("unauthorized", "Kullanıcı doğrulanamadı"));

        // 🔹 Kullanıcıya özel görev kontrol
        var existing = await _service.GetByIdWithStatusAndUserAsync(id, userId);
        if (existing == null)
            return NotFound(ApiResponseHelper.Fail<TodoItem>("not_found", "Bu görev size ait değil veya bulunamadı"));

        await _service.DeleteAsync(id);
        return Ok(ApiResponseHelper.SuccessMessage("Silindi"));
    }

    [HttpPut("status/{id}")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateStatusDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
            return Unauthorized(ApiResponseHelper.Fail<string>("unauthorized", "Kullanıcı doğrulanamadı"));

        // 🔹 Entity'yi kullanıcıya özel olarak getir (DTO değil)
        var existing = await _service.GetByIdAndUserAsync(id, userId);
        if (existing == null)
            return NotFound(ApiResponseHelper.Fail<TodoItem>("not_found", "Bu görev size ait değil veya bulunamadı"));

        // 🔹 Sadece StatusId'yi değiştir
        existing.StatusId = dto.StatusId;

        // 🔹 Servis üzerinden mevcut entity'i güncelle
        await _service.UpdateAsync(existing);

        var response = new
        {
            id = existing.Id,
            statusId = existing.StatusId
        };

        return Ok(ApiResponseHelper.SuccessWithData(response));
    }


    
   /* [HttpPut("status/{id}")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateStatusDto dto)
    {
        // 🔹 Kullanıcı ID
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
            return Unauthorized(ApiResponseHelper.Fail<string>("unauthorized", "Kullanıcı doğrulanamadı"));

        // 🔹 Kullanıcıya özel görev kontrol
        var item = await _service.GetByIdWithStatusAndUserAsync(id, userId);
        if (item == null)
            return NotFound(ApiResponseHelper.Fail<TodoItem>("not_found", "Bu görev size ait değil veya bulunamadı"));

        item.StatusId = dto.StatusId;
        await _service.UpdateAsync(new TodoItem
        {
            Id = item.Id,
            Title = item.Title,
            Description = item.Description,
            StatusId = item.StatusId,
            CategoryId = item.CategoryId,
            UserId = userId
        });

        var response = new
        {
            id = item.Id,
            statusId = item.StatusId
        };

        return Ok(ApiResponseHelper.SuccessWithData(response));
    }*/
}
