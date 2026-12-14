namespace EMployemanage.DTOs
{
    public class EmployeeDto
    {
        public int EmployeeId { get; set; }

        public string EmployeeName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public decimal Salary { get; set; }

        public int DepartmentId { get; set; }

        public string? DepartmentName { get; set; }

        public DateTime JoiningDate { get; set; }

        public bool IsActive { get; set; }
    }
}
