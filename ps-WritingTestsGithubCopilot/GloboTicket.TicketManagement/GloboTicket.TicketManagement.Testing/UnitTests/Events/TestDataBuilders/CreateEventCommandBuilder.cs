using GloboTicket.TicketManagement.Application.Features.Events.Commands.CreateEvent;

namespace GloboTicket.TicketManagement.Testing.UnitTests.Events.TestDataBuilders
{
    public class CreateEventCommandBuilder
    {
        private string _name = "Taylor Swift - Eras Tour";
        private int _price = 150;
        private string _artist = "Taylor Swift";
        private DateTime _date = DateTime.Now.AddDays(60);
        private string _description = "The Eras Tour celebrates all musical eras of Taylor Swift's career";
        private string _imageUrl = "https://example.com/events/taylor-swift-eras-tour.jpg";
        private Guid _categoryId = Guid.NewGuid();

        public CreateEventCommandBuilder WithName(string name)
        {
            _name = name;
            return this;
        }

        public CreateEventCommandBuilder WithPrice(int price)
        {
            _price = price;
            return this;
        }

        public CreateEventCommandBuilder WithVeryLowPrice()
        {
            _price = 1;
            return this;
        }

        public CreateEventCommandBuilder WithMidRangePrice()
        {
            _price = 150;
            return this;
        }

        public CreateEventCommandBuilder WithPremiumPrice()
        {
            _price = 500;
            return this;
        }

        public CreateEventCommandBuilder WithLuxuryPrice()
        {
            _price = 2000;
            return this;
        }

        public CreateEventCommandBuilder WithArtist(string artist)
        {
            _artist = artist;
            return this;
        }

        public CreateEventCommandBuilder WithDate(DateTime date)
        {
            _date = date;
            return this;
        }

        public CreateEventCommandBuilder WithFutureDate(int daysFromNow = 30)
        {
            _date = DateTime.Now.AddDays(daysFromNow);
            return this;
        }

        public CreateEventCommandBuilder WithPastDate(int daysBefore = 1)
        {
            _date = DateTime.Now.AddDays(-daysBefore);
            return this;
        }

        public CreateEventCommandBuilder WithDescription(string description)
        {
            _description = description;
            return this;
        }

        public CreateEventCommandBuilder WithImageUrl(string imageUrl)
        {
            _imageUrl = imageUrl;
            return this;
        }

        public CreateEventCommandBuilder WithCategoryId(Guid categoryId)
        {
            _categoryId = categoryId;
            return this;
        }

        public CreateEventCommandBuilder WithEmptyName()
        {
            _name = string.Empty;
            return this;
        }

        public CreateEventCommandBuilder WithNullName()
        {
            _name = null;
            return this;
        }

        public CreateEventCommandBuilder WithLongName(int length = 51)
        {
            _name = new string('A', length);
            return this;
        }

        public CreateEventCommandBuilder WithNegativePrice()
        {
            _price = -50;
            return this;
        }

        public CreateEventCommandBuilder WithZeroPrice()
        {
            _price = 0;
            return this;
        }

        public CreateEventCommandBuilder WithHighPrice()
        {
            _price = 5000;
            return this;
        }

        public CreateEventCommandBuilder ForRockConcert()
        {
            _name = "Metallica World Tour";
            _artist = "Metallica";
            _price = 120;
            _description = "Heavy metal legends return with their world tour";
            _imageUrl = "https://example.com/events/metallica-tour.jpg";
            return this;
        }

        public CreateEventCommandBuilder ForClassicalConcert()
        {
            _name = "Vienna Philharmonic Orchestra";
            _artist = "Vienna Philharmonic";
            _price = 200;
            _description = "An evening of classical masterpieces";
            _imageUrl = "https://example.com/events/vienna-philharmonic.jpg";
            return this;
        }

        public CreateEventCommandBuilder ForComedyShow()
        {
            _name = "Stand-Up Comedy Night";
            _artist = "Dave Chappelle";
            _price = 85;
            _description = "An evening of hilarious stand-up comedy";
            _imageUrl = "https://example.com/events/comedy-night.jpg";
            return this;
        }

        public CreateEventCommand Build()
        {
            return new CreateEventCommand
            {
                Name = _name,
                Price = _price,
                Artist = _artist,
                Date = _date,
                Description = _description,
                ImageUrl = _imageUrl,
                CategoryId = _categoryId
            };
        }
    }
}
