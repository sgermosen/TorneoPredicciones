namespace CompeTournament.Backend.Controllers.Api
{
    using CompeTournament.Backend.Betting.Bets;
    using CompeTournament.Backend.Data;
    using CompeTournament.Backend.Data.Entities;
    using CompeTournament.Backend.Helpers;
    using CompeTournament.Shared;
    using CompeTournament.Shared.Bets;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    [Route("api/bets")]
    public class BetsApiController : ApiControllerBase
    {
        private const int MaxPageSize = 50;

        private readonly ApplicationDbContext _context;
        private readonly IBetService _bets;
        private readonly IBetAccessService _access;
        private readonly TimeProvider _clock;

        public BetsApiController(ApplicationDbContext context, IBetService bets, IBetAccessService access, TimeProvider clock)
        {
            _context = context;
            _bets = bets;
            _access = access;
            _clock = clock;
        }

        [HttpPost("quote")]
        public async Task<ActionResult<SlipQuoteDto>> Quote(SlipRequest request) => Ok(await _bets.QuoteAsync(CurrentUserId, request));

        [HttpPost]
        public async Task<ActionResult<BetDto>> Place(SlipRequest request)
        {
            var result = await _bets.PlaceAsync(CurrentUserId, request);
            if (result.Error == ServiceError.Conflict)
            {
                return Conflict(new { message = result.Message, quote = await _bets.QuoteAsync(CurrentUserId, request) });
            }

            return result.Succeeded ? Ok(ToDto(result.Value)) : Failure(result);
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<BetDto>>> Mine([FromQuery] BetQuery query)
        {
            var bets = _context.Bets.Where(b => b.ApplicationUserId == CurrentUserId);
            if (query.Open != null)
            {
                bets = query.Open == true ? bets.Where(b => b.Status == BetStatus.Open) : bets.Where(b => b.Status != BetStatus.Open);
            }

            if (query.GroupId != null)
            {
                bets = bets.Where(b => b.GroupId == query.GroupId);
            }

            if (query.ContestEntryId != null)
            {
                bets = bets.Where(b => b.ContestEntryId == query.ContestEntryId);
            }

            var page = Math.Max(1, query.Page);
            var pageSize = Math.Clamp(query.PageSize, 1, MaxPageSize);
            var ids = await bets.OrderByDescending(b => b.Id).Skip((page - 1) * pageSize).Take(pageSize).Select(b => b.Id).ToListAsync();
            var items = await _context.Bets.Where(b => ids.Contains(b.Id)).WithDetails().AsNoTracking().AsSplitQuery().ToListAsync();

            return Ok(new PagedResult<BetDto>
            {
                Page = page,
                PageSize = pageSize,
                Total = await bets.CountAsync(),
                Items = items.OrderByDescending(b => b.Id).Select(ToDto).ToList()
            });
        }

        [HttpGet("{code}")]
        public async Task<ActionResult<BetDto>> Get(string code)
        {
            var bet = await _access.VisibleTo(CurrentUserId).Where(b => b.Code == code).WithDetails().AsNoTracking().AsSplitQuery().FirstOrDefaultAsync();
            return bet == null ? NotFound(new { message = "La jugada no existe o es privada." }) : Ok(ToDto(bet));
        }

        [HttpDelete("{code}")]
        public async Task<IActionResult> Cancel(string code) => FromResult(await _bets.CancelAsync(CurrentUserId, code));

        [HttpGet("{code}/cashout")]
        public async Task<ActionResult<CashOutQuoteDto>> CashOutValue(string code) => FromResult(await _bets.CashOutValueAsync(CurrentUserId, code));

        [HttpPost("{code}/cashout")]
        public async Task<ActionResult<BetDto>> CashOut(string code, CashOutRequest request)
        {
            var result = await _bets.CashOutAsync(CurrentUserId, code, request);
            return result.Succeeded ? Ok(ToDto(result.Value)) : Failure(result);
        }

        [HttpPut("{code}/auto-cashout")]
        public async Task<IActionResult> AutoCashOut(string code, AutoCashOutRequest request) =>
            FromResult(await _bets.SetAutoCashOutAsync(CurrentUserId, code, request.Value));

        [HttpGet("{code}/slip")]
        public async Task<ActionResult<SlipRequest>> Copy(string code) => FromResult(await _bets.CopyAsync(CurrentUserId, code));

        [HttpPut("{code}/share")]
        public async Task<IActionResult> Share(string code, [FromQuery] bool shared = true)
        {
            var updated = await _context.Bets
                .Where(b => b.Code == code && b.ApplicationUserId == CurrentUserId)
                .ExecuteUpdateAsync(b => b.SetProperty(x => x.IsShared, shared));
            return updated == 0 ? NotFound(new { message = "La jugada no existe." }) : NoContent();
        }

        [HttpGet("vouchers")]
        public async Task<ActionResult<List<VoucherDto>>> Vouchers()
        {
            var now = _clock.GetUtcNow().UtcDateTime;
            return Ok(await _context.Vouchers
                .Where(v => v.ApplicationUserId == CurrentUserId && v.UsedAt == null && v.ExpiresAt > now)
                .OrderBy(v => v.ExpiresAt)
                .Select(v => new VoucherDto
                {
                    Id = v.Id,
                    Kind = v.Kind,
                    Name = v.Name,
                    Value = v.Value,
                    MinOdds = v.MinOdds,
                    MinLegs = v.MinLegs,
                    MaxStake = v.MaxStake,
                    ExpiresAt = v.ExpiresAt
                })
                .ToListAsync());
        }

        private BetDto ToDto(Bet bet) => bet.ToDto(bet.ApplicationUserId == CurrentUserId ? _bets.CanCancelUntil(bet) : null);
    }
}
