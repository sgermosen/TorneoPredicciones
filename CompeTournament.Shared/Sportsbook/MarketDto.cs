namespace CompeTournament.Shared.Sportsbook
{
    using System.Collections.Generic;

    public class MarketDto
    {
        public int Id { get; set; }

        public MarketType Type { get; set; }

        public MarketPeriod Period { get; set; }

        public string Name { get; set; }

        public decimal? Line { get; set; }

        public MarketStatus Status { get; set; }

        public string SuspendReason { get; set; }

        public bool IsMain { get; set; }

        public decimal Overround { get; set; }

        public List<SelectionDto> Selections { get; set; } = new List<SelectionDto>();
    }
}
