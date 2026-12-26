namespace CompeTournament.Shared.Sportsbook
{
    using System.Collections.Generic;

    public class EventDetailDto : EventSummaryDto
    {
        public string Venue { get; set; }

        public int? Distance { get; set; }

        public string Surface { get; set; }

        public string Conditions { get; set; }

        public int? HalfHomeScore { get; set; }

        public int? HalfAwayScore { get; set; }

        public int? FirstHomeScore { get; set; }

        public int? FirstAwayScore { get; set; }

        public List<EntrantDto> Entrants { get; set; } = new List<EntrantDto>();

        public List<MarketDto> Markets { get; set; } = new List<MarketDto>();
    }
}
