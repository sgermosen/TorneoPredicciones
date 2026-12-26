namespace CompeTournament.Backend.Controllers.Api
{
    using CompeTournament.Backend.Data;
    using CompeTournament.Backend.Data.Entities;
    using CompeTournament.Backend.Helpers;
    using CompeTournament.Shared.Notifications;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    [Route("api/notifications")]
    public class NotificationsApiController : ApiControllerBase
    {
        private const int MaxNotifications = 200;

        private readonly ApplicationDbContext _context;

        public NotificationsApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<NotificationDto>>> Mine(NotificationCategory? category = null)
        {
            var userId = CurrentUserId;

            var notifications = await _context.Notifications.AsNoTracking()
                .Where(n => n.ApplicationUserId == userId && (category == null || n.Category == category))
                .OrderByDescending(n => n.CreatedAt)
                .ThenByDescending(n => n.Id)
                .Take(MaxNotifications)
                .ToListAsync();

            return Ok(notifications.Select(n => n.ToDto()));
        }

        [HttpGet("settings")]
        public async Task<ActionResult<IEnumerable<NotificationSettingDto>>> Settings()
        {
            var userId = CurrentUserId;
            var saved = await _context.NotificationSettings.Where(s => s.ApplicationUserId == userId).ToDictionaryAsync(s => s.Category, s => s.Push);

            return Ok(NotificationMapper.Names.Select(c => new NotificationSettingDto
            {
                Category = c.Key,
                Name = c.Value,
                Push = saved.TryGetValue(c.Key, out var push) ? push : c.Key != NotificationCategory.Promotions
            }));
        }

        [HttpPut("settings")]
        public async Task<IActionResult> SaveSetting(NotificationSettingDto request)
        {
            var userId = CurrentUserId;
            var setting = await _context.NotificationSettings.FirstOrDefaultAsync(s => s.ApplicationUserId == userId && s.Category == request.Category);
            if (setting == null)
            {
                setting = new NotificationSetting { ApplicationUserId = userId, Category = request.Category };
                _context.NotificationSettings.Add(setting);
            }

            setting.Push = request.Push;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpGet("unread-count")]
        public async Task<ActionResult<int>> UnreadCount()
        {
            var userId = CurrentUserId;

            var count = await _context.Notifications.AsNoTracking()
                .CountAsync(n => n.ApplicationUserId == userId && n.ReadAt == null);

            return Ok(count);
        }

        [HttpPost("{id:int}/read")]
        public async Task<IActionResult> MarkRead(int id)
        {
            var userId = CurrentUserId;

            var notification = await _context.Notifications
                .FirstOrDefaultAsync(n => n.Id == id && n.ApplicationUserId == userId);
            if (notification == null)
            {
                return NotFound();
            }

            if (notification.ReadAt == null)
            {
                notification.ReadAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }

            return NoContent();
        }

        [HttpPost("read-all")]
        public async Task<IActionResult> MarkAllRead()
        {
            var userId = CurrentUserId;

            var unread = await _context.Notifications
                .Where(n => n.ApplicationUserId == userId && n.ReadAt == null)
                .ToListAsync();

            if (unread.Count > 0)
            {
                var now = DateTime.UtcNow;
                foreach (var notification in unread)
                {
                    notification.ReadAt = now;
                }

                await _context.SaveChangesAsync();
            }

            return NoContent();
        }
    }
}
