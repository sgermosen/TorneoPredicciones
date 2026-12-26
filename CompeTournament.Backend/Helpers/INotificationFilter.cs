namespace CompeTournament.Backend.Helpers
{
    using CompeTournament.Shared.Notifications;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface INotificationFilter
    {
        Task<List<string>> KeepAsync(List<string> userIds, NotificationCategory category);
    }
}
