using EMployemanage.Data;
using EMployemanage.DTOs;
using EMployemanage.Interface;
using EMployemanage.Models;
using Microsoft.EntityFrameworkCore;

namespace EMployemanage.Services
{
    public class DepartmentService: IDepartmentService
    {
        private readonly AppDbContext _context;

        public DepartmentService(AppDbContext context)
        {
            _context = context;
        }

        // GET ALL
        public async Task<List<DepartmentDto>> GetAllAsync()
        {

            return await _context.Departments
                .Select(d => new DepartmentDto
                {
                    DepartmentId = d.DepartmentId,
                    DepartmentName = d.DepartmentName
                })
                .ToListAsync();
        }

        // GET BY ID
        public async Task<DepartmentDto?> GetByIdAsync(int id)
        {
            return await _context.Departments
                .Where(d => d.DepartmentId == id)
                .Select(d => new DepartmentDto
                {
                    DepartmentId = d.DepartmentId,
                    DepartmentName = d.DepartmentName
                })
                .FirstOrDefaultAsync();
        }

        // CREATE
        public async Task<DepartmentDto> CreateAsync(
            DepartmentCreateDto dto)
        {
            var department = new Department
            {
                DepartmentName = dto.DepartmentName
            };

            _context.Departments.Add(department);

            await _context.SaveChangesAsync();

            return new DepartmentDto
            {
                DepartmentId = department.DepartmentId,
                DepartmentName = department.DepartmentName
            };
        }

        // UPDATE
        public async Task<bool> UpdateAsync(
            int id, DepartmentUpdateDto dto)
        {
            var department = await _context.Departments.FindAsync(id);

            if (department == null)
                return false;

            department.DepartmentName = dto.DepartmentName;

            await _context.SaveChangesAsync();

            return true;
        }

        // DELETE
        public async Task<bool> DeleteAsync(int id)
        {
            var department = await _context.Departments.FindAsync(id);

            if (department == null)
                return false;

            bool hasEmployees = await _context.Employees
                .AnyAsync(e => e.DepartmentId == id);

            if (hasEmployees)
                return false;

            _context.Departments.Remove(department);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
