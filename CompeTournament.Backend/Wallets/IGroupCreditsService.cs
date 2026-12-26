namespace CompeTournament.Backend.Wallets
{
    using CompeTournament.Backend.Data.Entities;
    using CompeTournament.Backend.Helpers;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface IGroupCreditsService
    {
        Task<long> GetBalanceAsync(int groupId, string userId);

        Task<Dictionary<string, long>> GetBalancesAsync(int groupId);

        Task<ServiceResult<WalletEntry>> PostAsync(int groupId, string userId, WalletMovement movement);

        Task GrantInitialAsync(int groupId, string userId);
    }
}
