using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeTaskManagement.Models
{
    public class Employee
    {
        [Key]
        [Column("employeeID")]
        public int EmployeeId { get; set; }

        [Required]
        public string Name { get; set; } = "";

        [Required]
        public string Department { get; set; } = "";

        [Required]
        [EmailAddress]
        public string Email { get; set; } = "";
        public string? IdentityUserId { get; set; }
    }
}