using Bogus;
using CarvedRock.Core;
using CarvedRock.Data.Entities;
using CarvedRock.InnerLoop.IntegrationTests.Utilities;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Text.Json;
using Xunit.Abstractions;

namespace CarvedRock.InnerLoop.IntegrationTests;

[Collection(nameof(InnerLoopCollection))]
public class ProductControllerV3WithFixtureInMemoryTests : IClassFixture<CustomApiFactoryWithFixture>
{		
	private readonly CustomApiFactoryWithFixture _factory;
	private ITestOutputHelper _outputHelper;
	private readonly Faker _faker = new Faker();

	public ProductControllerV3WithFixtureInMemoryTests(
		CustomApiFactoryWithFixture factory, 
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
		var products = await client.GetJsonResultAsync<IEnumerable<ProductModel>>(
			"/product?category=all", HttpStatusCode.OK, _outputHelper);		

		// Assert
		//Assert.True(products.Count() >= 6);
		Assert.True(products.Count() >= _factory.SharedFixture.OriginalProducts!.Count);

		foreach (var expectedProduct in _factory.SharedFixture.OriginalProducts)
		{
			Assert.Contains(products, p => p.Id == expectedProduct.Id);
		}
	}

	[Fact]
	public async Task GetProductById_Success()
	{
		// Arrange
		var expectedProduct = _faker.PickRandom(_factory.SharedFixture.OriginalProducts);

		var client = _factory.CreateClient();
		var product = await client.GetJsonResultAsync<ProductModel>(
			$"/product/{expectedProduct.Id}", HttpStatusCode.OK, _outputHelper);

		// Assert
		Assert.Equal(expectedProduct.Id, product.Id);
		Assert.Equal(expectedProduct.Name, product.Name);
		Assert.Equal(expectedProduct.Description, product.Description);
		Assert.Equal(expectedProduct.Category, product.Category);
		Assert.Equal(expectedProduct.Price, product.Price);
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
		httpClient.DefaultRequestHeaders.Add("X-Authorization", "Bob Smith");

		var newProduct = _newProductFaker.Generate();
		newProduct.Name = ""; // invalid

		var response = await httpClient.PostForJsonResultAsync<ProblemDetails>
			("/product", newProduct, HttpStatusCode.BadRequest, _outputHelper);

		Assert.NotNull(response);
		Assert.Equal("One or more validation errors occurred.", response.Detail);
		Assert.Contains("Name", response.Extensions.Keys);
		Assert.Contains("Name is required", response.Extensions["Name"]!.ToString());
	}

	[Fact]
	public async Task PostProductValidationFailure_v2()
	{
		var httpClient = _factory.CreateClient();
		httpClient.DefaultRequestHeaders.Add("X-Authorization", "Erik Smith");
		httpClient.DefaultRequestHeaders.Add("X-Test-idp", "Google");

		var newProduct = _newProductFaker.Generate();
		newProduct.Name = ""; // invalid

		var response = await httpClient.PostForJsonResultAsync<ProblemDetails>
			("/product", newProduct, HttpStatusCode.BadRequest, _outputHelper);

		Assert.NotNull(response);
		Assert.Equal("One or more validation errors occurred.", response.Detail);
		Assert.Contains("Name", response.Extensions.Keys);
		Assert.Contains("Name is required", response.Extensions["Name"]!.ToString());
	}

	[Fact]
	public async Task PostProductAnonymousIsUnauthorized()
	{
		var httpClient = _factory.CreateClient();

		var newProduct = _newProductFaker.Generate();

		var response = await httpClient.PostAsJsonAsync("/product", newProduct);

		Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
	}

	[Theory]
	[InlineData("Erik Smith", "Microsoft")]
	[InlineData("Alice Smith", null)]
	[InlineData("Bob Dahl", null)]
	[InlineData("Bob Smith", null)]
	public async Task PostProductForbidden(string name, string? idp)
	{
		var httpClient = _factory.CreateClient();
		httpClient.DefaultRequestHeaders.Add("X-Authorization", name);
		if (idp != null)
		{
			httpClient.DefaultRequestHeaders.Add("X-Test-idp", idp);
		}

		var newProduct = _newProductFaker.Generate();

		var response = await httpClient.PostAsJsonAsync("/product", newProduct);

		Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
	}

	[Theory]
	[InlineData("Erik Smith", "Google")]
	[InlineData("Bob Smith", null)]
	[InlineData("Bob Smith", "Google")]
	[InlineData("Alice Smith", "Google")]
	public async Task PostProductSuccess(string name, string? idp)
	{
		var httpClient = _factory.CreateClient();
		httpClient.DefaultRequestHeaders.Add("X-Authorization", name);
		if (idp != null)
		{
			httpClient.DefaultRequestHeaders.Add("X-Test-idp", idp);
		}
		var newProduct = _newProductFaker.Generate();

		var response = await httpClient.PostForJsonResultAsync<ProductModel>
			("/product", newProduct, HttpStatusCode.Created, _outputHelper);

		Assert.NotNull(response);
		Assert.Equal(newProduct.Name, response.Name);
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