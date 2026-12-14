using EMployemanage.DTOs;

namespace EMployemanage.Interface
{
    public interface IDepartmentService
    {
        Task<List<DepartmentDto>> GetAllAsync();

        Task<DepartmentDto?> GetByIdAsync(int id);

        Task<DepartmentDto> CreateAsync(DepartmentCreateDto dto);

        Task<bool> UpdateAsync(int id, DepartmentUpdateDto dto);

        Task<bool> DeleteAsync(int id);
    }
}
