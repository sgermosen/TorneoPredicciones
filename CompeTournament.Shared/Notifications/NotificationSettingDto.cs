namespace CompeTournament.Shared.Notifications
{
    public class NotificationSettingDto
    {
        public NotificationCategory Category { get; set; }

        public string Name { get; set; }

        public bool Push { get; set; }
    }
}
