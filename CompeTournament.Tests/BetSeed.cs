using System;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using CompeTournament.Backend.Data;
using CompeTournament.Backend.Data.Entities;
using CompeTournament.Shared.Bets;
using CompeTournament.Shared.Wallets;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CompeTournament.Tests
{
    public static class BetSeed
    {
        public static SlipRequest Slip(long stake, params Selection[] selections)
        {
            return new SlipRequest
            {
                RequestId = Guid.NewGuid().ToString("N"),
                Kind = selections.Length == 1 ? BetKind.Single : BetKind.Combo,
                Stake = stake,
                Legs = selections.Select(s => new SlipLegRequest { SelectionId = s.Id, Odds = s.Odds }).ToList()
            };
        }

        public static async Task<BetDto> PlaceAsync(this HttpClient client, SlipRequest slip)
        {
            var response = await client.PostAsJsonAsync("/api/bets", slip);
            Assert.True(response.IsSuccessStatusCode, await response.Content.ReadAsStringAsync());
            return (await response.Content.ReadFromJsonAsync<BetDto>())!;
        }

        public static async Task<string> RejectedAsync(this HttpClient client, SlipRequest slip)
        {
            var response = await client.PostAsJsonAsync("/api/bets", slip);
            Assert.False(response.IsSuccessStatusCode);
            return await response.Content.ReadAsStringAsync();
        }

        public static Task<BetDto> BetAsync(this HttpClient client, string code) => client.GetAsync<BetDto>($"/api/bets/{code}");

        public static async Task<long> BalanceAsync(this HttpClient client, WalletKind kind = WalletKind.Personal, int scopeId = 0) =>
            (await client.GetAsync<WalletDto[]>("/api/wallet")).Single(w => w.Kind == kind && w.ScopeId == scopeId).Balance;

        public static Task<bool> LedgerMatchesAsync(this WebApplicationFactory<Backend.Program> factory) =>
            factory.InScopeAsync(async services =>
            {
                var wallets = await services.GetRequiredService<ApplicationDbContext>().Wallets
                    .Select(w => new { w.Balance, Total = w.Entries.Sum(e => e.Amount) })
                    .ToListAsync();
                return wallets.All(w => w.Balance == w.Total && w.Balance >= 0);
            });
    }
}
