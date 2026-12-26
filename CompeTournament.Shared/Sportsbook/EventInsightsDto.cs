namespace CompeTournament.Shared.Sportsbook
{
    using System;
    using System.Collections.Generic;
    using System.Text.Json.Serialization;

    [JsonConverter(typeof(JsonStringEnumConverter<PastResult>))]
    public enum PastResult
    {
        Won,
        Drawn,
        Lost
    }

    public class EventInsightsDto
    {
        public List<PastEventDto> HomeForm { get; set; } = new List<PastEventDto>();

        public List<PastEventDto> AwayForm { get; set; } = new List<PastEventDto>();

        public List<PastEventDto> HeadToHead { get; set; } = new List<PastEventDto>();

        public List<RunnerFormDto> Runners { get; set; } = new List<RunnerFormDto>();

        public List<MarketTrendDto> Trends { get; set; } = new List<MarketTrendDto>();
    }

    public class PastEventDto
    {
        public int EventId { get; set; }

        public DateTime StartsAt { get; set; }

        public string Opponent { get; set; }

        public bool AtHome { get; set; }

        public int Score { get; set; }

        public int OpponentScore { get; set; }

        public PastResult Result { get; set; }
    }

    public class RunnerFormDto
    {
        public int EntrantId { get; set; }

        public int Starts { get; set; }

        public int Wins { get; set; }

        public List<int?> LastPositions { get; set; } = new List<int?>();
    }

    public class MarketTrendDto
    {
        public int MarketId { get; set; }

        public string Name { get; set; }

        public int Players { get; set; }

        public List<SelectionTrendDto> Selections { get; set; } = new List<SelectionTrendDto>();
    }

    public class SelectionTrendDto
    {
        public int SelectionId { get; set; }

        public string Name { get; set; }

        public decimal Share { get; set; }
    }
}
