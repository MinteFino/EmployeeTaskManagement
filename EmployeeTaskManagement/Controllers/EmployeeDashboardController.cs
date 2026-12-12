using EmployeeTaskManagement.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using EmployeeTaskManagement.ViewModels;
using EmployeeTaskManagement.Models;
using Microsoft.Data.SqlClient;

namespace EmployeeTaskManagement.Controllers
{
    [Authorize(Roles = "Employee")]
    public class EmployeeDashboardController : Controller
    {

        private readonly UserManager<IdentityUser> _userManager;
        private readonly ApplicationDbContext _context;

        public EmployeeDashboardController (ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _userManager = userManager;
            _context = context;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LinkAccount()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null || string.IsNullOrEmpty(user.Email))
            {
                return Unauthorized();
            }

            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.Email == user.Email);

            if (employee == null)
            {
                TempData["ErrorMessage"] = "No matching employee record found.";
                return RedirectToAction(nameof(Index));
            }

            if (employee.IdentityUserId != null)
            {
                TempData["ErrorMessage"] = "Your account is already linked.";
                return RedirectToAction(nameof(Index));
            }

            employee.IdentityUserId = user.Id;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Your account was linked successfully!";

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Index(string searchString, string status, string sortOrder)
        {
            var user = await _userManager.GetUserAsync(User);
            if(user == null)
            {
                return Redirect("/Account/Login");
            }

            var employee = await _context.Employees
                .FirstOrDefaultAsync(m => m.IdentityUserId == user.Id);

            if (employee == null)
            {
                ViewBag.NeedsAccountLink = true;

                return View(new EmployeeDashboardViewModel
                {
                    Tasks = new List<EmployeeTask>(),
                    TotalTasks = 0,
                    CompletedTasks = 0,
                    PendingTasks = 0
                });
            }

            var tasks = await _context.EmployeeTasks
                .Where(task => task.AssignedEmployeeId == employee.EmployeeId)
                .ToListAsync();

            if (!string.IsNullOrEmpty(searchString))
            {
                tasks = tasks.Where(task => task.Title.Contains(searchString)).ToList();
            }

            if (status == "Completed")
            {
                tasks = tasks.Where(task => task.IsCompleted).ToList();
            }
            else if (status == "Pending")
            {
                tasks = tasks.Where(Task => !Task.IsCompleted).ToList();
            }
            else if(status == "Overdue")
            {
                tasks = tasks.Where(task => task.DueDate.HasValue && task.DueDate < DateTime.Today && !task.IsCompleted).ToList();
            }

            if (sortOrder == "due_earliest")
            {
                tasks = tasks.OrderBy(task => task.DueDate).ToList();
            }
            else if (sortOrder == "due_latest")
            {
                tasks = tasks.OrderByDescending(task =>task.DueDate).ToList();
            }
            else if(sortOrder == "title_az")
            {
                tasks = tasks.OrderBy(task => task.Title).ToList();
            }
            else if (sortOrder == "title_za")
            {
                tasks = tasks.OrderByDescending(task => task.Title).ToList();
            }

            var totalTasks = tasks.Count;
            var completedTasks = tasks.Count(task => task.IsCompleted);
            var pendingTasks = tasks.Count(task => !task.IsCompleted);

            var viewModel = new EmployeeDashboardViewModel
            {
                Tasks = tasks,
                TotalTasks = totalTasks,
                CompletedTasks = completedTasks,
                PendingTasks = pendingTasks
            };

            ViewBag.SelectedStatus = status;
            ViewBag.SearchString = searchString;
            ViewBag.SelectedSortOrder = sortOrder;

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> CompleteTask(int id)
        {
            var user =  await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Redirect("/Account/Login");
            }

            var employee = await _context.Employees
                .FirstOrDefaultAsync(m => m.IdentityUserId == user.Id);

            if (employee == null)
            {
                return Forbid(); // Access denied
            }

            var task = await _context.EmployeeTasks
                .FirstOrDefaultAsync(task => task.TaskId == id && task.AssignedEmployeeId == employee.EmployeeId);

            if (task == null)
            {
                return NotFound();
            }

            task.IsCompleted = true;
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Details(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Redirect("/Account/Login");
            }

            var employee = await _context.Employees
                .FirstOrDefaultAsync(m => m.IdentityUserId == user.Id);

            if (employee == null)
            {
                return Forbid();
            }

            var task = await _context.EmployeeTasks
                .FirstOrDefaultAsync(task => task.TaskId == id && task.AssignedEmployeeId == employee.EmployeeId);

            if (task == null)
            {
                return NotFound();
            }

            return View(task);
        }

        [HttpPost]

        public async Task<IActionResult> Edit(EmployeeTask task)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Redirect("/Account/Login");
            }

            var employee = await _context.Employees
                .FirstOrDefaultAsync(m =>m.IdentityUserId == user.Id);
            if (employee == null)
            {
                return Forbid();
            }

            var existingTask = await _context.EmployeeTasks
                .FirstOrDefaultAsync(t => t.TaskId == task.TaskId && t.AssignedEmployeeId == employee.EmployeeId);

            if (existingTask == null)
            {
                return NotFound();
            }

            existingTask.Title = task.Title;
            existingTask.Description = task.Description;
            existingTask.DueDate = task.DueDate;

            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit (int id)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Redirect("/Account/Login");
            }

            var employee = await _context.Employees
                .FirstOrDefaultAsync(m => m.IdentityUserId == user.Id);

            if (employee == null)
            {
                return Forbid();
            }

            var task = await _context.EmployeeTasks
                .FirstOrDefaultAsync(task => task.TaskId == id && task.AssignedEmployeeId == employee.EmployeeId);

            if (task == null)
            {
                return NotFound();
            }

            return View(task);
        }

        [HttpPost]

        public async Task<IActionResult> Delete(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            
            if (user == null)
            {
                return Redirect("/Account/Login");
            }

            var employee = await _context.Employees
                .FirstOrDefaultAsync(m => m.IdentityUserId == user.Id);

            if (employee == null)
            {
                return Forbid();
            }

            var task = await _context.EmployeeTasks
                .FirstOrDefaultAsync(task => task.TaskId == id && task.AssignedEmployeeId == employee.EmployeeId);

            if (task == null)
            {
                return NotFound();
            }

            _context.EmployeeTasks.Remove(task);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}
