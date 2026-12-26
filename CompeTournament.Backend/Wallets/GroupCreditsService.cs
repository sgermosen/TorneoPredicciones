namespace CompeTournament.Backend.Wallets
{
    using CompeTournament.Backend.Data;
    using CompeTournament.Backend.Data.Entities;
    using CompeTournament.Backend.Helpers;
    using CompeTournament.Shared.Wallets;
    using Microsoft.EntityFrameworkCore;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    public class GroupCreditsService : IGroupCreditsService
    {
        private readonly ApplicationDbContext _context;
        private readonly IWalletService _wallets;
        private readonly ITransactionRunner _transactions;

        public GroupCreditsService(ApplicationDbContext context, IWalletService wallets, ITransactionRunner transactions)
        {
            _context = context;
            _wallets = wallets;
            _transactions = transactions;
        }

        public Task<long> GetBalanceAsync(int groupId, string userId, WalletKind kind = WalletKind.Group)
        {
            return _context.Wallets
                .Where(w => w.Kind == kind && w.ScopeId == groupId && w.ApplicationUserId == userId)
                .Select(w => w.Balance)
                .FirstOrDefaultAsync();
        }

        public Task<Dictionary<string, long>> GetBalancesAsync(int groupId, WalletKind kind = WalletKind.Group)
        {
            return _context.Wallets
                .Where(w => w.Kind == kind && w.ScopeId == groupId)
                .ToDictionaryAsync(w => w.ApplicationUserId, w => w.Balance);
        }

        public Task<ServiceResult<WalletEntry>> PostAsync(int groupId, string userId, WalletMovement movement, WalletKind kind = WalletKind.Group)
        {
            return _transactions.RunAsync(async () =>
            {
                var wallet = await _wallets.GetAsync(userId, kind, groupId);
                return await _wallets.PostAsync(wallet, movement);
            });
        }

        public async Task GrantInitialAsync(int groupId, string userId)
        {
            var group = await _context.Groups.AsNoTracking().FirstOrDefaultAsync(g => g.Id == groupId);
            if (group == null || !group.CreditsEnabled || group.InitialCredits <= 0)
            {
                return;
            }

            var isActive = await _context.GroupUsers
                .AnyAsync(gu => gu.GroupId == groupId && gu.ApplicationUserId == userId && gu.IsAccepted && !gu.IsBlocked);
            if (!isActive || await HasInitialGrantAsync(groupId, userId))
            {
                return;
            }

            await PostAsync(groupId, userId, new WalletMovement
            {
                Amount = group.InitialCredits,
                Reason = WalletReasons.InitialGrant,
                Reference = $"group:{groupId}",
                Key = $"group:{groupId}:initial:{userId}"
            });
        }

        private Task<bool> HasInitialGrantAsync(int groupId, string userId)
        {
            return _context.WalletEntries.AnyAsync(e => e.Reason == WalletReasons.InitialGrant
                && e.Wallet.Kind == WalletKind.Group
                && e.Wallet.ScopeId == groupId
                && e.Wallet.ApplicationUserId == userId);
        }
    }
}
