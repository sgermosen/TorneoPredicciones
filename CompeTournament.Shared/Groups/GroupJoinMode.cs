namespace CompeTournament.Shared.Groups
{
    using System.Text.Json.Serialization;

    [JsonConverter(typeof(JsonStringEnumConverter<GroupJoinMode>))]
    public enum GroupJoinMode
    {
        Approval = 0,
        Open = 1,
        InviteOnly = 2
    }
}
