using EmployeeTaskManagement.Data;
using EmployeeTaskManagement.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTaskManagement.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminDashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminDashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var viewModel = new AdminDashboardViewModel
            {
                TotalEmployees = await _context.Employees.CountAsync(),

                TotalTasks = await _context.EmployeeTasks.CountAsync(),

                CompletedTasks = await _context.EmployeeTasks
                    .CountAsync(task => task.IsCompleted),

                PendingTasks = await _context.EmployeeTasks
                    .CountAsync(task => !task.IsCompleted),

                OverdueTasks = await _context.EmployeeTasks
                    .CountAsync(task => !task.IsCompleted &&
                        task.DueDate.HasValue &&
                        task.DueDate.Value.Date < DateTime.Today)
            };

            return View(viewModel);
        }
    }
}