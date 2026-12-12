using EmployeeTaskManagement.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EmployeeTaskManagement.Models;
using EmployeeTaskManagement.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;

[Authorize(Roles = "Admin")]
public class EmployeeTasksController : Controller
{
    private readonly ApplicationDbContext _context;

    public EmployeeTasksController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: EMPLOYEETASKS
    public async Task<IActionResult> Index(string? search, string? sortBy, int? employeeId, bool? completed)
    {

        IQueryable<EmployeeTask> tasks = _context.EmployeeTasks
            .Include(task => task.Employee);

        var employees = await _context.Employees.ToListAsync();

        if (!string.IsNullOrEmpty(search))
        {
            tasks = tasks.Where(task => task.Title.Contains(search));
        }
        if (employeeId.HasValue)
        {
            tasks = tasks.Where(task => task.AssignedEmployeeId == employeeId.Value);
        }
        if(completed.HasValue)
        {
            tasks = tasks.Where(task => task.IsCompleted == completed.Value);
        }

        if (sortBy == "dueDateAsc")
        {
            tasks = tasks.OrderBy(task => task.DueDate);
        }
        else if (sortBy == "dueDateDesc")
        {
            tasks = tasks.OrderByDescending(task => task.DueDate);
        }

        var viewModel = new EmployeeTaskIndexViewModel
        {
            EmployeeTasks = await tasks.ToListAsync(),
            Employees = employees,
            Search = search,
            SelectedEmployeeId = employeeId,
            SelectedCompleted = completed,
            SortBy = sortBy
        };

        return View(viewModel);
    }

    // GET: EMPLOYEETASKS/Details/5
    public async Task<IActionResult> Details(int? taskid)
    {
        if (taskid == null)
            return NotFound();

        var employeetask = await _context.EmployeeTasks
            .Include(task => task.Employee)
            .FirstOrDefaultAsync(task => task.TaskId == taskid);

        if (employeetask == null)
            return NotFound();

        return View(employeetask);
    }

    // GET: EMPLOYEETASKS/Create
    public async Task<IActionResult> Create()
    {
        var viewModel = new EmployeeTaskCreateViewModel
        {
            Employees = await _context.Employees.ToListAsync()
        };

        return View(viewModel);
    }

    // POST: EMPLOYEETASKS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EmployeeTaskCreateViewModel viewModel)
    {
        bool employeeExists = await _context.Employees.AnyAsync(
            employee => employee.EmployeeId == viewModel.EmployeeTask.AssignedEmployeeId);

        if (!employeeExists)
        {
            ModelState.AddModelError(
                "EmployeeTask.AssignedEmployeeId",
                "Please select a valid employee.");
        }

        if (ModelState.IsValid)
        {
            _context.EmployeeTasks.Add(viewModel.EmployeeTask);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Task created successfully!";
            return RedirectToAction(nameof(Index));
        }

        viewModel.Employees = await _context.Employees.ToListAsync();

        return View(viewModel);
    }

    // GET: EMPLOYEETASKS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var employeetask = await _context.EmployeeTasks.FindAsync(id.Value);

        if (employeetask == null)
        {
            return NotFound();
        }

        ViewData["AssignedEmployeeId"] = new SelectList(
            await _context.Employees.ToListAsync(),
            "EmployeeId",
            "Name",
            employeetask.AssignedEmployeeId);

        return View(employeetask);
    }

    // POST: EMPLOYEETASKS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id,
     [Bind("TaskId,Title,Description,AssignedEmployeeId,IsCompleted,DueDate")]
    EmployeeTask employeetask)
    {
        if (id != employeetask.TaskId)
        {
            return NotFound();
        }

        // Check whether the selected employee exists.
        bool employeeExists = await _context.Employees.AnyAsync(
            employee => employee.EmployeeId == employeetask.AssignedEmployeeId);

        if (!employeeExists)
        {
            ModelState.AddModelError(
                "AssignedEmployeeId",
                "Please select a valid employee.");
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(employeetask);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EmployeeTaskExists(employeetask.TaskId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            TempData["SuccessMessage"] = "Task updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        // Reload dropdown if validation fails.
        ViewData["AssignedEmployeeId"] = new SelectList(
            await _context.Employees.ToListAsync(),
            "EmployeeId",
            "Name",
            employeetask.AssignedEmployeeId);

        return View(employeetask);
    }
    // GET: EMPLOYEETASKS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var employeetask = await _context.EmployeeTasks
            .Include(task => task.Employee)
            .FirstOrDefaultAsync(task => task.TaskId == id);
        if (employeetask == null)
        {
            return NotFound();
        }

        return View(employeetask);
    }

    // POST: EMPLOYEETASKS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var employeetask = await _context.EmployeeTasks.FindAsync(id.Value);
        if (employeetask != null)
        {
            _context.EmployeeTasks.Remove(employeetask);
        }

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Task deleted successfully!";
        return RedirectToAction(nameof(Index));
    }

    private bool EmployeeTaskExists(int? taskid)
    {
        return _context.EmployeeTasks.Any(e => e.TaskId == taskid);
    }
}
