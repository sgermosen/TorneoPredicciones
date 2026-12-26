namespace CompeTournament.Backend.Controllers.Api
{
    using CompeTournament.Backend.Betting.Bets;
    using CompeTournament.Backend.Betting.Catalog;
    using CompeTournament.Backend.Data;
    using CompeTournament.Backend.Data.Entities;
    using CompeTournament.Shared;
    using CompeTournament.Shared.Bets;
    using CompeTournament.Shared.Sportsbook;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    [Route("api/sportsbook")]
    public class SportsbookApiController : ApiControllerBase
    {
        private const int MaxPageSize = 50;

        private readonly ApplicationDbContext _context;
        private readonly IEventAccessService _access;
        private readonly IBuilderService _builder;
        private readonly TimeProvider _clock;

        public SportsbookApiController(ApplicationDbContext context, IEventAccessService access, IBuilderService builder, TimeProvider clock)
        {
            _builder = builder;
            _context = context;
            _access = access;
            _clock = clock;
        }

        [HttpGet("sports")]
        public async Task<ActionResult<List<SportDto>>> Sports()
        {
            var now = _clock.GetUtcNow().UtcDateTime;
            var counts = await _access.VisibleTo(CurrentUserId)
                .Where(e => e.Status == EventStatus.Live || (e.Status == EventStatus.Scheduled && e.StartsAt > now))
                .GroupBy(e => new { e.Competition.SportId, e.Status })
                .Select(g => new { g.Key.SportId, g.Key.Status, Total = g.Count() })
                .ToListAsync();
            var sports = await _context.Sports.AsNoTracking().Where(s => s.Active).OrderBy(s => s.Order).ToListAsync();

            return Ok(sports.Select(s => new SportDto
            {
                Code = s.Code,
                Name = s.Name,
                Icon = s.Icon,
                Format = s.Format,
                Live = counts.Where(c => c.SportId == s.Id && c.Status == EventStatus.Live).Sum(c => c.Total),
                Upcoming = counts.Where(c => c.SportId == s.Id && c.Status == EventStatus.Scheduled).Sum(c => c.Total)
            }).ToList());
        }

        [HttpGet("competitions")]
        public async Task<ActionResult<List<CompetitionDto>>> Competitions(string sport = null)
        {
            var now = _clock.GetUtcNow().UtcDateTime;
            var competitions = await _access.VisibleTo(CurrentUserId)
                .Where(e => e.Status == EventStatus.Live || (e.Status == EventStatus.Scheduled && e.StartsAt > now))
                .Where(e => sport == null || e.Competition.Sport.Code == sport)
                .GroupBy(e => new { e.CompetitionId, e.Competition.Name, e.Competition.Country, e.Competition.IsVirtual, e.Competition.Order, Sport = e.Competition.Sport.Code })
                .Select(g => new { g.Key, Events = g.Count() })
                .ToListAsync();

            return Ok(competitions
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
                .ToList());
        }

        [HttpGet("events")]
        public async Task<ActionResult<PagedResult<EventSummaryDto>>> Events([FromQuery] EventQuery query)
        {
            var now = _clock.GetUtcNow().UtcDateTime;
            var page = Math.Max(1, query.Page);
            var pageSize = Math.Clamp(query.PageSize, 1, MaxPageSize);
            var events = Filter(_access.VisibleTo(CurrentUserId), query, now);

            var items = await (query.Finished ? events.OrderByDescending(e => e.StartsAt) : events.OrderBy(e => e.StartsAt))
                .ThenBy(e => e.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Include(e => e.Competition).ThenInclude(c => c.Sport)
                .Include(e => e.Home)
                .Include(e => e.Away)
                .Include(e => e.Entrants)
                .Include(e => e.Markets).ThenInclude(m => m.Selections)
                .AsNoTracking()
                .AsSplitQuery()
                .ToListAsync();

            return Ok(new PagedResult<EventSummaryDto>
            {
                Page = page,
                PageSize = pageSize,
                Total = await events.CountAsync(),
                Items = items.Select(e => e.ToSummaryDto()).ToList()
            });
        }

        [HttpGet("events/{id:int}")]
        public async Task<ActionResult<EventDetailDto>> Event(int id)
        {
            var sportEvent = await _access.VisibleTo(CurrentUserId)
                .Include(e => e.Competition).ThenInclude(c => c.Sport)
                .Include(e => e.Home)
                .Include(e => e.Away)
                .Include(e => e.Entrants).ThenInclude(r => r.Competitor)
                .Include(e => e.Markets).ThenInclude(m => m.Selections)
                .AsNoTracking()
                .AsSplitQuery()
                .FirstOrDefaultAsync(e => e.Id == id);

            return sportEvent == null ? NotFound(new { message = "El evento no existe." }) : Ok(sportEvent.ToDetailDto());
        }

        [HttpPost("events/{id:int}/builder")]
        public async Task<ActionResult<BuilderQuoteDto>> Builder(int id, BuilderRequest request)
        {
            return await _access.CanViewAsync(id, CurrentUserId)
                ? FromResult(await _builder.CreateAsync(id, request))
                : NotFound(new { message = "El evento no existe." });
        }

        [HttpGet("selections/{id:int}/history")]
        public async Task<ActionResult<List<OddsPointDto>>> History(int id)
        {
            var eventId = await _context.Selections.Where(s => s.Id == id).Select(s => s.Market.SportEventId).FirstOrDefaultAsync();
            if (!await _access.CanViewAsync(eventId, CurrentUserId))
            {
                return NotFound(new { message = "La selección no existe." });
            }

            return Ok(await _context.OddsChanges
                .Where(c => c.SelectionId == id)
                .OrderBy(c => c.Id)
                .Select(c => new OddsPointDto { Odds = c.Odds, ChangedAt = c.ChangedAt })
                .ToListAsync());
        }

        private static IQueryable<SportEvent> Filter(IQueryable<SportEvent> events, EventQuery query, DateTime now)
        {
            if (query.Finished)
            {
                events = events.Where(e => e.Status == EventStatus.Finished);
            }
            else if (query.Live)
            {
                events = events.Where(e => e.Status == EventStatus.Live);
            }
            else
            {
                events = events.Where(e => e.Status == EventStatus.Live || (e.Status == EventStatus.Scheduled && e.StartsAt > now));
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

            if (query.From != null)
            {
                events = events.Where(e => e.StartsAt >= query.From);
            }

            if (query.To != null)
            {
                events = events.Where(e => e.StartsAt < query.To);
            }

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var term = query.Search.Trim().ToLower();
                events = events.Where(e => e.Name.ToLower().Contains(term) || e.Competition.Name.ToLower().Contains(term));
            }

            return events;
        }
    }
}
