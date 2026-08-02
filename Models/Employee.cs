using System.ComponentModel.DataAnnotations;

namespace POS.Models
{
    public class Employee
    {
        [Key]
        public int EmployeeID { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Position { get; set; } = string.Empty;

        [Required]
        public decimal Salary { get; set; }

        [Phone]
        public string Phone { get; set; } = string.Empty;
    }
}