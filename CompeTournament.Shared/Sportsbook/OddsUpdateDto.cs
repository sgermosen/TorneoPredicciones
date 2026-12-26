namespace CompeTournament.Shared.Sportsbook
{
    using System.Collections.Generic;

    public class OddsUpdateDto
    {
        public EventSummaryDto Event { get; set; }

        public List<MarketDto> Markets { get; set; } = new List<MarketDto>();
    }
}
