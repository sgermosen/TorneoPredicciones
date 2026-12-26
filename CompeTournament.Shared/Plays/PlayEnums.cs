namespace CompeTournament.Shared.Plays
{
    using System.Text.Json.Serialization;

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum PlayProduct
    {
        Bet,
        Pool,
        Challenge,
        Contest,
        FlashPool,
        Prediction
    }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum PlayOutcome
    {
        Open,
        Won,
        Lost,
        Void,
        CashedOut,
        Cancelled
    }
}
