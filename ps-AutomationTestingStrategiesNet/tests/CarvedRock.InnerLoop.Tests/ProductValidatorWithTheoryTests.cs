using Bogus;
using CarvedRock.Core;
using CarvedRock.Data;
using CarvedRock.Domain;
using NSubstitute;
using Xunit.Abstractions;

namespace CarvedRock.InnerLoop.Tests
{
	public class ProductValidatorWithTheoryTests
	{
		private readonly ITestOutputHelper _outputHelper;
		private readonly Faker _faker = new Faker();

		public ProductValidatorWithTheoryTests(ITestOutputHelper outputHelper)
		{
			_outputHelper = outputHelper;
		}

		[Theory]
		[InlineData("", "Name is required.")]
		[InlineData(" ", "Name is required.")]
		[InlineData("duplicate", "A product with the same name already exists.")]
		[InlineData("__too_long__", "Name must not exceed 50 characters.")]
		public async Task NameValidationErrors(string nameToValidate, string errorMessage)
		{
			// Arrange
			var newProduct = new NewProductModel
			{
				Name = nameToValidate == "__too_long__" ? _faker.Lorem.Letter(51) : nameToValidate,
				Description = "A great product",
				Price = 100,
				Category = "boots",
				ImgUrl = "http://example.com/image.jpg"
			};
			var repo = Substitute.For<ICarvedRockRepository>();
			repo.IsProductNameUniqueAsync(Arg.Any<string>())
				.Returns(true); // Simulate unique name
			repo.IsProductNameUniqueAsync(nameToValidate)
				.Returns(nameToValidate != "duplicate"); // Simulate duplicate name for specific case

			var validator = new NewProductValidator(repo);

			// Act
			var result = await validator.ValidateAsync(newProduct);
			_outputHelper.WriteLine(result.ToString());

			// Assert
			Assert.False(result.IsValid);
			Assert.Equal(errorMessage, result.Errors[0].ErrorMessage);
		}	
	}
}