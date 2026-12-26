namespace CompeTournament.Backend.Wallets
{
    using CompeTournament.Backend.Data;
    using CompeTournament.Backend.Data.Entities;
    using CompeTournament.Backend.Extensions;
    using CompeTournament.Backend.Helpers;
    using CompeTournament.Shared.Wallets;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Configuration;
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    public class WalletService : IWalletService
    {
        private readonly ApplicationDbContext _context;
        private readonly ICurrentUserFactory _currentUser;
        private readonly TimeProvider _clock;
        private readonly long _welcomeGrant;

        public WalletService(ApplicationDbContext context, ICurrentUserFactory currentUser, TimeProvider clock, IConfiguration configuration)
        {
            _context = context;
            _currentUser = currentUser;
            _clock = clock;
            _welcomeGrant = configuration.GetValue<long?>("Wallet:WelcomeGrant") ?? 10000;
        }

        public async Task<Wallet> GetAsync(string userId, WalletKind kind, int scopeId = 0)
        {
            var wallet = _context.Wallets.Local.FirstOrDefault(w => w.ApplicationUserId == userId && w.Kind == kind && w.ScopeId == scopeId)
                ?? await _context.Wallets.FirstOrDefaultAsync(w => w.ApplicationUserId == userId && w.Kind == kind && w.ScopeId == scopeId);
            if (wallet != null)
            {
                return wallet;
            }

            wallet = new Wallet
            {
                ApplicationUserId = userId,
                Kind = kind,
                ScopeId = scopeId,
                CreatedAt = _clock.GetUtcNow().UtcDateTime
            };
            _context.Wallets.Add(wallet);

            if (kind == WalletKind.Personal && _welcomeGrant > 0)
            {
                await PostAsync(wallet, new WalletMovement
                {
                    Amount = _welcomeGrant,
                    Reason = WalletReasons.Welcome,
                    Description = "Fichas de bienvenida",
                    Key = $"welcome:{userId}"
                });
            }

            await _context.SaveChangesAsync();
            return wallet;
        }

        public async Task<long> GetBalanceAsync(string userId, WalletKind kind, int scopeId = 0)
        {
            return (await GetAsync(userId, kind, scopeId)).Balance;
        }

        public async Task<ServiceResult<WalletEntry>> PostAsync(Wallet wallet, WalletMovement movement)
        {
            if (movement.Key != null)
            {
                var previous = _context.WalletEntries.Local.FirstOrDefault(e => e.IdempotencyKey == movement.Key)
                    ?? await _context.WalletEntries.FirstOrDefaultAsync(e => e.IdempotencyKey == movement.Key);
                if (previous != null)
                {
                    return ServiceResult<WalletEntry>.Ok(previous);
                }
            }

            if (wallet.Balance + movement.Amount < 0)
            {
                var unit = wallet.Kind == WalletKind.Points || wallet.Kind == WalletKind.GroupPoints ? "suficientes puntos" : "suficientes fichas";
                return ServiceResult<WalletEntry>.Fail(ServiceError.Invalid, $"No tienes {unit}.");
            }

            wallet.Balance += movement.Amount;
            wallet.Version++;

            var entry = new WalletEntry
            {
                Wallet = wallet,
                Amount = movement.Amount,
                BalanceAfter = wallet.Balance,
                Reason = movement.Reason,
                Description = movement.Description,
                Reference = movement.Reference,
                IdempotencyKey = movement.Key,
                CreatedAt = _clock.GetUtcNow().UtcDateTime,
                CreatedBy = _currentUser.Get.UserId
            };
            _context.WalletEntries.Add(entry);

            return ServiceResult<WalletEntry>.Ok(entry);
        }

        public async Task SettleAsync(Wallet wallet, WalletMovement movement)
        {
            var missing = -(wallet.Balance + movement.Amount);
            if (missing > 0)
            {
                await PostAsync(wallet, new WalletMovement
                {
                    Amount = missing,
                    Reason = WalletReasons.BetCorrection,
                    Description = "La casa cubre la diferencia de una corrección",
                    Reference = movement.Reference,
                    Key = $"{movement.Key}:cover"
                });
            }

            await PostAsync(wallet, movement);
        }
    }
}
