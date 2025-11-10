using Microsoft.AspNetCore.Mvc;
using ToDoAppp.Application.Interfaces;
using ToDoAppp.Domain.Entities;
using ToDoAppp.Shared.Helpers;

namespace ToDoAppp.API.Controllers
{
    [ApiController]
    [Route("api/statuses")]
    [Produces("application/json")]

    public class StatusController : ControllerBase
    {
        private readonly IStatusService _service;

        public StatusController(IStatusService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var statuses = await _service.GetAllAsync();
            return Ok(ApiResponseHelper.SuccessWithData(statuses));
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var status = _service.GetById(id);
            if (status == null)
                return NotFound(ApiResponseHelper.Fail<TodoStatus>("not_found", "Kayıt bulunamadı"));

            return Ok(ApiResponseHelper.SuccessWithData(status));
        }

        [HttpPost]
        public IActionResult Create([FromBody] TodoStatus status)
        {
            var created = _service.Add(status);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, ApiResponseHelper.SuccessWithData(created));
        }

      /*  [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] TodoStatus status)
        {
            try
            {
                var updated = _service.Update(id, status);
                return Ok(ApiResponseHelper.SuccessWithData(updated));
            }
            catch (KeyNotFoundException)
            {
                return NotFound(ApiResponseHelper.Fail<TodoStatus>("not_found", "Kayıt bulunamadı"));
            }
        }*/
      
      

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _service.Delete(id);
            return Ok(ApiResponseHelper.SuccessMessage("Statü silindi"));
        }
    }
}