namespace CompeTournament.Shared.Sportsbook
{
    using System.Text.Json.Serialization;

    [JsonConverter(typeof(JsonStringEnumConverter<FavoriteKind>))]
    public enum FavoriteKind
    {
        Sport = 1,
        Competition = 2,
        Competitor = 3
    }

    public class FavoriteDto
    {
        public FavoriteKind Kind { get; set; }

        public string Key { get; set; }

        public string Name { get; set; }
    }
}
