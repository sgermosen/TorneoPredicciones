namespace CompeTournament.Backend.Betting.Catalog
{
    using CompeTournament.Backend.Data;
    using CompeTournament.Backend.Data.Entities;
    using CompeTournament.Shared;
    using CompeTournament.Shared.Sportsbook;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    public class SportsbookReader : ISportsbookReader
    {
        private const int MaxPageSize = 50;

        private readonly ApplicationDbContext _context;
        private readonly IEventAccessService _access;
        private readonly TimeProvider _clock;

        public SportsbookReader(ApplicationDbContext context, IEventAccessService access, TimeProvider clock)
        {
            _context = context;
            _access = access;
            _clock = clock;
        }

        public IQueryable<SportEvent> OpenTo(string userId)
        {
            var now = _clock.GetUtcNow().UtcDateTime;
            return _access.VisibleTo(userId)
                .Where(e => e.Status == EventStatus.Live || (e.Status == EventStatus.Scheduled && e.StartsAt > now));
        }

        public async Task<List<SportDto>> SportsAsync(string userId)
        {
            var counts = await OpenTo(userId)
                .GroupBy(e => new { e.Competition.SportId, e.Status })
                .Select(g => new { g.Key.SportId, g.Key.Status, Total = g.Count() })
                .ToListAsync();
            var sports = await _context.Sports.AsNoTracking().Where(s => s.Active).OrderBy(s => s.Order).ToListAsync();

            return sports.Select(s => new SportDto
            {
                Code = s.Code,
                Name = s.Name,
                Icon = s.Icon,
                Format = s.Format,
                Live = counts.Where(c => c.SportId == s.Id && c.Status == EventStatus.Live).Sum(c => c.Total),
                Upcoming = counts.Where(c => c.SportId == s.Id && c.Status == EventStatus.Scheduled).Sum(c => c.Total)
            }).ToList();
        }

        public async Task<List<CompetitionDto>> CompetitionsAsync(string userId, string sport)
        {
            var competitions = await OpenTo(userId)
                .Where(e => sport == null || e.Competition.Sport.Code == sport)
                .GroupBy(e => new { e.CompetitionId, e.Competition.Name, e.Competition.Country, e.Competition.IsVirtual, e.Competition.Order, Sport = e.Competition.Sport.Code })
                .Select(g => new { g.Key, Events = g.Count() })
                .ToListAsync();

            return competitions
                .OrderBy(c => c.Key.Order)
                .ThenBy(c => c.Key.Name)
                .Select(c => new CompetitionDto
                {
                    Id = c.Key.CompetitionId,
                    SportCode = c.Key.Sport,
                    Name = c.Key.Name,
                    Country = c.Key.Country,
                    IsVirtual = c.Key.IsVirtual,
                    Events = c.Events
                })
                .ToList();
        }

        public async Task<PagedResult<EventSummaryDto>> EventsAsync(string userId, EventQuery query)
        {
            var page = Math.Max(1, query.Page);
            var pageSize = Math.Clamp(query.PageSize, 1, MaxPageSize);
            var events = Filter(userId, query);
            var ordered = query.Finished ? events.OrderByDescending(e => e.StartsAt) : events.OrderBy(e => e.StartsAt);

            return new PagedResult<EventSummaryDto>
            {
                Page = page,
                PageSize = pageSize,
                Total = await events.CountAsync(),
                Items = await SummariesAsync(ordered.ThenBy(e => e.Id).Skip((page - 1) * pageSize).Take(pageSize))
            };
        }

        public async Task<EventDetailDto> EventAsync(string userId, int eventId)
        {
            var sportEvent = await _access.VisibleTo(userId)
                .Include(e => e.Competition).ThenInclude(c => c.Sport)
                .Include(e => e.Home)
                .Include(e => e.Away)
                .Include(e => e.Entrants).ThenInclude(r => r.Competitor)
                .Include(e => e.Markets).ThenInclude(m => m.Selections)
                .AsNoTracking()
                .AsSplitQuery()
                .FirstOrDefaultAsync(e => e.Id == eventId);
            return sportEvent?.ToDetailDto();
        }

        public async Task<List<EventSummaryDto>> SummariesAsync(IQueryable<SportEvent> events)
        {
            var items = await events
                .Include(e => e.Competition).ThenInclude(c => c.Sport)
                .Include(e => e.Home)
                .Include(e => e.Away)
                .Include(e => e.Entrants).ThenInclude(r => r.Competitor)
                .Include(e => e.Markets).ThenInclude(m => m.Selections)
                .AsNoTracking()
                .AsSplitQuery()
                .ToListAsync();
            return items.Select(e => e.ToSummaryDto()).ToList();
        }

        private IQueryable<SportEvent> Filter(string userId, EventQuery query)
        {
            var events = query.Finished
                ? _access.VisibleTo(userId).Where(e => e.Status == EventStatus.Finished || e.Status == EventStatus.Cancelled)
                : OpenTo(userId);

            if (query.Live)
            {
                events = events.Where(e => e.Status == EventStatus.Live);
            }

            if (!string.IsNullOrWhiteSpace(query.Sport))
            {
                events = events.Where(e => e.Competition.Sport.Code == query.Sport);
            }

            if (query.CompetitionId != null)
            {
                events = events.Where(e => e.CompetitionId == query.CompetitionId);
            }

            if (query.GroupId != null)
            {
                events = events.Where(e => e.GroupId == query.GroupId);
            }

            if (query.Format != null)
            {
                events = events.Where(e => e.Format == query.Format);
            }

            if (query.From != null)
            {
                events = events.Where(e => e.StartsAt >= query.From);
            }

            if (query.To != null)
            {
                events = events.Where(e => e.StartsAt < query.To);
            }

            foreach (var term in EventSearch.Terms(query.Search))
            {
                events = events.Where(e => e.SearchText.Contains(term));
            }

            return events;
        }
    }
}
