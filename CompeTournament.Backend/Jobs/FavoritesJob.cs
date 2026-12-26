namespace CompeTournament.Backend.Jobs
{
    using CompeTournament.Backend.Betting.Catalog;
    using CompeTournament.Backend.Data;
    using CompeTournament.Backend.Data.Entities;
    using CompeTournament.Backend.Helpers;
    using CompeTournament.Shared.Notifications;
    using CompeTournament.Shared.Sportsbook;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;

    public class FavoritesJob : IJob
    {
        private static readonly TimeSpan Lead = TimeSpan.FromMinutes(30);
        private static readonly TimeSpan Fresh = TimeSpan.FromHours(1);

        private readonly ApplicationDbContext _context;
        private readonly INotificationService _notifications;
        private readonly TimeProvider _clock;

        public FavoritesJob(ApplicationDbContext context, INotificationService notifications, TimeProvider clock)
        {
            _context = context;
            _notifications = notifications;
            _clock = clock;
        }

        public async Task RunAsync(CancellationToken cancellationToken)
        {
            var now = _clock.GetUtcNow().UtcDateTime;
            var limit = now + Lead;
            var recent = now - Fresh;
            var events = await _context.SportEvents.AsNoTracking()
                .Where(e => (e.Status == EventStatus.Scheduled && e.StartsAt > now && e.StartsAt <= limit)
                    || (e.Status == EventStatus.Finished && e.SettledAt > recent))
                .Include(e => e.Home)
                .Include(e => e.Away)
                .Include(e => e.Competition).ThenInclude(c => c.Sport)
                .Include(e => e.Entrants).ThenInclude(x => x.Competitor)
                .AsSplitQuery()
                .ToListAsync(cancellationToken);

            foreach (var sportEvent in events)
            {
                await AnnounceAsync(sportEvent, now);
            }
        }

        private async Task AnnounceAsync(SportEvent sportEvent, DateTime now)
        {
            var competitors = Competitors(sportEvent).ToDictionary(c => c.Id.ToString());
            var link = $"events/{sportEvent.Id}";
            var since = sportEvent.Status == EventStatus.Finished ? sportEvent.SettledAt : now - Fresh;
            var fans = await _context.Favorites.AsNoTracking()
                .Where(f => f.Kind == FavoriteKind.Competitor && competitors.Keys.Contains(f.Key))
                .Where(f => sportEvent.GroupId == null
                    || _context.GroupUsers.Any(gu => gu.GroupId == sportEvent.GroupId && gu.ApplicationUserId == f.ApplicationUserId && gu.IsAccepted && !gu.IsBlocked))
                .Where(f => !_context.Notifications.Any(n => n.ApplicationUserId == f.ApplicationUserId
                    && n.Category == NotificationCategory.Favorites
                    && n.Link == link
                    && n.CreatedAt >= since))
                .OrderBy(f => f.CreatedAt)
                .Select(f => new { f.ApplicationUserId, f.Key })
                .ToListAsync();

            foreach (var group in fans.GroupBy(f => f.ApplicationUserId).Select(g => g.First()).GroupBy(f => f.Key))
            {
                var body = sportEvent.Status == EventStatus.Finished ? Result(sportEvent, competitors[group.Key]) : Reminder(sportEvent, competitors[group.Key], now);
                if (body != null)
                {
                    await _notifications.NotifyAsync(group.Select(f => f.ApplicationUserId), new NotificationMessage(NotificationCategory.Favorites, body, link));
                }
            }
        }

        private static IEnumerable<Competitor> Competitors(SportEvent sportEvent) =>
            sportEvent.Format == EventFormat.HeadToHead
                ? new[] { sportEvent.Home, sportEvent.Away }.Where(c => c != null)
                : sportEvent.Entrants.Where(e => e.Status != EntrantStatus.Scratched).Select(e => e.Competitor).DistinctBy(c => c.Id);

        private static string Reminder(SportEvent sportEvent, Competitor competitor, DateTime now)
        {
            var minutes = (int)Math.Ceiling((sportEvent.StartsAt - now).TotalMinutes);
            var verb = sportEvent.Format == EventFormat.HeadToHead ? "juega" : "compite";
            return $"{competitor.Name} {verb} en {minutes} {(minutes == 1 ? "minuto" : "minutos")}: {sportEvent.Name}.";
        }

        private static string Result(SportEvent sportEvent, Competitor competitor)
        {
            if (sportEvent.Format == EventFormat.HeadToHead)
            {
                return Score(sportEvent, SportProfiles.Get(sportEvent.Competition.Sport.Code));
            }

            var position = sportEvent.Entrants.Where(e => e.CompetitorId == competitor.Id && e.Position != null).Min(e => e.Position);
            return position == null ? null : $"{competitor.Name} terminó en el puesto {position}: {sportEvent.Name}.";
        }

        private static string Score(SportEvent sportEvent, SportProfile profile)
        {
            var (home, away) = (sportEvent.Home.Name, sportEvent.Away.Name);
            if (profile.Family == SportFamily.Fight && sportEvent.HomeScore != sportEvent.AwayScore)
            {
                return sportEvent.HomeScore > sportEvent.AwayScore ? $"Final: {home} venció a {away}." : $"Final: {away} venció a {home}.";
            }

            return profile.HomeFirst
                ? $"Final: {home} {sportEvent.HomeScore}, {away} {sportEvent.AwayScore}."
                : $"Final: {away} {sportEvent.AwayScore}, {home} {sportEvent.HomeScore}.";
        }
    }
}
