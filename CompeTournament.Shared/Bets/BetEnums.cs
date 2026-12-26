namespace CompeTournament.Shared.Bets
{
    using System.Text.Json.Serialization;

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum BetKind
    {
        Single,
        Combo,
        System,
        Teaser,
        Conditional,
        Reverse
    }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum BetStatus
    {
        Open,
        Won,
        Lost,
        Void,
        Partial,
        CashedOut,
        Cancelled
    }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum OddsPolicy
    {
        Exact,
        Better,
        Any
    }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum VoucherKind
    {
        FreeBet,
        Boost,
        Insurance
    }
}
