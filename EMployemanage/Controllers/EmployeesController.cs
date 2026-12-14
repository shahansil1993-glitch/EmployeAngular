using EMployemanage.Data;
using EMployemanage.DTOs;
using EMployemanage.Interface;
using EMployemanage.Models;
using EMployemanage.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace EMployemanage.Controllers
{
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,HR")]
    [EnableRateLimiting("EmployeePolicy")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;
        private readonly ILogger<EmployeeService> _logger;
        public EmployeesController(IEmployeeService employeeService, ILogger<EmployeeService> logger)
        {
            _employeeService = employeeService;
            _logger = logger;
        }

        // GET: api/Employees
        [HttpGet]
        public async Task<IActionResult> GetEmployees([FromQuery] EmployeeQueryDto query)
        {
            var employees = await _employeeService.GetAllAsync(query);

            return Ok(employees);
        }

        // GET: api/Employees/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployeeById(int id)
        {
            var employee = await _employeeService.GetByIdAsync(id);

            if (employee == null)
                return NotFound("Employee not found.");

            return Ok(employee);
        }

        // POST: api/Employees
        [HttpPost]
        public async Task<IActionResult> CreateEmployee(
            EmployeeCreateDto dto)
        {
            var employee = await _employeeService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetEmployeeById),
                new { id = employee.EmployeeId },
                employee
            );
        }

        // PUT: api/Employees/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee(
            int id, EmployeeUpdateDto dto)
        {
            var result = await _employeeService.UpdateAsync(id, dto);
            _logger.LogInformation(
       "Updating employee with ID: {EmployeeId}", id);
            if (!result)
                return NotFound("Employee not found.");

            return Ok("Employee updated successfully.");
        }

        // DELETE: api/Employees/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var result = await _employeeService.DeleteAsync(id);
            _logger.LogInformation(
      "Deleting employee with ID: {EmployeeId}", id);
            if (!result)
                return NotFound("Employee not found.");

            return Ok("Employee deleted successfully.");
        }
        [HttpGet("test-exception")]
        public IActionResult TestException()
        {
            throw new Exception("Testing Global Exception Middleware");
        }
    }
}
