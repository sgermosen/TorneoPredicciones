namespace CompeTournament.Backend.Helpers
{
    using CompeTournament.Backend.Betting.Events;
    using CompeTournament.Backend.Data;
    using CompeTournament.Backend.Data.Entities;
    using CompeTournament.Shared.Notifications;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    public class DbNotificationService : INotificationService
    {
        private const int MaxLength = 300;

        private readonly ApplicationDbContext _context;
        private readonly IEnumerable<INotificationFilter> _filters;
        private readonly ISportsbookNotifier _notifier;
        private readonly IPushSender _pushSender;
        private readonly ILogger<DbNotificationService> _logger;

        public DbNotificationService(
            ApplicationDbContext context,
            IEnumerable<INotificationFilter> filters,
            ISportsbookNotifier notifier,
            IPushSender pushSender,
            ILogger<DbNotificationService> logger)
        {
            _context = context;
            _filters = filters;
            _notifier = notifier;
            _pushSender = pushSender;
            _logger = logger;
        }

        public Task NotifyAsync(string userId, NotificationMessage message) => NotifyAsync(new[] { userId }, message);

        public async Task NotifyAsync(IEnumerable<string> userIds, NotificationMessage message)
        {
            var recipients = (userIds ?? Enumerable.Empty<string>()).Where(id => !string.IsNullOrWhiteSpace(id)).Distinct().ToList();
            foreach (var filter in _filters)
            {
                recipients = await filter.KeepAsync(recipients, message.Category);
            }

            if (message.Category == NotificationCategory.Promotions)
            {
                recipients = await WithPushAsync(recipients, message.Category);
            }

            if (recipients.Count == 0)
            {
                return;
            }

            var saved = recipients.Select(userId => new Notification
            {
                ApplicationUserId = userId,
                Category = message.Category,
                Body = message.Body.Length > MaxLength ? message.Body[..MaxLength] : message.Body,
                Link = message.Link
            }).ToList();
            _context.Notifications.AddRange(saved);
            await _context.SaveChangesAsync();

            foreach (var notification in saved)
            {
                await _notifier.SendToUserAsync(notification.ApplicationUserId, "NotificationReceived", notification.ToDto());
            }

            await PushAsync(recipients, message);
        }

        private async Task PushAsync(List<string> recipients, NotificationMessage message)
        {
            try
            {
                var allowed = await WithPushAsync(recipients, message.Category);
                var tokens = await _context.DeviceTokens
                    .Where(d => allowed.Contains(d.ApplicationUserId))
                    .Select(d => d.Token)
                    .ToListAsync();

                if (tokens.Count > 0)
                {
                    await _pushSender.SendAsync(tokens, message);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "No se pudo enviar el push; la notificacion en la bandeja si quedo guardada.");
            }
        }

        private async Task<List<string>> WithPushAsync(List<string> userIds, NotificationCategory category)
        {
            var settings = await _context.NotificationSettings
                .Where(s => s.Category == category && userIds.Contains(s.ApplicationUserId))
                .ToDictionaryAsync(s => s.ApplicationUserId, s => s.Push);
            return userIds.Where(id => settings.TryGetValue(id, out var push) ? push : category != NotificationCategory.Promotions).ToList();
        }
    }
}
