using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using TennisBookings.Merchandise.Api.IntegrationTests.Models;
using Xunit;

namespace TennisBookings.Merchandise.Api.IntegrationTests.Controllers.UsingCreateClient
{
    public class CategoriesControllerV3Tests : IClassFixture<WebApplicationFactory<Startup>>
    {
        private readonly HttpClient _httpClient;

        public CategoriesControllerV3Tests(WebApplicationFactory<Startup> factory)
        {
            factory.ClientOptions.BaseAddress = new Uri("http://localhost/api/categories");
            _httpClient = factory.CreateClient();                      
        }
        /*
         * Con este método de prueba GetAll_ReturnsExpectedResponse, hemos hecho que los 4 métodos de prueba anteriores sean redundantes.
         */
        [Fact]
        public async Task GetAll_ReturnsExpectedResponse()
        {
            // Arrange
            var expected = new List<string>
            {
                "Accessories",
                "Bags",
                "Balls",
                "Clothing",
                "Rackets"
            };
            // Act
            var model = await _httpClient.GetFromJsonAsync<ExpectedCategoriesModel>("");
            // Assert
            Assert.NotNull(model?.AllowedCategories);
            Assert.Equal(expected.OrderBy(s => s), model.AllowedCategories.OrderBy(s => s));
        }

        [Fact]
        public async Task GetAll_SetsExpectedCacheControlHeader()
        {
            // Arrange
            var request = "/api/categories";
            // Act
            var response = await _httpClient.GetAsync("");
            var header = response.Headers.CacheControl;
            // Assert
            response.EnsureSuccessStatusCode();
            Assert.True(header.MaxAge.HasValue);
            Assert.Equal(TimeSpan.FromMinutes(5), header.MaxAge);
            Assert.True(header.Public);
        }
    }
}
