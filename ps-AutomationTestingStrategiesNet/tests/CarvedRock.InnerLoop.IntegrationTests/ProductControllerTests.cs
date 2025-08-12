using Bogus;
using CarvedRock.Core;
using CarvedRock.Data.Entities;
using CarvedRock.InnerLoop.IntegrationTests.Utilities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Text.Json;
using Xunit.Abstractions;

namespace CarvedRock.InnerLoop.IntegrationTests
{
	public class ProductControllerTests : IClassFixture<WebApplicationFactory<Program>>
	{		
		private readonly WebApplicationFactory<Program> _factory;
		private ITestOutputHelper _outputHelper;

		public ProductControllerTests(
			WebApplicationFactory<Program> factory, 
			ITestOutputHelper outputHelper)
		{
			_factory = factory;
			_outputHelper = outputHelper;
		}

		[Fact]
		public async Task GetProducts_Success()
		{
			// Arrange
			var client = _factory.CreateClient();
			var response = await client.GetAsync("/product?category=all");
			var content = await response.Content.ReadAsStringAsync();
			var products  = JsonSerializer.Deserialize<List<Product>>(content);

			_outputHelper.WriteLine(content);			

			// Assert
			Assert.Equal(HttpStatusCode.OK, response.StatusCode);
			Assert.Contains("boots", content);
		}

		[Fact]
		public async Task GetProducts_Success_V2()
		{
			// Arrange
			var client = _factory.CreateClient();
			var products = await client.GetJsonResultAsync<IEnumerable<ProductModel>>(
				"/product?category=all", HttpStatusCode.OK, _outputHelper);
			//var response = await client.GetAsync("/product?category=all");
			//var content = await response.Content.ReadAsStringAsync();
			//var products = JsonSerializer.Deserialize<List<Product>>(content);

			//_outputHelper.WriteLine(content);

			// Assert
			//Assert.Equal(HttpStatusCode.OK, response.StatusCode);
			//Assert.Contains("boots", content);
			//Assert.Equal(6, products.Count());
			Assert.True(products.Count() >= 6);
		}

		[Fact]
		public async Task GetProducts_TroubleGivesProblemDetail()
		{
			// Arrange
			var client = _factory.CreateClient();
			var problemDetails = await client.GetJsonResultAsync<ProblemDetails>(
				"/product?category=trouble", HttpStatusCode.InternalServerError, _outputHelper);

			// Assert			
			Assert.NotNull(problemDetails.Title);
			Assert.NotNull(problemDetails.Detail);
			Assert.Contains("traceId", problemDetails.Extensions.Keys);
		}

		[Fact]
		public async Task PostProductValidationFailure()
		{
			var httpClient = _factory.CreateClient();

			var newProduct = _newProductFaker.Generate();
			newProduct.Name = ""; // invalid

			var response = await httpClient.PostForJsonResultAsync<ProblemDetails>
				("/product", newProduct, HttpStatusCode.BadRequest, _outputHelper);

			Assert.NotNull(response);
			Assert.Equal("One or more validation errors occurred.", response.Detail);
			Assert.Contains("Name", response.Extensions.Keys);
			Assert.Contains("Name is required", response.Extensions["Name"]!.ToString());
		}

		private readonly Faker<NewProductModel> _newProductFaker = new Faker<NewProductModel>()
			.RuleFor(p => p.Name, f => f.Commerce.ProductName())
			.RuleFor(p => p.Description, f => f.Commerce.ProductDescription())
			.RuleFor(p => p.Category, f => f.PickRandom("boots", "equip", "kayak"))
			.RuleFor(p => p.Price, (f, p) =>
				p.Category == "boots" ? f.Random.Double(50, 300) :
				p.Category == "equip" ? f.Random.Double(20, 150) :
				p.Category == "kayak" ? f.Random.Double(100, 500) : 0)
			.RuleFor(p => p.ImgUrl, f => f.Image.PicsumUrl());
	}
}