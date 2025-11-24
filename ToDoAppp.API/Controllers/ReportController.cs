using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using ToDoAppp.Application.Interfaces;
using ToDoAppp.Application.Services;
using System.Threading.Tasks;

namespace ToDoAppp.API.Controllers;

    [ApiController]
    [Route("api/todos/report")]
    public class ReportController : ControllerBase
    {
        private readonly IReportService _reportService;
        
        
        public ReportController(IReportService reportService)
        {
            _reportService = reportService;
        }
        //son 7 gün
        [HttpGet("last7days")]
        public async Task<IActionResult> GetLast7Days()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();
            
            var data = await _reportService.GetTodosByPeriodAsync(7, userId);
            return Ok(data);
        }
        //son 30
        [HttpGet("last30days")]
        public async Task<IActionResult> GetLast30Days()
        {
            var  userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();
            
            var data = await _reportService.GetTodosByPeriodAsync(30, userId);
            return Ok(data);
        }
        
        //Dashboard
        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboard()
        {
            var  userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();
            
            var data  = await _reportService.GetDashboardAsync(userId);
            return Ok(data);
        }
        
        
        
    }
