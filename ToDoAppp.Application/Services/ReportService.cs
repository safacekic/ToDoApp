using Microsoft.EntityFrameworkCore;
using ToDoAppp.Application.Interfaces;
using ToDoAppp.Application.Dtos;
using ToDoAppp.Domain.Entities;
using ToDoAppp.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ToDoAppp.Application.Services;

    public class ReportService : IReportService
    {
        private readonly TodoDbContext _context;

        public ReportService(TodoDbContext context)
        {
            _context = context;
        }
        

        // son x gümlük görevler ve statü özeti
        public async Task<TodoStatusDto> GetTodosByPeriodAsync(int days, string userId)
        {
            var now = DateTime.UtcNow;
            var from = now.AddDays(-days);

            var items = await _context.TodoItems
                .Where(x => x.UserId == userId && x.CreatedAt >= from)
                .ToListAsync();

            return new TodoStatusDto
            {
                Total = items.Count,
                Completed = items.Count(x => x.IsCompleted),
                Pending = items.Count(x => !x.IsCompleted),
                Overdue = items.Count(x => x.IsOverdue),
                Items = items.Select(x => new TodoListDto
                {
                    Id = x.Id,
                    Title = x.Title,
                    Description = x.Description,
                    CreatedAt = x.CreatedAt,
                    DueDate = x.DueDate,
                    IsCompleted = x.IsCompleted,
                    IsOverdue = x.IsOverdue
                }).ToList()

            };
        }

        //Dashboard Verileri
        public async Task<DashboardDto> GetDashboardAsync(string userId)
        {
            var now = DateTime.UtcNow;

            var last7DaysItems = await _context.TodoItems
                .Where(x => x.UserId == userId && x.CreatedAt >= now.AddDays(-7))
                .ToListAsync();

            var last30DaysItems = await _context.TodoItems
                .Where(x => x.UserId == userId && x.CreatedAt >= now.AddDays(-30))
                .ToListAsync();

            var upcoming5Days = await _context.TodoItems
                .CountAsync(x => x.UserId == userId &&
                                 x.DueDate.HasValue &&
                                 x.DueDate.Value >= now &&
                                 x.DueDate.Value <= now.AddDays(5) &&
                                 x.StatusId !=3);//yaklasan 5 gün

            var overdueCount = await _context.TodoItems
                .CountAsync(x => x.UserId == userId && 
                                 x.DueDate.HasValue && x.DueDate.Value < now && 
                                 x.StatusId != 3); //gecikmis gorev

            PerformanceDto MapPerformance(List<TodoItem> items)
            {
                var total = items.Count();
                var completed = items.Count(x => x.IsCompleted);
                var pending = items.Count(x => !x.IsCompleted);
                var overdue = items.Count(x => x.IsOverdue);
                return new PerformanceDto
                {
                    Total = total,
                    Completed = completed,
                    Pending = pending,
                    Overdue = overdue,
                    CompletionRate = total > 0 ? completed * 100.0 / total : 0,
                };
            }

            return new DashboardDto
            {
                Last7Days = MapPerformance(last7DaysItems),
                Last30Days = MapPerformance(last30DaysItems),
                Upcoming5Days = upcoming5Days,
                OverdueCount = overdueCount,
            };
        }
    }
