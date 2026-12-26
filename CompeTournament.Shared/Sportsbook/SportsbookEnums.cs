namespace CompeTournament.Shared.Sportsbook
{
    using System.Text.Json.Serialization;

    [JsonConverter(typeof(JsonStringEnumConverter<EventFormat>))]
    public enum EventFormat
    {
        HeadToHead,
        Field
    }

    [JsonConverter(typeof(JsonStringEnumConverter<EventStatus>))]
    public enum EventStatus
    {
        Scheduled,
        Live,
        Finished,
        Postponed,
        Cancelled
    }

    [JsonConverter(typeof(JsonStringEnumConverter<EntrantStatus>))]
    public enum EntrantStatus
    {
        Active,
        Scratched,
        DidNotFinish,
        Disqualified
    }

    [JsonConverter(typeof(JsonStringEnumConverter<MarketType>))]
    public enum MarketType
    {
        Winner,
        MatchResult,
        DoubleChance,
        DrawNoBet,
        Handicap,
        Total,
        HomeTotal,
        AwayTotal,
        BothScore,
        OddEven,
        CorrectScore,
        RaceWinner,
        TopFinish,
        Matchup,
        Builder,
        Special
    }

    [JsonConverter(typeof(JsonStringEnumConverter<MarketPeriod>))]
    public enum MarketPeriod
    {
        FullTime,
        FirstHalf,
        FirstPeriod
    }

    [JsonConverter(typeof(JsonStringEnumConverter<MarketStatus>))]
    public enum MarketStatus
    {
        Open,
        Suspended,
        Closed,
        Settled,
        Void
    }
}
