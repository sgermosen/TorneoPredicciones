namespace CompeTournament.Backend.Helpers
{
    using CompeTournament.Backend.Data;
    using CompeTournament.Backend.Data.Entities;
    using Microsoft.EntityFrameworkCore;
    using System.Linq;
    using System.Security.Claims;
    using System.Threading.Tasks;

    public class GroupAccessService : IGroupAccessService
    {
        private readonly ApplicationDbContext _context;

        public GroupAccessService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> CanViewAsync(int groupId, ClaimsPrincipal user)
        {
            if (user.IsInRole("Admin"))
            {
                return true;
            }

            var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
            var group = await _context.Groups
                .Where(g => g.Id == groupId)
                .Select(g => new
                {
                    g.IsPublic,
                    g.CreatedBy,
                    IsBlocked = g.GroupUsers.Any(gu => gu.ApplicationUserId == userId && gu.IsBlocked),
                    IsMember = g.GroupUsers.Any(gu => gu.ApplicationUserId == userId && gu.IsAccepted && !gu.IsBlocked)
                })
                .FirstOrDefaultAsync();

            if (group == null || group.IsBlocked)
            {
                return false;
            }

            return group.IsPublic || group.IsMember || group.CreatedBy == userId;
        }

        public Task<GroupUser> GetActiveMemberAsync(int groupId, string userId)
        {
            return _context.GroupUsers.FirstOrDefaultAsync(gu => gu.GroupId == groupId
                && gu.ApplicationUserId == userId
                && gu.IsAccepted
                && !gu.IsBlocked);
        }
    }
}
