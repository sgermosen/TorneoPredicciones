namespace CompeTournament.Backend.Groups
{
    using CompeTournament.Backend.Data;
    using CompeTournament.Backend.Data.Entities;
    using CompeTournament.Shared.Groups;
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
                    IsBlocked = g.GroupUsers.Any(gu => gu.ApplicationUserId == userId && gu.IsBlocked),
                    IsMember = g.GroupUsers.Any(gu => gu.ApplicationUserId == userId && gu.IsAccepted && !gu.IsBlocked)
                })
                .FirstOrDefaultAsync();

            return group != null && !group.IsBlocked && (group.IsPublic || group.IsMember);
        }

        public async Task<bool> CanAsync(int groupId, ClaimsPrincipal user, GroupPermission permission)
        {
            if (permission != GroupPermission.Play && user.IsInRole("Admin"))
            {
                return true;
            }

            var role = await GetRoleAsync(groupId, user.FindFirstValue(ClaimTypes.NameIdentifier));
            return role != null && role.Value.Allows(permission);
        }

        public Task<bool> CanPlayAsync(int groupId, string userId)
        {
            return _context.GroupUsers.AnyAsync(gu => gu.GroupId == groupId
                && gu.ApplicationUserId == userId
                && gu.IsAccepted
                && !gu.IsBlocked
                && gu.Role != GroupRole.Spectator
                && gu.Group.ArchivedAt == null);
        }

        public Task<GroupRole?> GetRoleAsync(int groupId, string userId)
        {
            return _context.GroupUsers
                .Where(gu => gu.GroupId == groupId && gu.ApplicationUserId == userId && gu.IsAccepted && !gu.IsBlocked)
                .Select(gu => (GroupRole?)gu.Role)
                .FirstOrDefaultAsync();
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
