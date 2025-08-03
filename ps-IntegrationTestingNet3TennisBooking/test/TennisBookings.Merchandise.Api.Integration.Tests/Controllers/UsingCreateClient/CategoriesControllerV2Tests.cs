using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using TennisBookings.Merchandise.Api.IntegrationTests.Models;
using TennisBookings.Merchandise.Api.IntegrationTests.TestHelpers.Serialization;
using Xunit;

namespace TennisBookings.Merchandise.Api.IntegrationTests.Controllers.UsingCreateClient
{
    public class CategoriesControllerV2Tests : IClassFixture<WebApplicationFactory<Startup>>
    {
        private readonly HttpClient _httpClient;

        public CategoriesControllerV2Tests(WebApplicationFactory<Startup> factory)
        {
            factory.ClientOptions.BaseAddress = new Uri("http://localhost/api/categories");
            _httpClient = factory.CreateClient();                      
        }

        [Fact]
        public async Task GetAll_ReturnsSuccessStatusCode()
        {
            // Arrange
            var request = "/api/categories";
            // Act
            var response = await _httpClient.GetAsync("");
            // Assert
            response.EnsureSuccessStatusCode();
            Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);            
        }

        [Fact]
        public async Task GetAll_ReturnsExpectedMediaType()
        {
            // Arrange
            var request = "/api/categories";
            // Act
            var response = await _httpClient.GetAsync("");
            // Assert            
            Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        }
        [Fact]
        public async Task GetAll_ReturnsContent()
        {
            // Arrange
            var request = "/api/categories";
            // Act
            var response = await _httpClient.GetAsync("");
            // Assert   
            var content = await response.Content.ReadAsStringAsync();
            Assert.False(string.IsNullOrEmpty(content), "Response content should not be empty.");
            Assert.NotNull(response.Content);
            Assert.True(response.Content.Headers.ContentLength > 0);
        }

        [Fact]
        public async Task GetAll_ReturnsExpectedJson()
        {
            // Arrange
            var request = "/api/categories";
            // Act
            var response = await _httpClient.GetStringAsync("");
            // Assert
            Assert.Equal("{\"allowedCategories\":[\"Accessories\"," +
                "\"Bags\",\"Balls\",\"Clothing\",\"Rackets\"]}", response);
        }

        [Fact]
        public async Task GetAll_ReturnsExpectedJson_v2()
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
            var request = "/api/categories";
            // Act
            var responseStream = await _httpClient.GetStreamAsync("");
            var model = await JsonSerializer.DeserializeAsync<ExpectedCategoriesModel>(responseStream,
                JsonSerializerHelper.DefaultDeserialisationOptions);
            // Assert
            Assert.NotNull(model?.AllowedCategories);
            Assert.Equal(expected.OrderBy(s => s), model.AllowedCategories.OrderBy(s => s));
        }
    }
}
