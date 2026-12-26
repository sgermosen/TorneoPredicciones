namespace CompeTournament.Backend.Helpers
{
    using CompeTournament.Backend.Data.Entities;
    using CompeTournament.Shared.Notifications;
    using System.Collections.Generic;

    public static class NotificationMapper
    {
        public static readonly IReadOnlyDictionary<NotificationCategory, string> Names = new Dictionary<NotificationCategory, string>
        {
            [NotificationCategory.Results] = "Resultados y puntos",
            [NotificationCategory.Bets] = "Mis jugadas",
            [NotificationCategory.Favorites] = "Mis equipos favoritos",
            [NotificationCategory.Group] = "Mis grupos",
            [NotificationCategory.Challenges] = "Retos",
            [NotificationCategory.Contests] = "Torneos",
            [NotificationCategory.Rewards] = "Misiones y logros",
            [NotificationCategory.System] = "Cuenta y seguridad",
            [NotificationCategory.Promotions] = "Novedades de la app"
        };

        public static NotificationDto ToDto(this Notification notification)
        {
            return new NotificationDto
            {
                Id = notification.Id,
                Category = notification.Category,
                Body = notification.Body,
                Link = notification.Link,
                IsRead = notification.ReadAt != null,
                CreatedAt = notification.CreatedAt
            };
        }
    }
}
