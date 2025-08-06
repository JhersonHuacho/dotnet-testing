namespace GloboTicket.TicketManagement.Testing.UnitTests.Events;

using Xunit;
using Shouldly;
using GloboTicket.TicketManagement.Application.Features.Events.Commands.CreateEvent;

public class CreateEventCommandValidatorTests
{
    private readonly CreateEventCommandValidator _validator;

    public CreateEventCommandValidatorTests()
    {
        _validator = new CreateEventCommandValidator();
    }

    [Fact]
    public void Validate_ValidCommand_ShouldNotHaveValidationErrors()
    {
        // Arrange
        var command = new CreateEventCommand
        {
            Name = "Valid Event Name",
            Date = DateTime.Now.AddDays(1),
            Price = 25,
            Artist = "Test Artist",
            Description = "Test Description",
            ImageUrl = "https://test.com/image.jpg",
            CategoryId = Guid.NewGuid()
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.Errors.ShouldBeEmpty();
    }

    [Theory]
    [InlineData(-100)]
    [InlineData(-50)]
    [InlineData(-1)]
    [InlineData(0)]
    public void Validate_InvalidPrice_ShouldHaveValidationError(int invalidPrice)
    {
        // Arrange
        var command = new CreateEventCommand
        {
            Name = "Valid Event Name",
            Date = DateTime.Now.AddDays(1),
            Price = invalidPrice
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.Errors.ShouldNotBeEmpty();
        result.Errors.ShouldContain(x => x.PropertyName == "Price" && x.ErrorMessage == "Price must be greater than zero.");
    }

    [Theory]
    [InlineData(1)]
    [InlineData(25)]
    [InlineData(100)]
    [InlineData(500)]
    [InlineData(1000)]
    [InlineData(5000)]
    public void Validate_ValidPrice_ShouldNotHaveValidationError(int validPrice)
    {
        // Arrange
        var command = new CreateEventCommand
        {
            Name = "Valid Event Name",
            Date = DateTime.Now.AddDays(1),
            Price = validPrice,
            Artist = "Test Artist",
            Description = "Test Description",
            ImageUrl = "https://test.com/image.jpg",
            CategoryId = Guid.NewGuid()
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.Errors.Where(x => x.PropertyName == "Price").ShouldBeEmpty();
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public void Validate_InvalidName_ShouldHaveValidationError(string invalidName)
    {
        // Arrange
        var command = new CreateEventCommand
        {
            Name = invalidName,
            Date = DateTime.Now.AddDays(1),
            Price = 25
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.Errors.ShouldNotBeEmpty();
        result.Errors.ShouldContain(x => x.PropertyName == "Name" && x.ErrorMessage == "Name is required.");
    }

    [Theory]
    [InlineData(51)]
    [InlineData(75)]
    [InlineData(100)]
    public void Validate_NameTooLong_ShouldHaveValidationError(int nameLength)
    {
        // Arrange
        var command = new CreateEventCommand
        {
            Name = new string('A', nameLength),
            Date = DateTime.Now.AddDays(1),
            Price = 25
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.Errors.ShouldNotBeEmpty();
        result.Errors.ShouldContain(x => x.PropertyName == "Name" && x.ErrorMessage == "Name must not exceed 50 characters.");
    }

    [Theory]
    [InlineData(1)]
    [InlineData(10)]
    [InlineData(25)]
    [InlineData(50)]
    public void Validate_ValidNameLength_ShouldNotHaveValidationError(int nameLength)
    {
        // Arrange
        var command = new CreateEventCommand
        {
            Name = new string('A', nameLength),
            Date = DateTime.Now.AddDays(1),
            Price = 25,
            Artist = "Test Artist",
            Description = "Test Description",
            ImageUrl = "https://test.com/image.jpg",
            CategoryId = Guid.NewGuid()
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.Errors.Where(x => x.PropertyName == "Name").ShouldBeEmpty();
    }

    [Theory]
    [InlineData(-30)]
    [InlineData(-7)]
    [InlineData(-1)]
    public void Validate_PastDates_ShouldHaveValidationError(int daysFromNow)
    {
        // Arrange
        var command = new CreateEventCommand
        {
            Name = "Valid Event Name",
            Date = DateTime.Now.AddDays(daysFromNow),
            Price = 25
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.Errors.ShouldNotBeEmpty();
        result.Errors.ShouldContain(x => x.PropertyName == "Date" && x.ErrorMessage == "Date must be in the future.");
    }

    [Theory]
    [InlineData(1)]
    [InlineData(7)]
    [InlineData(30)]
    [InlineData(365)]
    public void Validate_FutureDates_ShouldNotHaveValidationError(int daysFromNow)
    {
        // Arrange
        var command = new CreateEventCommand
        {
            Name = "Valid Event Name",
            Date = DateTime.Now.AddDays(daysFromNow),
            Price = 25,
            Artist = "Test Artist",
            Description = "Test Description",
            ImageUrl = "https://test.com/image.jpg",
            CategoryId = Guid.NewGuid()
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.Errors.Where(x => x.PropertyName == "Date").ShouldBeEmpty();
    }
}