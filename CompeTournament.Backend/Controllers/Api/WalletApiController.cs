namespace CompeTournament.Backend.Controllers.Api
{
    using CompeTournament.Backend.Data;
    using CompeTournament.Backend.Helpers;
    using CompeTournament.Backend.Wallets;
    using CompeTournament.Shared;
    using CompeTournament.Shared.Wallets;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    [Route("api/wallet")]
    public class WalletApiController : ApiControllerBase
    {
        private const int MaxPageSize = 100;

        private readonly ApplicationDbContext _context;
        private readonly IWalletService _wallets;
        private readonly ITransactionRunner _transactions;

        public WalletApiController(ApplicationDbContext context, IWalletService wallets, ITransactionRunner transactions)
        {
            _context = context;
            _wallets = wallets;
            _transactions = transactions;
        }

        [HttpGet]
        public async Task<ActionResult<List<WalletDto>>> GetAll()
        {
            var userId = CurrentUserId;
            var personal = await _transactions.RunAsync(async () =>
                ServiceResult<long>.Ok(await _wallets.GetBalanceAsync(userId, WalletKind.Personal)));

            var groups = await _context.GroupUsers
                .Where(gu => gu.ApplicationUserId == userId && gu.IsAccepted && !gu.IsBlocked && gu.Group.CreditsEnabled)
                .OrderBy(gu => gu.Group.Name)
                .Select(gu => new WalletDto
                {
                    Kind = WalletKind.Group,
                    ScopeId = gu.GroupId,
                    Name = gu.Group.Name,
                    Balance = _context.Wallets
                        .Where(w => w.Kind == WalletKind.Group && w.ScopeId == gu.GroupId && w.ApplicationUserId == userId)
                        .Select(w => w.Balance)
                        .FirstOrDefault()
                })
                .ToListAsync();

            groups.Insert(0, new WalletDto { Kind = WalletKind.Personal, Name = "Mis fichas", Balance = personal.Value });
            return Ok(groups);
        }

        [HttpGet("points")]
        public async Task<ActionResult<List<WalletDto>>> Points()
        {
            var userId = CurrentUserId;
            var wallets = await _context.GroupUsers
                .Where(gu => gu.ApplicationUserId == userId && gu.IsAccepted && !gu.IsBlocked && gu.Group.ArchivedAt == null)
                .OrderBy(gu => gu.Group.Name)
                .Select(gu => new WalletDto
                {
                    Kind = WalletKind.GroupPoints,
                    ScopeId = gu.GroupId,
                    Name = gu.Group.Name,
                    Balance = _context.Wallets
                        .Where(w => w.Kind == WalletKind.GroupPoints && w.ScopeId == gu.GroupId && w.ApplicationUserId == userId)
                        .Select(w => w.Balance)
                        .FirstOrDefault()
                })
                .ToListAsync();

            wallets.Insert(0, new WalletDto
            {
                Kind = WalletKind.Points,
                Name = "Mis puntos",
                Balance = await _context.Wallets
                    .Where(w => w.Kind == WalletKind.Points && w.ApplicationUserId == userId)
                    .Select(w => w.Balance)
                    .FirstOrDefaultAsync()
            });
            return Ok(wallets);
        }

        [HttpGet("entries")]
        public async Task<ActionResult<PagedResult<WalletEntryDto>>> Entries(WalletKind kind = WalletKind.Personal, int scopeId = 0, int page = 1, int pageSize = 30)
        {
            var userId = CurrentUserId;
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 1, MaxPageSize);

            var query = _context.WalletEntries.AsNoTracking()
                .Where(e => e.Wallet.ApplicationUserId == userId && e.Wallet.Kind == kind && e.Wallet.ScopeId == scopeId);

            return Ok(new PagedResult<WalletEntryDto>
            {
                Page = page,
                PageSize = pageSize,
                Total = await query.CountAsync(),
                Items = await query
                    .OrderByDescending(e => e.Id)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(e => new WalletEntryDto
                    {
                        Id = e.Id,
                        Amount = e.Amount,
                        BalanceAfter = e.BalanceAfter,
                        Reason = e.Reason,
                        Description = e.Description,
                        Reference = e.Reference,
                        CreatedAt = e.CreatedAt
                    })
                    .ToListAsync()
            });
        }
    }
}
