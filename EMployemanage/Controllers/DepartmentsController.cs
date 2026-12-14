using EMployemanage.Data;
using EMployemanage.DTOs;
using EMployemanage.Interface;
using EMployemanage.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace EMployemanage.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentsController : ControllerBase
    {
        private readonly IDepartmentService _departmentService;
        private readonly IMemoryCache _cache;
        public DepartmentsController(IDepartmentService departmentService, IMemoryCache catche)
        {
            _departmentService = departmentService;
            _cache = catche;
        }

        // GET: api/Departments
        [HttpGet]
        public async Task<IActionResult> GetDepartments()
        {
            var departments = await _departmentService.GetAllAsync();

            return Ok(departments);
        }

        // GET: api/Departments/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetDepartmentById(int id)
        {
            var department = await _departmentService.GetByIdAsync(id);

            if (department == null)
                return NotFound("Department not found.");

            return Ok(department);
        }

        // POST: api/Departments
        [HttpPost]
        public async Task<IActionResult> CreateDepartment(
            DepartmentCreateDto dto)
        {
            var department = await _departmentService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetDepartmentById),
                new { id = department.DepartmentId },
                department
            );
        }

        // PUT: api/Departments/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDepartment(
            int id, DepartmentUpdateDto dto)
        {
            var result = await _departmentService.UpdateAsync(id, dto);

            if (!result)
                return NotFound("Department not found.");

            return Ok("Department updated successfully.");
        }
        [Authorize(Roles = "Admin")]
        // DELETE: api/Departments/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDepartment(int id)
        {
            var result = await _departmentService.DeleteAsync(id);

            if (!result)
                return BadRequest(
                    "Department not found or employees are assigned to it."
                );

            return Ok("Department deleted successfully.");
        }
    }
}
