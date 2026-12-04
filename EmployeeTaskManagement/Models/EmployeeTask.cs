using System.ComponentModel.DataAnnotations;

namespace EmployeeTaskManagement.Models
{
    public class EmployeeTask
    {
        [Key] // telling EF this property is PK for the employee task table
        public int TaskId { get; set; }

        [Required]
        public string Title { get; set; } = "";

        [Required]
        public string Description { get; set; } = "";

        [Range(1, int.MaxValue, ErrorMessage ="Please select an employee.")]
        public int AssignedEmployeeId { get; set; }
        public Employee? Employee { get; set; }

        public bool IsCompleted { get; set; }

        [Required]
        public DateTime? DueDate { get; set; }
    }
}