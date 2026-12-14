using EMployemanage.Data;
using EMployemanage.DTOs;
using EMployemanage.Interface;
using EMployemanage.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;

namespace EMployemanage.Services
{
    public class EmployeeService:IEmployeeService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<EmployeeService> _logger;
        private readonly IMemoryCache _cache;
        private const string EmployeeCacheVersionKey = "EmployeeCacheVersion";
        private readonly IDistributedCache _distributedCache;
        public EmployeeService(AppDbContext context, ILogger<EmployeeService> logger, IMemoryCache cache, IDistributedCache distributedCache)
        {
            _context = context;
            _logger = logger;
            _cache = cache; 
            _distributedCache = distributedCache;
        }


        public async Task<List<EmployeeDto>> GetAllAsync(EmployeeQueryDto query)
        {

            string cacheKey = $"EmployeeList_{query.Search}_{query.SortBy}_{query.SortOrder}_{query.PageNumber}_{query.PageSize}";

            //if (_cache.TryGetValue(cacheKey, out List<EmployeeDto>? cachedEmployees))
            //{
            //    return cachedEmployees!;
            //}

            var cachedData = await _distributedCache.GetStringAsync(cacheKey);

            if (cachedData != null)
            {
                return JsonSerializer.Deserialize<List<EmployeeDto>>(cachedData)!;
            }

            var employees = _context.Employees
                .Include(e => e.Department)
                .AsQueryable();

            
            // Search
            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                employees = employees.Where(e =>
                    e.EmployeeName.Contains(query.Search) ||
                    e.Email.Contains(query.Search));
            }

            // Sorting
            employees = query.SortBy?.ToLower() switch
            {
                "name" => query.SortOrder.ToLower() == "desc"
                    ? employees.OrderByDescending(e => e.EmployeeName)
                    : employees.OrderBy(e => e.EmployeeName),

                "salary" => query.SortOrder.ToLower() == "desc"
                    ? employees.OrderByDescending(e => e.Salary)
                    : employees.OrderBy(e => e.Salary),

                "joiningdate" => query.SortOrder.ToLower() == "desc"
                    ? employees.OrderByDescending(e => e.JoiningDate)
                    : employees.OrderBy(e => e.JoiningDate),

                _ => employees.OrderBy(e => e.EmployeeId)
            };

            // Pagination
            var pageNumber = query.PageNumber < 1 ? 1 : query.PageNumber;
            var pageSize = query.PageSize < 1 ? 10 : query.PageSize;

            employees = employees
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize);

            var result= await employees.Select(e => new EmployeeDto
            {
                EmployeeId = e.EmployeeId,
                EmployeeName = e.EmployeeName,
                Email = e.Email,
                Phone = e.Phone,
                Salary = e.Salary,
                DepartmentId = e.DepartmentId,
                JoiningDate = e.JoiningDate,
                IsActive = e.IsActive
            }).ToListAsync();

            var serializedData = JsonSerializer.Serialize(result);

            await _distributedCache.SetStringAsync(
                cacheKey,
                serializedData,
                new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
                });

            //      _cache.Set(
            //cacheKey,
            //result,
            //TimeSpan.FromMinutes(5));

            return result;
        }
        private void ClearEmployeeCache()
        {
            var version = _cache.GetOrCreate(EmployeeCacheVersionKey, entry => 1);

            _cache.Set(EmployeeCacheVersionKey, version + 1);
        }
        private async Task<string?> GetCacheSafelyAsync(string key)
        {
            try
            {
                return await _distributedCache.GetStringAsync(key);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Redis read failed");
                return null;
            }
        }
        private async Task SetCacheSafelyAsync(
    string key,
    string value)
        {
            try
            {
                await _distributedCache.SetStringAsync(
                    key,
                    value,
                    new DistributedCacheEntryOptions
                    {
                        AbsoluteExpirationRelativeToNow =
                            TimeSpan.FromMinutes(5)
                    });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Redis write failed");
            }
        }

        public async Task<EmployeeDto?> GetByIdAsync(int id)
        {
            return await _context.Employees
                .Where(e => e.EmployeeId == id)
                .Select(e => new EmployeeDto
                {
                    EmployeeId = e.EmployeeId,
                    EmployeeName = e.EmployeeName,
                    Email = e.Email,
                    Phone = e.Phone,
                    Salary = e.Salary,
                    DepartmentId = e.DepartmentId,
                    DepartmentName = e.Department.DepartmentName,
                    JoiningDate = e.JoiningDate,
                    IsActive = e.IsActive
                })
                .FirstOrDefaultAsync();
        }

        public async Task<EmployeeDto> CreateAsync(EmployeeCreateDto dto)
        {
            var employee = new Employee
            {
                EmployeeName = dto.EmployeeName,
                Email = dto.Email,
                Phone = dto.Phone,
                Salary = dto.Salary,
                DepartmentId = dto.DepartmentId,
                JoiningDate = dto.JoiningDate,
                IsActive = dto.IsActive
            };

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            return (await GetByIdAsync(employee.EmployeeId))!;
        }

        public async Task<bool> UpdateAsync(int id, EmployeeUpdateDto dto)
        {
            var employee = await _context.Employees.FindAsync(id);

            if (employee == null)
                return false;

            employee.EmployeeName = dto.EmployeeName;
            employee.Email = dto.Email;
            employee.Phone = dto.Phone;
            employee.Salary = dto.Salary;
            employee.DepartmentId = dto.DepartmentId;
            employee.JoiningDate = dto.JoiningDate;
            employee.IsActive = dto.IsActive;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var employee = await _context.Employees.FindAsync(id);

            if (employee == null)
                return false;

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
            ClearEmployeeCache();

            return true;
        }
    }
}
