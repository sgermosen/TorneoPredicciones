namespace CompeTournament.Shared.Groups
{
    using System.Text.Json.Serialization;

    [JsonConverter(typeof(JsonStringEnumConverter<GroupRole>))]
    public enum GroupRole
    {
        Member = 0,
        Spectator = 1,
        Moderator = 2,
        Referee = 3,
        Admin = 4,
        Owner = 5
    }
}
