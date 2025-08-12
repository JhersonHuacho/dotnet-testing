using CarvedRock.Core;
using CarvedRock.Data;
using CarvedRock.Domain;
using NSubstitute;
using Xunit.Abstractions;

namespace CarvedRock.InnerLoop.Tests
{
	public class ProductValidatorTests
	{
		private readonly ITestOutputHelper _outputHelper;

		public ProductValidatorTests(ITestOutputHelper outputHelper)
		{
			_outputHelper = outputHelper;
		}

		[Fact]
		public async Task NameValidationErrors()
		{
			// Arrange
			var newProduct = new NewProductModel
			{
				Name = "",
				Description = "A great product",
				Price = 100,
				Category = "boots",
				ImgUrl = "http://example.com/image.jpg"
			};
			var repo = Substitute.For<ICarvedRockRepository>();
			repo.IsProductNameUniqueAsync(Arg.Any<string>())
				.Returns(true); // Simulate unique name

			var validator = new NewProductValidator(repo);

			// Act
			var result = await validator.ValidateAsync(newProduct);
			_outputHelper.WriteLine(result.ToString());

			// Assert
			Assert.False(result.IsValid);
		}

		[Fact]
		public async Task NameValidationErrors_Spaces()
		{
			// Arrange
			var newProduct = new NewProductModel
			{
				Name = " ",
				Description = "A great product",
				Price = 100,
				Category = "boots",
				ImgUrl = "http://example.com/image.jpg"
			};
			var repo = Substitute.For<ICarvedRockRepository>();
			repo.IsProductNameUniqueAsync(Arg.Any<string>())
				.Returns(true); // Simulate unique name

			var validator = new NewProductValidator(repo);

			// Act
			var result = await validator.ValidateAsync(newProduct);
			_outputHelper.WriteLine(result.ToString());

			// Assert
			Assert.False(result.IsValid);
		}
	}
}