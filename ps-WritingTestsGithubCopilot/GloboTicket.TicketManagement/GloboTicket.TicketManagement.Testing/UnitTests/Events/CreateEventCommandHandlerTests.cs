using AutoMapper;
using GloboTicket.TicketManagement.Application.Contracts.Infrastructure;
using GloboTicket.TicketManagement.Application.Contracts.Persistence;
using GloboTicket.TicketManagement.Application.Features.Events.Commands.CreateEvent;
using GloboTicket.TicketManagement.Application.Models.Mail;
using GloboTicket.TicketManagement.Application.Profiles;
using GloboTicket.TicketManagement.Application.Exceptions;
using GloboTicket.TicketManagement.Domain.Entities;
using GloboTicket.TicketManagement.Testing.UnitTests.Events.TestDataBuilders;
using Microsoft.Extensions.Logging;
using Moq;
using Shouldly;
using Xunit;

namespace GloboTicket.TicketManagement.Testing.UnitTests.Events
{
    public class CreateEventCommandHandlerTests
    {
        private readonly Mock<IEventRepository> _mockEventRepository;
        private readonly Mock<IEmailService> _mockEmailService;
        private readonly Mock<ILogger<CreateEventCommandHandler>> _mockLogger;
        private readonly IMapper _mapper;
        private readonly CreateEventCommandHandler _handler;

        public CreateEventCommandHandlerTests()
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
            var command = new CreateEventCommandBuilder()
                .ForRockConcert()
                .WithFutureDate(45)
                .Build();

            var createdEvent = new EventBuilder()
                .WithEventId(eventId)
                .WithName(command.Name)
                .WithPrice(command.Price)
                .WithArtist(command.Artist)
                .WithDate(command.Date)
                .Build();

            _mockEventRepository.Setup(x => x.AddAsync(It.IsAny<Event>()))
                .ReturnsAsync(createdEvent);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.ShouldBe(eventId);
            _mockEventRepository.Verify(x => x.AddAsync(It.IsAny<Event>()), Times.Once);
        }

        [Fact]
        public async Task Handle_ValidClassicalConcert_ReturnsEventId()
        {
            // Arrange
            var eventId = Guid.NewGuid();
            var command = new CreateEventCommandBuilder()
                .ForClassicalConcert()
                .WithFutureDate(90)
                .Build();

            var createdEvent = new EventBuilder()
                .WithEventId(eventId)
                .Build();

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
            var command = new CreateEventCommandBuilder()
                .ForComedyShow()
                .Build();

            var createdEvent = new EventBuilder()
                .WithEventId(eventId)
                .Build();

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
            var command = new CreateEventCommandBuilder()
                .WithName("Beyoncé Renaissance World Tour")
                .WithArtist("Beyoncé")
                .WithPrice(250)
                .Build();

            var createdEvent = new EventBuilder()
                .WithEventId(eventId)
                .Build();

            _mockEventRepository.Setup(x => x.AddAsync(It.IsAny<Event>()))
                .ReturnsAsync(createdEvent);

            _mockEmailService.Setup(x => x.SendEmail(It.IsAny<Email>()))
                .ThrowsAsync(new Exception("SMTP server unavailable"));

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

        [Theory]
        [InlineData(-500)]
        [InlineData(-100)]
        [InlineData(-50)]
        [InlineData(-1)]
        [InlineData(0)]
        public async Task Handle_InvalidPriceValues_ThrowsValidationException(int invalidPrice)
        {
            // Arrange
            var command = new CreateEventCommandBuilder()
                .WithName("Concert with Invalid Price")
                .WithPrice(invalidPrice)
                .WithArtist("Test Artist")
                .WithFutureDate(30)
                .Build();

            // Act & Assert
            await Should.ThrowAsync<ValidationException>(
                async () => await _handler.Handle(command, CancellationToken.None));

            _mockEventRepository.Verify(x => x.AddAsync(It.IsAny<Event>()), Times.Never);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(25)]
        [InlineData(100)]
        [InlineData(250)]
        [InlineData(500)]
        [InlineData(1000)]
        [InlineData(5000)]
        public async Task Handle_ValidPriceValues_ReturnsEventId(int validPrice)
        {
            // Arrange
            var eventId = Guid.NewGuid();
            var command = new CreateEventCommandBuilder()
                .WithName("Concert with Valid Price")
                .WithPrice(validPrice)
                .WithArtist("Test Artist")
                .WithFutureDate(30)
                .Build();

            var createdEvent = new EventBuilder()
                .WithEventId(eventId)
                .Build();

            _mockEventRepository.Setup(x => x.AddAsync(It.IsAny<Event>()))
                .ReturnsAsync(createdEvent);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.ShouldBe(eventId);
            _mockEventRepository.Verify(x => x.AddAsync(It.IsAny<Event>()), Times.Once);
        }

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        public async Task Handle_InvalidNameValues_ThrowsValidationException(string invalidName)
        {
            // Arrange
            var command = new CreateEventCommandBuilder()
                .WithName(invalidName)
                .WithPrice(100)
                .WithArtist("Test Artist")
                .WithFutureDate(30)
                .Build();

            // Act & Assert
            await Should.ThrowAsync<ValidationException>(
                async () => await _handler.Handle(command, CancellationToken.None));

            _mockEventRepository.Verify(x => x.AddAsync(It.IsAny<Event>()), Times.Never);
        }

        [Theory]
        [InlineData(-30)]
        [InlineData(-7)]
        [InlineData(-1)]
        public async Task Handle_PastDateValues_ThrowsValidationException(int daysFromNow)
        {
            // Arrange
            var command = new CreateEventCommandBuilder()
                .WithName("Concert in the Past")
                .WithPrice(100)
                .WithArtist("Test Artist")
                .WithDate(DateTime.Now.AddDays(daysFromNow))
                .Build();

            // Act & Assert
            await Should.ThrowAsync<ValidationException>(
                async () => await _handler.Handle(command, CancellationToken.None));

            _mockEventRepository.Verify(x => x.AddAsync(It.IsAny<Event>()), Times.Never);
        }

        [Theory]
        [InlineData(51)]
        [InlineData(75)]
        [InlineData(100)]
        public async Task Handle_NameTooLong_ThrowsValidationException(int nameLength)
        {
            // Arrange
            var command = new CreateEventCommandBuilder()
                .WithLongName(nameLength)
                .WithPrice(100)
                .WithArtist("Test Artist")
                .WithFutureDate(30)
                .Build();

            // Act & Assert
            await Should.ThrowAsync<ValidationException>(
                async () => await _handler.Handle(command, CancellationToken.None));

            _mockEventRepository.Verify(x => x.AddAsync(It.IsAny<Event>()), Times.Never);
        }

        [Fact]
        public async Task Handle_ValidExpensiveEvent_ReturnsEventId()
        {
            // Arrange
            var eventId = Guid.NewGuid();
            var command = new CreateEventCommandBuilder()
                .WithName("Exclusive VIP Gala")
                .WithHighPrice()
                .WithArtist("Multiple Celebrity Performers")
                .Build();

            var createdEvent = new EventBuilder()
                .WithEventId(eventId)
                .Build();

            _mockEventRepository.Setup(x => x.AddAsync(It.IsAny<Event>()))
                .ReturnsAsync(createdEvent);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.ShouldBe(eventId);
            _mockEventRepository.Verify(x => x.AddAsync(It.IsAny<Event>()), Times.Once);
        }

        [Fact]
        public async Task Handle_ValidEventWithMaxLengthName_ReturnsEventId()
        {
            // Arrange
            var eventId = Guid.NewGuid();
            var command = new CreateEventCommandBuilder()
                .WithLongName(50) // Exactly at the limit
                .Build();

            var createdEvent = new EventBuilder()
                .WithEventId(eventId)
                .Build();

            _mockEventRepository.Setup(x => x.AddAsync(It.IsAny<Event>()))
                .ReturnsAsync(createdEvent);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.ShouldBe(eventId);
            _mockEventRepository.Verify(x => x.AddAsync(It.IsAny<Event>()), Times.Once);
        }

        [Fact]
        public async Task Handle_ValidSportEvent_ReturnsEventId()
        {
            // Arrange
            var eventId = Guid.NewGuid();
            var command = new CreateEventCommandBuilder()
                .WithName("World Cup Final")
                .WithArtist("FIFA")
                .WithPrice(500)
                .WithDescription("The ultimate football championship match")
                .Build();

            var createdEvent = new EventBuilder()
                .ForSportEvent()
                .WithEventId(eventId)
                .Build();

            _mockEventRepository.Setup(x => x.AddAsync(It.IsAny<Event>()))
                .ReturnsAsync(createdEvent);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.ShouldBe(eventId);
            _mockEventRepository.Verify(x => x.AddAsync(It.IsAny<Event>()), Times.Once);
        }

        [Fact]
        public async Task Handle_ValidTheaterShow_ReturnsEventId()
        {
            // Arrange
            var eventId = Guid.NewGuid();
            var command = new CreateEventCommandBuilder()
                .WithName("The Lion King")
                .WithArtist("Broadway Production")
                .WithPrice(160)
                .WithDescription("Disney's award-winning musical adaptation")
                .Build();

            var createdEvent = new EventBuilder()
                .ForTheaterShow()
                .WithEventId(eventId)
                .Build();

            _mockEventRepository.Setup(x => x.AddAsync(It.IsAny<Event>()))
                .ReturnsAsync(createdEvent);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.ShouldBe(eventId);
            _mockEventRepository.Verify(x => x.AddAsync(It.IsAny<Event>()), Times.Once);
        }
    }
}
