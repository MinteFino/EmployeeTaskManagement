
using EmployeeTaskManagement.Data;
using EmployeeTaskManagement.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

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

        public IActionResult Index()
        {
            var totalEmployees = _context.Employees.Count();
            var totalTasks = _context.EmployeeTasks.Count();

            var completedTasks = _context.EmployeeTasks
                .Where(task => task.IsCompleted).Count();

            var pendingTasks = _context.EmployeeTasks
                .Where(task => !task.IsCompleted).Count();

            var viewModel = new AdminDashboardViewModel
            {
                TotalEmployees = totalEmployees,
                TotalTasks = totalTasks,
                CompletedTasks = completedTasks,
                PendingTasks = pendingTasks
            };

            return View(viewModel);
        }
    }
}
