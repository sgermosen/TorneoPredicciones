namespace CompeTournament.Shared.Wallets
{
    using System.Text.Json.Serialization;

    [JsonConverter(typeof(JsonStringEnumConverter<WalletKind>))]
    public enum WalletKind
    {
        Personal = 1,
        Group = 2,
        Contest = 3,
        Points = 4,
        GroupPoints = 5
    }
}
