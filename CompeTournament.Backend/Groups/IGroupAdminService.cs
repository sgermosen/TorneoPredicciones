namespace CompeTournament.Backend.Groups
{
    using CompeTournament.Backend.Helpers;
    using CompeTournament.Shared.Groups;
    using System.Threading.Tasks;

    public interface IGroupAdminService
    {
        Task<ServiceResult> UpdateAsync(int groupId, GroupSettingsRequest request);

        Task<ServiceResult> SetRoleAsync(int groupId, string userId, GroupRole role);

        Task<ServiceResult> TransferAsync(int groupId, string userId);

        Task<ServiceResult> UnblockAsync(int groupId, string userId);

        Task<ServiceResult> LeaveAsync(int groupId, string userId);

        Task<ServiceResult> ArchiveAsync(int groupId);

        Task<ServiceResult<string>> RenewInviteAsync(int groupId);

        Task<BettingRulesDto> GetBettingRulesAsync(int groupId);

        Task<ServiceResult> SaveBettingRulesAsync(int groupId, BettingRulesDto rules);
    }
}
