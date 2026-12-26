namespace CompeTournament.Backend.Wallets
{
    using CompeTournament.Backend.Data.Entities;
    using CompeTournament.Backend.Helpers;
    using CompeTournament.Shared.Wallets;
    using System.Threading.Tasks;

    public interface IWalletService
    {
        Task<Wallet> GetAsync(string userId, WalletKind kind, int scopeId = 0);

        Task<long> GetBalanceAsync(string userId, WalletKind kind, int scopeId = 0);

        Task<ServiceResult<WalletEntry>> PostAsync(Wallet wallet, WalletMovement movement);

        Task SettleAsync(Wallet wallet, WalletMovement movement);
    }
}
