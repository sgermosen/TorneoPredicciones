using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CompeTournament.Backend.Data;
using CompeTournament.Backend.Helpers;
using CompeTournament.Backend.Wallets;
using CompeTournament.Shared;
using CompeTournament.Shared.Wallets;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CompeTournament.Tests
{
    public class WalletTests : IClassFixture<ApiFactory>
    {
        private readonly ApiFactory _factory;

        public WalletTests(ApiFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Personal_wallet_starts_with_a_single_welcome_grant()
        {
            var client = await _factory.ClientForAsync(TestApi.Admin);

            await client.GetAsync<List<WalletDto>>("/api/wallet");
            var wallets = await client.GetAsync<List<WalletDto>>("/api/wallet");
            var entries = await client.GetAsync<PagedResult<WalletEntryDto>>("/api/wallet/entries");

            Assert.Equal(WalletKind.Personal, wallets[0].Kind);
            Assert.Equal(10000, wallets[0].Balance);
            Assert.Contains(wallets, w => w.Kind == WalletKind.Group && w.Balance == 100);
            Assert.Equal("Welcome", Assert.Single(entries.Items).Reason);
        }

        [Fact]
        public async Task Same_key_is_only_posted_once()
        {
            var userId = await _factory.UserIdAsync(TestApi.Player1);

            await PostAsync(userId, 901, 500, "repetido");
            var second = await PostAsync(userId, 901, 500, "repetido");

            Assert.True(second.Succeeded);
            Assert.Equal(500, await BalanceAsync(userId, 901));
        }

        [Fact]
        public async Task Balance_never_goes_below_zero()
        {
            var userId = await _factory.UserIdAsync(TestApi.Player1);
            await PostAsync(userId, 902, 100);

            var result = await PostAsync(userId, 902, -101);

            Assert.Equal(ServiceError.Invalid, result.Error);
            Assert.Equal(100, await BalanceAsync(userId, 902));
        }

        [Fact]
        public async Task Parallel_movements_keep_the_ledger_balanced()
        {
            var userId = await _factory.UserIdAsync(TestApi.Player2);
            await PostAsync(userId, 903, 100);

            var results = await Task.WhenAll(Enumerable.Range(0, 20).Select(_ => PostAsync(userId, 903, -10)));

            Assert.Equal(10, results.Count(r => r.Succeeded));
            Assert.Equal(0, await BalanceAsync(userId, 903));
            var sum = await _factory.InScopeAsync(services => services.GetRequiredService<ApplicationDbContext>()
                .WalletEntries.Where(e => e.Wallet.ScopeId == 903).SumAsync(e => e.Amount));
            Assert.Equal(0, sum);
        }

        private Task<ServiceResult<long>> PostAsync(string userId, int scopeId, long amount, string? key = null)
        {
            return _factory.InScopeAsync(services =>
            {
                var wallets = services.GetRequiredService<IWalletService>();
                return services.GetRequiredService<ITransactionRunner>().RunAsync(async () =>
                {
                    var wallet = await wallets.GetAsync(userId, WalletKind.Contest, scopeId);
                    var result = await wallets.PostAsync(wallet, new WalletMovement { Amount = amount, Reason = "Test", Key = key });
                    return result.Succeeded ? ServiceResult<long>.Ok(result.Value.BalanceAfter) : ServiceResult<long>.From(result);
                });
            });
        }

        private Task<long> BalanceAsync(string userId, int scopeId)
        {
            return _factory.InScopeAsync(services =>
                services.GetRequiredService<IWalletService>().GetBalanceAsync(userId, WalletKind.Contest, scopeId));
        }
    }
}
