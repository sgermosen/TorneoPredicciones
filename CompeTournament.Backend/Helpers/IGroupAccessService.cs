namespace CompeTournament.Backend.Helpers
{
    using CompeTournament.Backend.Data.Entities;
    using System.Security.Claims;
    using System.Threading.Tasks;

    public interface IGroupAccessService
    {
        Task<bool> CanViewAsync(int groupId, ClaimsPrincipal user);

        Task<GroupUser> GetActiveMemberAsync(int groupId, string userId);
    }
}
