namespace CompeTournament.Backend.Betting.Bets
{
    using CompeTournament.Backend.Betting.Events;
    using CompeTournament.Backend.Data;
    using CompeTournament.Shared.Bets;
    using Microsoft.EntityFrameworkCore;
    using System.Linq;
    using System.Threading.Tasks;

    public class BetSettlementHandler : IEventSettlementHandler
    {
        private readonly ApplicationDbContext _context;
        private readonly IBetService _bets;

        public BetSettlementHandler(ApplicationDbContext context, IBetService bets)
        {
            _context = context;
            _bets = bets;
        }

        public int Order => 10;

        public async Task SettleAsync(int eventId)
        {
            var ids = await _context.BetLegs
                .Where(l => l.SportEventId == eventId && l.Bet.Status != BetStatus.Cancelled && l.Bet.Status != BetStatus.CashedOut)
                .Select(l => l.BetId)
                .Distinct()
                .ToListAsync();

            foreach (var id in ids)
            {
                _context.ChangeTracker.Clear();
                await _bets.SettleAsync(id);
            }
        }
    }
}
