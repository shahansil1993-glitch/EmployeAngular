using System.ComponentModel.DataAnnotations;

namespace EMployemanage.DTOs
{
    public class DepartmentCreateDto
    {
        [Required(ErrorMessage = "Department name is required")]
        [StringLength(100, MinimumLength = 2)]
        public string DepartmentName { get; set; } = string.Empty;
    }
}
