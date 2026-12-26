namespace CompeTournament.Backend.Groups
{
    using CompeTournament.Backend.Data.Entities;
    using CompeTournament.Shared.Groups;
    using System.Security.Claims;
    using System.Threading.Tasks;

    public interface IGroupAccessService
    {
        Task<bool> CanViewAsync(int groupId, ClaimsPrincipal user);

        Task<bool> CanAsync(int groupId, ClaimsPrincipal user, GroupPermission permission);

        Task<bool> CanPlayAsync(int groupId, string userId);

        Task<GroupRole?> GetRoleAsync(int groupId, string userId);

        Task<GroupUser> GetActiveMemberAsync(int groupId, string userId);
    }
}
