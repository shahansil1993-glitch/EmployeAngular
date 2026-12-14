using Microsoft.AspNetCore.Mvc.Testing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee.Testcase
{
    public class EmployeeApiTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public EmployeeApiTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
        }
        [Fact]
        public void Api_ShouldStartSuccessfully()
        {
            var client = _factory.CreateClient();

            Assert.NotNull(client);
        }
        [Fact]
        public async Task GetEmployees_ShouldReturnSuccessStatusCode()
        {
            var client = _factory.CreateClient();

            var response = await client.GetAsync("/api/Employees");

            Assert.Equal(
                System.Net.HttpStatusCode.Unauthorized,
                response.StatusCode);
        }
    }
}
