using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EmployeeTaskManagement.Models;
using EmployeeTaskManagement.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using EmployeeTaskManagement.ViewModels;

[Authorize(Roles = "Admin")]
public class EmployeesController : Controller
{
    private readonly ApplicationDbContext _context;

    private readonly UserManager<IdentityUser> _userManager;
    public EmployeesController(
    ApplicationDbContext context,
    UserManager<IdentityUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // GET: Employees
    public async Task<IActionResult> Index()
    {

        var employees = await _context.Employees
         .Select(employee => new AdminEmployeeViewModel
         {
             EmployeeId = employee.EmployeeId,
             EmployeeName = employee.Name,
             Email = employee.Email,
             Department = employee.Department,
             AssignedTaskCount = _context.EmployeeTasks
                 .Count(task => task.AssignedEmployeeId == employee.EmployeeId)
         })
         .ToListAsync();

         return View(employees);

    }

    // GET: Employees/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var employee = await _context.Employees
            .FirstOrDefaultAsync(m => m.EmployeeId == id);

        if (employee == null)
        {
            return NotFound();
        }

        return View(employee);
    }

    // GET: Employees/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Employees/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
    [Bind("EmployeeId,Name,Department,Email")] Employee employee)
    {
        if (!ModelState.IsValid)
            return View(employee);

        // Check for duplicate employee email
        if (await _context.Employees.AnyAsync(e => e.Email == employee.Email))
        {
            ModelState.AddModelError("Email", "This employee already exists.");
            return View(employee);
        }

        // Check whether an account already uses this email
        if (await _userManager.FindByEmailAsync(employee.Email) != null)
        {
            ModelState.AddModelError("Email", "An account already uses this email.");
            return View(employee);
        }

        // Generate a temporary password
        var temporaryPassword = $"{Guid.NewGuid():N}Aa1!";

        var user = new IdentityUser
        {
            UserName = employee.Email,
            Email = employee.Email,
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(user, temporaryPassword);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            return View(employee);
        }

        // Assign Employee role
        var roleResult = await _userManager.AddToRoleAsync(user, "Employee");

        if (!roleResult.Succeeded)
        {
            await _userManager.DeleteAsync(user);
            ModelState.AddModelError("", "Could not assign Employee role.");
            return View(employee);
        }

        // Link Identity account to Employee record
        employee.IdentityUserId = user.Id;

        _context.Employees.Add(employee);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] =
            $"Employee created! Temporary password: {temporaryPassword}";

        return RedirectToAction(nameof(Index));
    }

    // GET: Employees/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var employee = await _context.Employees.FindAsync(id);

        if (employee == null)
        {
            return NotFound();
        }

        return View(employee);
    }

    // POST: Employees/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("EmployeeId,Name,Department,Email")] Employee employee)
    {
        if (id != employee.EmployeeId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(employee);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EmployeeExists(employee.EmployeeId))
                {
                    return NotFound();
                }

                throw;
            }

            TempData["SuccessMessage"] = "Employee updated successfully!";

            return RedirectToAction(nameof(Index));
        }

        return View(employee);
    }

    // GET: Employees/Delete/5
    public async Task<IActionResult> Delete(string id)
    {
        var employee = await _context.Employees
            .FirstOrDefaultAsync(e => e.EmployeeId.ToString() == id);

        if (employee == null)
        {
            return NotFound();
        }

        return View(employee);
    }

    // POST: Employees/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var employee = await _context.Employees.FindAsync(id);

        if (employee != null)
        {
            var taskCount = await _context.EmployeeTasks
                .CountAsync(task => task.AssignedEmployeeId == employee.EmployeeId);
            if (taskCount > 0)
            {
                TempData["Warning"] = "Cannot delete this employee because they have assigned tasks.";
                return RedirectToAction(nameof(Index));
            }
            _context.Employees.Remove(employee);
        }

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Employee deleted successfully!";

        return RedirectToAction(nameof(Index));
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> LinkAccount()
    {
        // Get the currently logged-in user
        var user = await _userManager.GetUserAsync(User);

        if (user == null || string.IsNullOrEmpty(user.Email))
        {
            return Unauthorized();
        }

        // Find the employee using the logged-in user's email
        var employee = await _context.Employees
            .FirstOrDefaultAsync(e => e.Email == user.Email);

        if (employee == null)
        {
            return NotFound("No matching employee record found.");
        }

        // Make sure this account is not already linked
        if (employee.IdentityUserId != null)
        {
            return BadRequest("This employee already has a linked account.");
        }

        // Save the Identity user ID
        employee.IdentityUserId = user.Id;

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    private bool EmployeeExists(int id)
    {
        return _context.Employees.Any(e => e.EmployeeId == id);
    }
}