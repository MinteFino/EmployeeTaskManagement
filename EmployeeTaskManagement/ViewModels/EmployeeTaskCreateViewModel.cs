using EmployeeTaskManagement.Models;

namespace EmployeeTaskManagement.ViewModels
{
    public class EmployeeTaskCreateViewModel
    {
        public EmployeeTask EmployeeTask { get; set; } = new();

        public List<Employee> Employees { get; set; } = new();
    }
}