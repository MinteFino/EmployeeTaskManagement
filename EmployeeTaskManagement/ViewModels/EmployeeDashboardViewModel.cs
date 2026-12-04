using EmployeeTaskManagement.Models;
using System.Collections.Generic;

namespace EmployeeTaskManagement.ViewModels
{
    public class EmployeeDashboardViewModel
    {
        public IEnumerable<EmployeeTask> Tasks { get; set; }
        public int TotalTasks { get; set; }
        public int CompletedTasks { get; set; }
        public int PendingTasks { get; set; }

    }
}
