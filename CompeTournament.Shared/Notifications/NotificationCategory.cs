namespace CompeTournament.Shared.Notifications
{
    using System.Text.Json.Serialization;

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum NotificationCategory
    {
        System,
        Results,
        Bets,
        Group,
        Challenges,
        Contests,
        Rewards,
        Promotions,
        Favorites
    }
}
