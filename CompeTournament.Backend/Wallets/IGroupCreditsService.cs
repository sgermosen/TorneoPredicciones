namespace CompeTournament.Backend.Wallets
{
    using CompeTournament.Backend.Data.Entities;
    using CompeTournament.Backend.Helpers;
    using CompeTournament.Shared.Wallets;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface IGroupCreditsService
    {
        Task<long> GetBalanceAsync(int groupId, string userId, WalletKind kind = WalletKind.Group);

        Task<Dictionary<string, long>> GetBalancesAsync(int groupId, WalletKind kind = WalletKind.Group);

        Task<ServiceResult<WalletEntry>> PostAsync(int groupId, string userId, WalletMovement movement, WalletKind kind = WalletKind.Group);

        Task GrantInitialAsync(int groupId, string userId);
    }
}
