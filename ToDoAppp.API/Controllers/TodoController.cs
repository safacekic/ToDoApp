using Microsoft.AspNetCore.Mvc;
using ToDoAppp.Application.Interfaces;
using ToDoAppp.Domain.Entities;
using ToDoAppp.Shared.Helpers;
using ToDoAppp.Application.Dtos;
using System.Linq;
using System.Threading.Tasks;
using Swashbuckle.AspNetCore.Annotations;

[ApiController]
[Route("api/todos")]
[Produces("application/json")]


public class TodosController : ControllerBase
{
    private readonly ITodoService _service;

    public TodosController(ITodoService service)
    {
        _service = service;
    }   

    // ---------- GET /api/todo?statusId=1&sortBy=createdAt&order=desc ----------
    [HttpGet]
    public async Task<IActionResult> Get(
        [FromQuery] int? statusId,                 // filtreleme: statusId (örnek: 1=Pending)
        [FromQuery] string? sortBy = "createdAt",  // sıralama alanı
        [FromQuery] string? order = "desc"         // sıralama yönü
    )
    {
        var items = await _service.GetAllWithStatusAsync(statusId,sortBy, order);

        // 2) Sıralama
       /* var sortKey = (sortBy ?? "createdAt").ToLower();
        var sortOrder = (order ?? "desc").ToLower();

        items = sortKey switch
        {
            "title" => sortOrder == "asc"
                ? items.OrderBy(x => x.Title).ToList()
                : items.OrderByDescending(x => x.Title).ToList(),

            "createdat" => sortOrder == "asc"
                ? items.OrderBy(x => x.CreatedAt).ToList()
                : items.OrderByDescending(x => x.CreatedAt).ToList(),

            _ => sortOrder == "asc"
                ? items.OrderBy(x => x.Id).ToList()
                : items.OrderByDescending(x => x.Id).ToList()
        };*/

        return Ok(ApiResponseHelper.SuccessWithData(items));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var item = await _service.GetByIdWithStatusAsync(id);
        return item == null
            ? NotFound(ApiResponseHelper.Fail<TodoItem>("not_found", "Kayıt bulunamadı"))
            : Ok(ApiResponseHelper.SuccessWithData(item));
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] CreateTodoDto dto)
    {
        var todo = new TodoItem
        {
            Title = dto.Title,
            Description = dto.Description,
            StatusId = dto.StatusId,
            CategoryId = dto.CategoryId,
            CreatedAt = DateTime.UtcNow
        };

        await _service.CreateAsync(todo);

        return Ok(ApiResponseHelper.SuccessMessage("Başarıyla eklendi"));
    }

    

    
    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, [FromBody] UpdateTodoDto dto)
    {
        var existing = await _service.GetByIdAsync(id);
        if (existing == null)
            return NotFound(ApiResponseHelper.Fail<TodoItem>("not_found", "Kayıt bulunamadı"));

        existing.Title = dto.Title;
        existing.Description = dto.Description;
        existing.StatusId = dto.StatusId; // yeni alan
        existing.CategoryId = dto.CategoryId; //Category ekleme

        await _service.UpdateAsync(existing);
        return Ok(ApiResponseHelper.SuccessMessage("Güncellendi"));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return Ok(ApiResponseHelper.SuccessMessage("Silindi"));
    }

    // Durum değiştirme endpoint'i (örnek: /api/todo/status/5/3 → 5 numaralı görevin statusId=3 yapılır)
   /* [HttpPut("status/{id}/{statusId}")]
    public async Task<IActionResult> ChangeStatus(int id, int statusId)
    {
        var item = await _service.GetByIdAsync(id);
        if (item == null)
            return NotFound(ApiResponseHelper.Fail<TodoItem>("not_found", "Kayıt bulunamadı"));

        item.StatusId = statusId;
        await _service.UpdateAsync(item);

        return Ok(ApiResponseHelper.SuccessMessage("Durum güncellendi"));
    }*/
   
   // Durum güncelleme (RESTful update)
  /* [HttpPut("status/{id}")]
   public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateStatusDto dto)
   {
       var item = await _service.GetByIdAsync(id);
       if (item == null)
           return NotFound(ApiResponseHelper.Fail<TodoItem>("not_found", "Kayıt bulunamadı"));

       item.StatusId = dto.StatusId;
       await _service.UpdateAsync(item);

       return Ok(ApiResponseHelper.SuccessMessage("Durum güncellendi"));
   }
*/
  
  [HttpPut("status/{id}")]
  public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateStatusDto dto)
  {
      // Todo kaydını al
      var item = await _service.GetByIdAsync(id);
      if (item == null)
          return NotFound(ApiResponseHelper.Fail<TodoItem>("not_found", "Kayıt bulunamadı"));

      // StatusId güncelle
      item.StatusId = dto.StatusId;
      await _service.UpdateAsync(item);

      // Minimal response, ekstra DTO kullanmadan
      var response = new
      {
          id = item.Id,
          statusId = item.StatusId,
          //statusName = item.Status.Name
      };

      return Ok(ApiResponseHelper.SuccessWithData(response));
  }

    
}
