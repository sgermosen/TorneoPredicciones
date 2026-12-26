using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using CompeTournament.Backend.Data;
using CompeTournament.Backend.Data.Entities;
using CompeTournament.Backend.Plays;
using CompeTournament.Shared.Bets;
using CompeTournament.Shared.Plays;
using CompeTournament.Shared.Sportsbook;
using CompeTournament.Shared.Tournaments;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CompeTournament.Tests
{
    public class PlaysTests : IClassFixture<ApiFactory>
    {
        private readonly ApiFactory _factory;

        public PlaysTests(ApiFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Bet_is_recorded_when_placed_closed_and_corrected()
        {
            var client = await _factory.ClientForAsync(TestApi.Player1);
            var id = await _factory.MatchAsync();
            var home = (await _factory.EventAsync(id)).Selection(MarketType.Winner, SelectionCodes.Home);
            var bet = await client.PlaceAsync(BetSeed.Slip(100, home));

            var play = await PlayAsync($"bet:{bet.Code}");
            Assert.Equal(PlayOutcome.Open, play.Outcome);
            Assert.Equal(100, play.Staked);
            Assert.Equal(id, play.SportEventId);
            Assert.Equal(bet.Odds, play.Odds);

            await _factory.EventsAsync(e => e.FinishAsync(id, new EventResultRequest { HomeScore = 4, AwayScore = 3 }));
            play = await PlayAsync($"bet:{bet.Code}");
            Assert.Equal(PlayOutcome.Won, play.Outcome);
            Assert.Equal(bet.PotentialPayout, play.Returned);

            await _factory.EventsAsync(e => e.FinishAsync(id, new EventResultRequest { HomeScore = 3, AwayScore = 4 }));
            play = await PlayAsync($"bet:{bet.Code}");
            Assert.Equal(PlayOutcome.Lost, play.Outcome);
            Assert.Equal(0, play.Returned);
            Assert.Equal(2, play.Revision);
        }

        [Fact]
        public async Task Cancelled_bet_returns_its_stake_in_the_record()
        {
            var client = await _factory.ClientForAsync(TestApi.Player1);
            var home = (await _factory.EventAsync(await _factory.MatchAsync())).Selection(MarketType.Winner, SelectionCodes.Home);
            var bet = await client.PlaceAsync(BetSeed.Slip(80, home));
            Assert.Equal(HttpStatusCode.NoContent, (await client.DeleteAsync($"/api/bets/{bet.Code}")).StatusCode);

            var play = await PlayAsync($"bet:{bet.Code}");
            Assert.Equal(PlayOutcome.Cancelled, play.Outcome);
            Assert.Equal(80, play.Returned);
        }

        [Fact]
        public async Task Open_bets_are_refunded_when_a_player_leaves()
        {
            var client = await _factory.ClientForAsync(TestApi.Player2);
            var userId = await _factory.UserIdAsync(TestApi.Player2);
            var before = await client.BalanceAsync();
            var id = await _factory.MatchAsync();
            await _factory.InScopeAsync(services => services.GetRequiredService<ApplicationDbContext>().Competitions
                .Where(c => c.Events.Any(e => e.Id == id))
                .ExecuteUpdateAsync(c => c.SetProperty(x => x.IsVirtual, true)));
            var home = (await _factory.EventAsync(id)).Selection(MarketType.Winner, SelectionCodes.Home);
            var single = await client.PlaceAsync(BetSeed.Slip(200, home));
            var partial = await client.PlaceAsync(BetSeed.Slip(400, home));
            var value = await client.GetAsync<CashOutQuoteDto>($"/api/bets/{partial.Code}/cashout");
            await client.PostAsJsonAsync($"/api/bets/{partial.Code}/cashout", new CashOutRequest { Percent = 50, ExpectedValue = value.Value });
            var cashed = (await client.BetAsync(partial.Code)).CashedOut;

            await _factory.InScopeAsync(async services =>
            {
                foreach (var plays in services.GetServices<IOpenPlays>())
                {
                    await plays.CancelAsync(userId, "Cuenta en pausa");
                }

                return true;
            });

            Assert.Equal(BetStatus.Cancelled, (await client.BetAsync(single.Code)).Status);
            Assert.Equal(before - 200 + cashed, await client.BalanceAsync());
            Assert.True(await _factory.LedgerMatchesAsync());
            var play = await PlayAsync($"bet:{partial.Code}");
            Assert.True(play.IsVirtual);
            Assert.Equal(200 + cashed, play.Returned);
        }

        [Fact]
        public async Task Prediction_is_recorded_until_the_match_closes()
        {
            var client = await _factory.ClientForAsync(TestApi.Player1);
            var (group, matchId) = await MatchAsync(client);
            var prediction = new PredictionRequest { MatchId = matchId, LocalPoints = 2, VisitorPoints = 0 };
            Assert.True((await client.PostAsJsonAsync("/api/predictions", prediction)).IsSuccessStatusCode);
            Assert.True((await client.PostAsJsonAsync("/api/predictions", prediction)).IsSuccessStatusCode);

            var play = await PlayAsync($"prediction:{matchId}");
            Assert.Equal(4, play.Staked);
            Assert.Equal(group, play.GroupId);

            await client.PostAsJsonAsync($"/api/matches/{matchId}/close", new CloseMatchRequest { LocalPoints = 2, VisitorPoints = 0 });
            play = await PlayAsync($"prediction:{matchId}");
            Assert.Equal(PlayOutcome.Won, play.Outcome);
            Assert.Equal(3, play.Returned);
        }

        [Fact]
        public async Task Guard_stops_every_product_with_its_reason()
        {
            using var factory = _factory.WithWebHostBuilder(builder =>
                builder.ConfigureTestServices(services => services.AddScoped<IPlayGuard, PausedGuard>()));
            var client = await factory.ClientForAsync(TestApi.Player1);
            var home = (await factory.EventAsync(await factory.MatchAsync())).Selection(MarketType.Winner, SelectionCodes.Home);
            var before = await client.BalanceAsync();

            Assert.Contains(PausedGuard.Reason, await client.RejectedAsync(BetSeed.Slip(50, home)));
            Assert.Equal(before, await client.BalanceAsync());

            var (_, matchId) = await MatchAsync(client);
            var response = await client.PostAsJsonAsync("/api/predictions", new PredictionRequest { MatchId = matchId, LocalPoints = 1, VisitorPoints = 0 });
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            Assert.Contains(PausedGuard.Reason, await response.Content.ReadAsStringAsync());
        }

        private Task<Play> PlayAsync(string reference) =>
            _factory.InScopeAsync(services =>
                services.GetRequiredService<ApplicationDbContext>().Plays.AsNoTracking().SingleAsync(p => p.Reference == reference));

        private static async Task<(int GroupId, int MatchId)> MatchAsync(HttpClient owner)
        {
            var created = await owner.PostAsJsonAsync("/api/groups", new CreateGroupRequest
            {
                Name = $"Registro {Guid.NewGuid():N}",
                TournamentTypeId = 1,
                CreditsEnabled = true,
                InitialCredits = 50,
                PredictionCost = 4
            });
            var group = (await created.Content.ReadFromJsonAsync<GroupDto>())!.Id;
            var league = (await (await owner.PostAsJsonAsync($"/api/groups/{group}/leagues", new CreateLeagueRequest { Name = "Liga" })).Content.ReadFromJsonAsync<LeagueDto>())!.Id;
            var teams = new int[2];
            for (var i = 0; i < teams.Length; i++)
            {
                var team = await owner.PostAsJsonAsync($"/api/groups/{group}/teams", new CreateTeamRequest { LeagueId = league, Name = $"Equipo {i}" });
                teams[i] = (await team.Content.ReadFromJsonAsync<StandingDto>())!.TeamId;
            }

            var match = await owner.PostAsJsonAsync($"/api/groups/{group}/matches", new CreateMatchRequest
            {
                LocalId = teams[0],
                VisitorId = teams[1],
                DateTime = DateTime.UtcNow.AddDays(1)
            });
            return (group, (await match.Content.ReadFromJsonAsync<MatchDto>())!.Id);
        }

        private sealed class PausedGuard : IPlayGuard
        {
            public const string Reason = "Tienes una pausa activa";

            public Task<string> CheckAsync(PlayRequest request) => Task.FromResult(Reason);
        }
    }
}
