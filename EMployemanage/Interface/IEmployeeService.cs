using EMployemanage.DTOs;

namespace EMployemanage.Interface
{
    public interface IEmployeeService
    {
        Task<List<EmployeeDto>> GetAllAsync(EmployeeQueryDto query);
        //Task<List<EmployeeDto>> GetAllAsync();

        Task<EmployeeDto?> GetByIdAsync(int id);

        Task<EmployeeDto> CreateAsync(EmployeeCreateDto dto);

        Task<bool> UpdateAsync(int id, EmployeeUpdateDto dto);

        Task<bool> DeleteAsync(int id);
    }
}
