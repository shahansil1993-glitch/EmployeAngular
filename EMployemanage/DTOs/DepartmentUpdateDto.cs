using System.ComponentModel.DataAnnotations;

namespace EMployemanage.DTOs
{
    public class DepartmentUpdateDto
    {
        [Required(ErrorMessage = "Department name is required")]
        [StringLength(100, MinimumLength = 2)]
        public string DepartmentName { get; set; } = string.Empty;
    }
}
