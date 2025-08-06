using GloboTicket.TicketManagement.Domain.Entities;

namespace GloboTicket.TicketManagement.Testing.UnitTests.Events.TestDataBuilders
{
    public class EventBuilder
    {
        private Guid _eventId = Guid.NewGuid();
        private string _name = "Ed Sheeran Mathematics Tour";
        private int _price = 125;
        private string _artist = "Ed Sheeran";
        private DateTime _date = DateTime.Now.AddDays(45);
        private string _description = "Ed Sheeran's latest tour featuring songs from his Mathematics album";
        private string _imageUrl = "https://example.com/events/ed-sheeran-tour.jpg";
        private Guid _categoryId = Guid.NewGuid();

        public EventBuilder WithEventId(Guid eventId)
        {
            _eventId = eventId;
            return this;
        }

        public EventBuilder WithName(string name)
        {
            _name = name;
            return this;
        }

        public EventBuilder WithPrice(int price)
        {
            _price = price;
            return this;
        }

        public EventBuilder WithArtist(string artist)
        {
            _artist = artist;
            return this;
        }

        public EventBuilder WithDate(DateTime date)
        {
            _date = date;
            return this;
        }

        public EventBuilder WithDescription(string description)
        {
            _description = description;
            return this;
        }

        public EventBuilder WithImageUrl(string imageUrl)
        {
            _imageUrl = imageUrl;
            return this;
        }

        public EventBuilder WithCategoryId(Guid categoryId)
        {
            _categoryId = categoryId;
            return this;
        }

        public EventBuilder ForSportEvent()
        {
            _name = "Champions League Final";
            _artist = "UEFA";
            _price = 300;
            _description = "The most prestigious club football competition final";
            _imageUrl = "https://example.com/events/champions-league.jpg";
            return this;
        }

        public EventBuilder ForTheaterShow()
        {
            _name = "Hamilton";
            _artist = "Broadway Cast";
            _price = 180;
            _description = "The revolutionary musical about Alexander Hamilton";
            _imageUrl = "https://example.com/events/hamilton.jpg";
            return this;
        }

        public Event Build()
        {
            return new Event
            {
                EventId = _eventId,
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
