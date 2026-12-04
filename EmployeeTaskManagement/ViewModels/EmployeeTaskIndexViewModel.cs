using EmployeeTaskManagement.Models;
namespace EmployeeTaskManagement.ViewModels
{
    public class EmployeeTaskIndexViewModel
    {
        public List<EmployeeTask> EmployeeTasks { get; set; } = new();
        public List<Employee> Employees { get; set; } = new();
        public string? Search { get; set; }
        public int? SelectedEmployeeId { get; set; }
        public bool? SelectedCompleted { get; set; }
        public string? SortBy { get; set; }
    }
}
