using AutoMapper;
using GloboTicket.TicketManagement.Application.Contracts.Infrastructure;
using GloboTicket.TicketManagement.Application.Contracts.Persistence;
using GloboTicket.TicketManagement.Application.Exceptions;
using GloboTicket.TicketManagement.Application.Features.Events.Commands.CreateEvent;
using GloboTicket.TicketManagement.Application.Models.Mail;
using GloboTicket.TicketManagement.Application.Profiles;
using GloboTicket.TicketManagement.Domain.Entities;
using Microsoft.Extensions.Logging;
using Moq;
using Shouldly;

namespace GloboTicket.TicketManagement.Testing.UnitTests.Events
{
	public class CreateEventCommandHandlerV2Tests
	{
		private readonly Mock<IEventRepository> _mockEventRepository;
		private readonly Mock<IEmailService> _mockEmailService;
		private readonly Mock<ILogger<CreateEventCommandHandler>> _mockLogger;
		private readonly IMapper _mapper;
		private readonly CreateEventCommandHandler _handler;

		public CreateEventCommandHandlerV2Tests()
		{
			_mockEventRepository = new Mock<IEventRepository>();
			_mockEmailService = new Mock<IEmailService>();
			_mockLogger = new Mock<ILogger<CreateEventCommandHandler>>();

			var mapperConfig = new MapperConfiguration(c =>
			{
				c.AddProfile<MappingProfile>();
			});
			_mapper = mapperConfig.CreateMapper();

			_handler = new CreateEventCommandHandler(
				_mapper,
				_mockEventRepository.Object,
				_mockEmailService.Object,
				_mockLogger.Object);
		}

		[Fact]
		public async Task Handle_ValidCreateEventCommand_ReturnsEventId()
		{
			// Arrange
			var eventId = Guid.NewGuid();
			var command = new CreateEventCommand
			{
				Name = "Test Event",
				Price = 100,
				Artist = "Test Artist",
				Date = DateTime.Now.AddDays(30),
				Description = "Test Description",
				ImageUrl = "test-image.jpg",
				CategoryId = Guid.NewGuid()
			};

			var createdEvent = new Event
			{
				EventId = eventId,
				Name = command.Name,
				Price = command.Price,
				Artist = command.Artist,
				Date = command.Date,
				Description = command.Description,
				ImageUrl = command.ImageUrl,
				CategoryId = command.CategoryId
			};

			_mockEventRepository.Setup(x => x.AddAsync(It.IsAny<Event>()))
				.ReturnsAsync(createdEvent);

			// Act
			var result = await _handler.Handle(command, CancellationToken.None);

			// Assert
			result.ShouldBe(eventId);
			_mockEventRepository.Verify(x => x.AddAsync(It.IsAny<Event>()), Times.Once);
		}

		[Fact]
		public async Task Handle_ValidCreateEventCommand_SendsEmailNotification()
		{
			// Arrange
			var eventId = Guid.NewGuid();
			var command = new CreateEventCommand
			{
				Name = "Test Event",
				Price = 100,
				Artist = "Test Artist",
				Date = DateTime.Now.AddDays(30),
				Description = "Test Description",
				ImageUrl = "test-image.jpg",
				CategoryId = Guid.NewGuid()
			};

			var createdEvent = new Event { EventId = eventId };
			_mockEventRepository.Setup(x => x.AddAsync(It.IsAny<Event>()))
				.ReturnsAsync(createdEvent);

			// Act
			await _handler.Handle(command, CancellationToken.None);

			// Assert
			_mockEmailService.Verify(x => x.SendEmail(It.Is<Email>(e =>
				e.To == "lindsey@snowball.be" &&
				e.Subject == "A new event was created" &&
				e.Body.Contains("A new event was created:"))), Times.Once);
		}

		[Fact]
		public async Task Handle_EmailServiceThrowsException_LogsErrorAndContinues()
		{
			// Arrange
			var eventId = Guid.NewGuid();
			var command = new CreateEventCommand
			{
				Name = "Test Event",
				Price = 100,
				Artist = "Test Artist",
				Date = DateTime.Now.AddDays(30),
				Description = "Test Description",
				ImageUrl = "test-image.jpg",
				CategoryId = Guid.NewGuid()
			};

			var createdEvent = new Event { EventId = eventId };
			_mockEventRepository.Setup(x => x.AddAsync(It.IsAny<Event>()))
				.ReturnsAsync(createdEvent);

			_mockEmailService.Setup(x => x.SendEmail(It.IsAny<Email>()))
				.ThrowsAsync(new Exception("Email service error"));

			// Act
			var result = await _handler.Handle(command, CancellationToken.None);

			// Assert
			result.ShouldBe(eventId);
			_mockLogger.Verify(
				x => x.Log(
					LogLevel.Error,
					It.IsAny<EventId>(),
					It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Mailing about event")),
					It.IsAny<Exception>(),
					It.IsAny<Func<It.IsAnyType, Exception, string>>()),
				Times.Once);
		}

		[Fact]
		public async Task Handle_InvalidCreateEventCommandWithEmptyName_ThrowsValidationException()
		{
			// Arrange
			var command = new CreateEventCommand
			{
				Name = "", // Invalid: empty name
				Price = 100,
				Artist = "Test Artist",
				Date = DateTime.Now.AddDays(30),
				Description = "Test Description",
				ImageUrl = "test-image.jpg",
				CategoryId = Guid.NewGuid()
			};

			// Act & Assert
			await Should.ThrowAsync<ValidationException>(
				async () => await _handler.Handle(command, CancellationToken.None));

			_mockEventRepository.Verify(x => x.AddAsync(It.IsAny<Event>()), Times.Never);
		}

		[Fact]
		public async Task Handle_InvalidCreateEventCommandWithNegativePrice_ThrowsValidationException()
		{
			// Arrange
			var command = new CreateEventCommand
			{
				Name = "Test Event",
				Price = -10, // Invalid: negative price
				Artist = "Test Artist",
				Date = DateTime.Now.AddDays(30),
				Description = "Test Description",
				ImageUrl = "test-image.jpg",
				CategoryId = Guid.NewGuid()
			};

			// Act & Assert
			await Should.ThrowAsync<ValidationException>(
				async () => await _handler.Handle(command, CancellationToken.None));

			_mockEventRepository.Verify(x => x.AddAsync(It.IsAny<Event>()), Times.Never);
		}

		[Fact]
		public async Task Handle_InvalidCreateEventCommandWithPastDate_ThrowsValidationException()
		{
			// Arrange
			var command = new CreateEventCommand
			{
				Name = "Test Event",
				Price = 100,
				Artist = "Test Artist",
				Date = DateTime.Now.AddDays(-1), // Invalid: past date
				Description = "Test Description",
				ImageUrl = "test-image.jpg",
				CategoryId = Guid.NewGuid()
			};

			// Act & Assert
			await Should.ThrowAsync<ValidationException>(
				async () => await _handler.Handle(command, CancellationToken.None));

			_mockEventRepository.Verify(x => x.AddAsync(It.IsAny<Event>()), Times.Never);
		}

		[Fact]
		public async Task Handle_InvalidCreateEventCommandWithNameTooLong_ThrowsValidationException()
		{
			// Arrange
			var command = new CreateEventCommand
			{
				Name = new string('A', 51), // Invalid: name too long (over 50 characters)
				Price = 100,
				Artist = "Test Artist",
				Date = DateTime.Now.AddDays(30),
				Description = "Test Description",
				ImageUrl = "test-image.jpg",
				CategoryId = Guid.NewGuid()
			};

			// Act & Assert
			await Should.ThrowAsync<ValidationException>(
				async () => await _handler.Handle(command, CancellationToken.None));

			_mockEventRepository.Verify(x => x.AddAsync(It.IsAny<Event>()), Times.Never);
		}

		[Fact]
		public async Task Handle_InvalidCreateEventCommandWithZeroPrice_ThrowsValidationException()
		{
			// Arrange
			var command = new CreateEventCommand
			{
				Name = "Test Event",
				Price = 0, // Invalid: zero price
				Artist = "Test Artist",
				Date = DateTime.Now.AddDays(30),
				Description = "Test Description",
				ImageUrl = "test-image.jpg",
				CategoryId = Guid.NewGuid()
			};

			// Act & Assert
			await Should.ThrowAsync<ValidationException>(
				async () => await _handler.Handle(command, CancellationToken.None));

			_mockEventRepository.Verify(x => x.AddAsync(It.IsAny<Event>()), Times.Never);
		}
	}
}
