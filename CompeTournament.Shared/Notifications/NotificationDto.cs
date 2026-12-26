namespace CompeTournament.Shared.Notifications
{
    using System;

    public class NotificationDto
    {
        public int Id { get; set; }

        public NotificationCategory Category { get; set; }

        public string Body { get; set; }

        public string Link { get; set; }

        public bool IsRead { get; set; }

        public DateTime? CreatedAt { get; set; }
    }
}
