using EMployemanage.Data;
using EMployemanage.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Employee.Testcase
{
    public class EmployeeServiceTests
    {
        private AppDbContext GetDatabase()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }
        private EmployeeService GetService(AppDbContext context)
        {
            var logger = new Mock<ILogger<EmployeeService>>();

            return new EmployeeService(context, logger.Object, new MemoryCache(new MemoryCacheOptions()), new Mock<IDistributedCache>().Object);
        }
        //[Fact]
        //public async Task GetByIdAsync_ShouldReturnEmployee_WhenEmployeeExists()
        //{
        //    // Arrange
        //    using var context = GetDatabase();

        //    var employee = new EMployemanage.Models.Employee
        //    {
        //        EmployeeId = 1,
        //        EmployeeName = "Ansil",
        //        Email = "ansil@gmail.com",
        //        Phone = "9876543210",
        //        Salary = 50000,
        //        DepartmentId = 1,
        //        JoiningDate = DateTime.Now,
        //        IsActive = true
        //    };

        //    context.Employees.Add(employee);
        //    await context.SaveChangesAsync();

        //    var service = GetService(context);

        //    // Act
        //    var result = await service.GetByIdAsync(1);

        //    // Assert
        //    Assert.NotNull(result);
        //    Assert.Equal(1, result.EmployeeId);
        //    Assert.Equal("Ansil", result.EmployeeName);
        //    Assert.Equal("ansil@gmail.com", result.Email);
        //}
        [Fact]
        public async Task GetByIdAsync_ShouldReturnNull_WhenEmployeeDoesNotExist()
        {
            // Arrange
            using var context = GetDatabase();

            var service = GetService(context);

            // Act
            var result = await service.GetByIdAsync(999);

            // Assert
            Assert.Null(result);
        }
        [Fact]
        public void Test1()
        {
            Assert.True(true);
        }
    }
}
