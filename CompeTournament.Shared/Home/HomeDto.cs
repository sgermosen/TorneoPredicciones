namespace CompeTournament.Shared.Home
{
    using CompeTournament.Shared.Sportsbook;
    using System.Collections.Generic;

    public class HomeDto
    {
        public List<SportDto> Sports { get; set; } = new List<SportDto>();

        public EventSummaryDto Featured { get; set; }

        public List<EventSummaryDto> Live { get; set; } = new List<EventSummaryDto>();

        public List<EventSummaryDto> Favorites { get; set; } = new List<EventSummaryDto>();

        public List<EventSummaryDto> Races { get; set; } = new List<EventSummaryDto>();

        public List<EventSummaryDto> Upcoming { get; set; } = new List<EventSummaryDto>();

        public List<PopularPickDto> Popular { get; set; } = new List<PopularPickDto>();
    }

    public class PopularPickDto
    {
        public int SelectionId { get; set; }

        public string SelectionName { get; set; }

        public decimal Odds { get; set; }

        public int MarketId { get; set; }

        public string MarketName { get; set; }

        public int EventId { get; set; }

        public string EventName { get; set; }

        public string SportCode { get; set; }

        public int Players { get; set; }

        public decimal Share { get; set; }
    }
}
