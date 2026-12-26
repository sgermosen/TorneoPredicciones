namespace CompeTournament.Backend.Controllers.Api
{
    using CompeTournament.Backend.Betting.Bets;
    using CompeTournament.Backend.Betting.Catalog;
    using CompeTournament.Backend.Data;
    using CompeTournament.Shared;
    using CompeTournament.Shared.Bets;
    using CompeTournament.Shared.Sportsbook;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    [Route("api/sportsbook")]
    public class SportsbookApiController : ApiControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ISportsbookReader _reader;
        private readonly IEventAccessService _access;
        private readonly IEventInsightsService _insights;
        private readonly IBuilderService _builder;

        public SportsbookApiController(ApplicationDbContext context, ISportsbookReader reader, IEventAccessService access, IEventInsightsService insights, IBuilderService builder)
        {
            _context = context;
            _reader = reader;
            _access = access;
            _insights = insights;
            _builder = builder;
        }

        [HttpGet("sports")]
        public async Task<ActionResult<List<SportDto>>> Sports() => Ok(await _reader.SportsAsync(CurrentUserId));

        [HttpGet("competitions")]
        public async Task<ActionResult<List<CompetitionDto>>> Competitions(string sport = null) =>
            Ok(await _reader.CompetitionsAsync(CurrentUserId, sport));

        [HttpGet("events")]
        public async Task<ActionResult<PagedResult<EventSummaryDto>>> Events([FromQuery] EventQuery query) =>
            Ok(await _reader.EventsAsync(CurrentUserId, query));

        [HttpGet("events/{id:int}")]
        public async Task<ActionResult<EventDetailDto>> Event(int id)
        {
            var sportEvent = await _reader.EventAsync(CurrentUserId, id);
            return sportEvent == null ? NotFound(new { message = "El evento no existe." }) : Ok(sportEvent);
        }

        [HttpGet("events/{id:int}/insights")]
        public async Task<ActionResult<EventInsightsDto>> Insights(int id)
        {
            return await _access.CanViewAsync(id, CurrentUserId)
                ? Ok(await _insights.GetAsync(id))
                : NotFound(new { message = "El evento no existe." });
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
    }
}
