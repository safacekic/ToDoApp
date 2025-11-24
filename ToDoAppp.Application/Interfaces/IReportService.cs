using ToDoAppp.Application.Dtos;    
using System.Threading.Tasks;
namespace ToDoAppp.Application.Interfaces
{
    public interface IReportService
    {
        // son x günlük görevler ve statü özeti
        Task<TodoStatusDto> GetTodosByPeriodAsync(int days, string userId);
        
        // Dashboard
        Task<DashboardDto> GetDashboardAsync(string userId);
    }
}

