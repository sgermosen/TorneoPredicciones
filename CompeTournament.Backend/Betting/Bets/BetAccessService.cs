namespace CompeTournament.Backend.Betting.Bets
{
    using CompeTournament.Backend.Data;
    using CompeTournament.Backend.Data.Entities;
    using CompeTournament.Shared.Sportsbook;
    using Microsoft.EntityFrameworkCore;
    using System.Linq;
    using System.Threading.Tasks;

    public class BetAccessService : IBetAccessService
    {
        private readonly ApplicationDbContext _context;

        public BetAccessService(ApplicationDbContext context)
        {
            _context = context;
        }

        public IQueryable<Bet> VisibleTo(string userId)
        {
            return _context.Bets.Where(b => b.ApplicationUserId == userId
                || (b.IsShared && b.GroupId == null && b.ContestEntryId == null)
                || (b.IsShared && b.GroupId != null
                    && b.Group.GroupUsers.Any(gu => gu.ApplicationUserId == userId && gu.IsAccepted && !gu.IsBlocked)
                    && (!_context.GroupBettingRules.Any(r => r.GroupId == b.GroupId && r.HideBetsUntilStart)
                        || b.Legs.All(l => l.SportEvent.Status != EventStatus.Scheduled))));
        }

        public Task<bool> CanViewAsync(int betId, string userId) => VisibleTo(userId).AnyAsync(b => b.Id == betId);
    }
}
