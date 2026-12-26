namespace CompeTournament.Shared.Betting
{
    using System.Text.Json.Serialization;

    [JsonConverter(typeof(JsonStringEnumConverter<OddsFormat>))]
    public enum OddsFormat
    {
        American,
        Decimal,
        Fractional
    }
}
