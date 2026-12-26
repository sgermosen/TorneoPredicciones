namespace CompeTournament.Backend.Betting.Catalog
{
    using CompeTournament.Backend.Data;
    using CompeTournament.Backend.Data.Entities;
    using Microsoft.EntityFrameworkCore;
    using System.Linq;
    using System.Threading.Tasks;

    public class EventAccessService : IEventAccessService
    {
        private readonly ApplicationDbContext _context;

        public EventAccessService(ApplicationDbContext context)
        {
            _context = context;
        }

        public IQueryable<SportEvent> VisibleTo(string userId)
        {
            return _context.SportEvents.Where(e => e.GroupId == null
                || e.Group.CreatedBy == userId
                || e.Group.GroupUsers.Any(gu => gu.ApplicationUserId == userId && gu.IsAccepted && !gu.IsBlocked));
        }

        public Task<bool> CanViewAsync(int eventId, string userId) => VisibleTo(userId).AnyAsync(e => e.Id == eventId);

        public Task<bool> CanManageAsync(int eventId, string userId, bool isAdmin)
        {
            return _context.SportEvents.AnyAsync(e => e.Id == eventId && (isAdmin || (e.GroupId != null && e.Group.CreatedBy == userId)));
        }
    }
}
