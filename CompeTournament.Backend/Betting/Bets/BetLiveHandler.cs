namespace CompeTournament.Backend.Betting.Bets
{
    using CompeTournament.Backend.Betting.Catalog;
    using CompeTournament.Backend.Betting.Events;
    using CompeTournament.Backend.Data;
    using CompeTournament.Backend.Data.Entities;
    using CompeTournament.Shared.Betting;
    using CompeTournament.Shared.Bets;
    using CompeTournament.Shared.Sportsbook;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    public class BetLiveHandler : IEventLiveHandler
    {
        private readonly ApplicationDbContext _context;
        private readonly IBetService _bets;

        public BetLiveHandler(ApplicationDbContext context, IBetService bets)
        {
            _context = context;
            _bets = bets;
        }

        public async Task LiveAsync(int eventId)
        {
            var sportEvent = await _context.SportEvents.AsNoTracking()
                .Include(e => e.Competition).ThenInclude(c => c.Sport)
                .FirstOrDefaultAsync(e => e.Id == eventId);
            if (sportEvent.Format == EventFormat.HeadToHead)
            {
                await PayEarlyAsync(sportEvent);
            }

            await _bets.RunAutoCashOutAsync(eventId);
        }

        private async Task PayEarlyAsync(SportEvent sportEvent)
        {
            var needed = SportProfiles.Get(sportEvent.Competition.Sport.Code).EarlyPayoutLead;
            var lead = (sportEvent.HomeScore ?? 0) - (sportEvent.AwayScore ?? 0);
            if (needed == 0 || Math.Abs(lead) < needed)
            {
                return;
            }

            var code = lead > 0 ? SelectionCodes.Home : SelectionCodes.Away;
            var legs = await _context.BetLegs
                .Where(l => l.SportEventId == sportEvent.Id && l.Status == LegStatus.Open && !l.IsLive && l.Bet.Status == BetStatus.Open)
                .Where(l => l.Bet.Kind == BetKind.Single || l.Bet.Kind == BetKind.Combo || l.Bet.Kind == BetKind.System)
                .Where(l => l.Selection.Code == code && l.Selection.Market.Period == MarketPeriod.FullTime)
                .Where(l => l.Selection.Market.Type == MarketType.Winner || l.Selection.Market.Type == MarketType.MatchResult)
                .Where(l => l.Bet.GroupId == null || _context.GroupBettingRules.Any(r => r.GroupId == l.Bet.GroupId && r.EarlyPayoutEnabled))
                .Where(l => l.Bet.PlacedAt <= sportEvent.StartedAt)
                .ToListAsync();

            foreach (var leg in legs)
            {
                leg.EarlyPaid = true;
                leg.Status = LegStatus.Won;
                leg.Share = 1m;
            }

            await _context.SaveChangesAsync();
            foreach (var id in legs.Select(l => l.BetId).Distinct())
            {
                _context.ChangeTracker.Clear();
                await _bets.SettleAsync(id);
            }
        }
    }
}
