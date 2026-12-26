namespace CompeTournament.Backend.Helpers
{
    using CompeTournament.Shared.Notifications;

    public class NotificationMessage
    {
        public NotificationMessage(NotificationCategory category, string body, string link = null)
        {
            Category = category;
            Body = body;
            Link = link;
        }

        public NotificationCategory Category { get; }

        public string Body { get; }

        public string Link { get; }
    }
}
