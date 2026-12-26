namespace CompeTournament.Shared.Bets
{
    using CompeTournament.Shared.Sportsbook;
    using System;
    using System.Collections.Generic;

    public class SlipQuoteDto
    {
        public BetKind Kind { get; set; }

        public string KindName { get; set; }

        public int Lines { get; set; }

        public long Stake { get; set; }

        public long TotalStake { get; set; }

        public decimal Odds { get; set; }

        public decimal WinChance { get; set; }

        public long PotentialPayout { get; set; }

        public long MinStake { get; set; }

        public long MaxStake { get; set; }

        public long Balance { get; set; }

        public bool IsLive { get; set; }

        public bool CanPlace { get; set; }

        public List<SlipLegDto> Legs { get; set; } = new List<SlipLegDto>();

        public List<SlipProblemDto> Problems { get; set; } = new List<SlipProblemDto>();

        public List<SystemOptionDto> Systems { get; set; } = new List<SystemOptionDto>();
    }

    public class SlipLegDto
    {
        public int SelectionId { get; set; }

        public int EventId { get; set; }

        public string SportCode { get; set; }

        public string EventName { get; set; }

        public DateTime StartsAt { get; set; }

        public EventStatus EventStatus { get; set; }

        public string MarketName { get; set; }

        public string SelectionName { get; set; }

        public decimal? Line { get; set; }

        public decimal Odds { get; set; }

        public decimal RequestedOdds { get; set; }

        public bool IsBanker { get; set; }

        public bool IsAvailable { get; set; }

        public string HomeStarter { get; set; }

        public string AwayStarter { get; set; }
    }

    public class SlipProblemDto
    {
        public string Code { get; set; }

        public string Message { get; set; }

        public int? SelectionId { get; set; }
    }

    public class SystemOptionDto
    {
        public string Name { get; set; }

        public List<int> Folds { get; set; } = new List<int>();

        public int Lines { get; set; }
    }
}
