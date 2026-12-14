using System.ComponentModel.DataAnnotations;

namespace EMployemanage.DTOs
{
    public class EmployeeCreateDto
    {
        [Required]
        [StringLength(100)]
        public string EmployeeName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [Phone]
        public string Phone { get; set; } = string.Empty;

        [Range(0, 99999999)]
        public decimal Salary { get; set; }

        [Required]
        public int DepartmentId { get; set; }

        public DateTime JoiningDate { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
