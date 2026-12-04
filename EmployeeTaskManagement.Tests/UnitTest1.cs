using System.Security.Claims;
using EmployeeTaskManagement.Controllers;
using EmployeeTaskManagement.Data;
using EmployeeTaskManagement.Migrations;
using EmployeeTaskManagement.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Xunit;

namespace EmployeeTaskManagement.Tests
{
    public class UnitTest1
    {

        private ApplicationDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

            var context = new ApplicationDbContext(options);
            return context;
        }

        private UserManager<IdentityUser> CreateUserManager(ApplicationDbContext context)
        {
            var store = new UserStore<IdentityUser>(context);

            return new UserManager<IdentityUser>(
                store,
                Options.Create(new IdentityOptions()),
                new PasswordHasher<IdentityUser>(),
                new List<IUserValidator<IdentityUser>>(),
                new List<IPasswordValidator<IdentityUser>>(),
                new UpperInvariantLookupNormalizer(),
                new IdentityErrorDescriber(),
                null!,
                NullLogger<UserManager<IdentityUser>>.Instance
            );
        }


        [Fact]

        public async Task EmployeeCannotCompleteAnotherEmployeesTask()
        {
            using var context = CreateContext();

            var employee = new Employee()
            {
                Name = "Test Employee",
                Email = "test@example.com",
                IdentityUserId = "test-user-id",
                Department = "IT"
            };

            var employeeB = new Employee()
            {
                Name = "Second Employee",
                Email = "employeeB@example.com",
                IdentityUserId = "second-user-id",
                Department = "HR"
            };

            context.Employees.Add(employee);
            context.Employees.Add(employeeB);
            context.SaveChanges();

            var testUser = new IdentityUser()
            {
                Id = "test-user-id",
                UserName = "test@example.com",
                Email = "test@example.com"
            };

            context.Users.Add(testUser);
            context.SaveChanges();

            var employeeTask = new EmployeeTask
            {
                Title = "Employee B Task",
                AssignedEmployeeId = employeeB.EmployeeId,
                IsCompleted = false,
                DueDate = DateTime.Now.AddDays(7)
            };

            context.EmployeeTasks.Add(employeeTask);
            context.SaveChanges();

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, "test-user-id")
            };

            var user = new ClaimsPrincipal(
                new ClaimsIdentity(claims, "TestAuthentication"));

            var userManager = CreateUserManager(context);

            var controller = new EmployeeDashboardController(context, userManager);

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = user
                }
            };

            var result = await controller.CompleteTask(employeeTask.TaskId);

            var updatedTask = await context.EmployeeTasks
                .FirstOrDefaultAsync(t => t.TaskId == employeeTask.TaskId);

            Assert.IsType<NotFoundResult>(result);
            Assert.NotNull(updatedTask);
            Assert.False(updatedTask.IsCompleted);

        }

        [Fact]
        public async Task MarkTaskAsCompleted_ShouldSetIsCompletedToTrue()
        {
            using var context = CreateContext();

            var employee = new Employee()
            {
                Name = "Test Employee",
                Email = "test@example.com",
                IdentityUserId = "test-user-id",
                Department = "IT"
            };

            context.Employees.Add(employee);
            context.SaveChanges();

            var testUser = new IdentityUser()
            {
                Id = "test-user-id",
                UserName = "test@example.com",
                Email = "test@example.com"
            };

            context.Users.Add(testUser);
            context.SaveChanges();

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, "test-user-id")
            };

            var user = new ClaimsPrincipal(
                new ClaimsIdentity(claims, "TestAuthentication"));

            var userManager = CreateUserManager(context);
            var controller = new EmployeeDashboardController(context, userManager);

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = user
                }
            };

            var employeeTask = new EmployeeTask
            {
                Title = "Test Task",
                AssignedEmployeeId = employee.EmployeeId,
                IsCompleted = false,
                DueDate = DateTime.Now.AddDays(7)
            };

            context.EmployeeTasks.Add(employeeTask);
            context.SaveChanges();

            var result = await controller.CompleteTask(employeeTask.TaskId);

            var updatedTask = await context.EmployeeTasks
                .FirstOrDefaultAsync(t => t.TaskId == employeeTask.TaskId);

            Assert.NotNull(updatedTask);
            Assert.True(updatedTask.IsCompleted);

            
        }
    }
}
