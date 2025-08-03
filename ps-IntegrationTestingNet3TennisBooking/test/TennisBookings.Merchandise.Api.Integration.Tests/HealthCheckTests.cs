using System.ComponentModel;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace TennisBookings.Merchandise.Api.IntegrationTests
{
	public class HealthCheckTests : IClassFixture<WebApplicationFactory<Startup>>
	{
        private readonly HttpClient _httpClient;

        public HealthCheckTests(WebApplicationFactory<Startup> factory)
        {
            _httpClient = factory.CreateDefaultClient();
        }

        [Fact]
        public async Task HealthCheck_ReturnsOk()
        {
            // Arrange
            var request = "/healthcheck";
            // Act
            var response = await _httpClient.GetAsync(request);
            // Assert
            response.EnsureSuccessStatusCode();
            Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
            //Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        }
    }
}
