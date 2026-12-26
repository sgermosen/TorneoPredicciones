namespace CompeTournament.Shared.Sportsbook
{
    using System;
    using System.Collections.Generic;

    public class EventSummaryDto
    {
        public int Id { get; set; }

        public string SportCode { get; set; }

        public int CompetitionId { get; set; }

        public string Competition { get; set; }

        public int? GroupId { get; set; }

        public string Name { get; set; }

        public EventFormat Format { get; set; }

        public EventStatus Status { get; set; }

        public DateTime StartsAt { get; set; }

        public string Round { get; set; }

        public CompetitorDto Home { get; set; }

        public CompetitorDto Away { get; set; }

        public bool HomeFirst { get; set; }

        public int? HomeScore { get; set; }

        public int? AwayScore { get; set; }

        public string Clock { get; set; }

        public double Progress { get; set; }

        public bool Suspended { get; set; }

        public string SuspendReason { get; set; }

        public bool IsVirtual { get; set; }

        public int EntrantsCount { get; set; }

        public List<EntrantDto> Finishers { get; set; } = new List<EntrantDto>();

        public int MarketsCount { get; set; }

        public List<MarketDto> MainMarkets { get; set; } = new List<MarketDto>();
    }
}
