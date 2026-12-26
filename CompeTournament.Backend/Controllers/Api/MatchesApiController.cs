namespace CompeTournament.Backend.Controllers.Api
{
    using CompeTournament.Backend.Data;
    using CompeTournament.Backend.Groups;
    using CompeTournament.Backend.Helpers;
    using CompeTournament.Shared.Tournaments;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    [Route("api/matches")]
    public class MatchesApiController : ApiControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IMatchClosingService _matchClosingService;
        private readonly IGroupAccessService _groupAccess;
        private readonly TimeProvider _clock;

        public MatchesApiController(
            ApplicationDbContext context,
            IMatchClosingService matchClosingService,
            IGroupAccessService groupAccess,
            TimeProvider clock)
        {
            _context = context;
            _matchClosingService = matchClosingService;
            _groupAccess = groupAccess;
            _clock = clock;
        }

        [HttpPost("{id:int}/close")]
        public async Task<IActionResult> Close(int id, [FromBody] CloseMatchRequest request)
        {
            var match = await _context.Matches
                .Include(m => m.Group)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);
            if (match == null)
            {
                return NotFound(new { message = "El partido no existe." });
            }

            if (!await _groupAccess.CanAsync(match.GroupId, User, GroupPermission.Settle))
            {
                return StatusCode(403, new { message = "No gestionas este torneo." });
            }

            var closed = await _matchClosingService.CloseMatchAsync(id, request.LocalPoints, request.VisitorPoints);
            if (!closed)
            {
                return Conflict(new { message = "El partido ya está cerrado." });
            }

            return NoContent();
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<MatchDto>> GetById(int id)
        {
            var userId = CurrentUserId;

            var match = await _context.Matches
                .Where(m => m.Id == id)
                .Include(m => m.Group)
                .Include(m => m.Local)
                .Include(m => m.Visitor)
                .Include(m => m.Status)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            if (match == null)
            {
                return NotFound();
            }

            if (!await _groupAccess.CanViewAsync(match.GroupId, User))
            {
                return StatusCode(403, new { message = "Este torneo es privado; necesitas una invitación." });
            }

            var prediction = await _context.Predictions
                .Where(p => p.MatchId == id && p.CreatedBy == userId)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            return Ok(match.ToDto(prediction, match.Group.PredictionCutoffMinutes, _clock.GetUtcNow().UtcDateTime));
        }
    }
}
