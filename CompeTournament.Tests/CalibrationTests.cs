using System;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using CompeTournament.Backend.Betting.Catalog;
using CompeTournament.Backend.Betting.Pricing;
using CompeTournament.Backend.Data;
using CompeTournament.Shared.Sportsbook;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CompeTournament.Tests
{
    public class CalibrationTests : IClassFixture<ApiFactory>
    {
        private readonly ApiFactory _factory;

        public CalibrationTests(ApiFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Uses_the_odds_of_the_start_and_not_the_live_ones()
        {
            var id = await _factory.MatchAsync("hockey", homeRating: 1650, awayRating: 1500);
            var before = await _factory.EventAsync(id);
            var closing = before.Markets
                .Where(m => m.IsMain && m.Period == MarketPeriod.FullTime)
                .SelectMany(m => MarketMargin.Remove(m.Selections.OrderBy(s => s.Order).Select(s => s.Odds).ToList()))
                .Select(p => (double)p)
                .ToList();
            await _factory.EventsAsync(e => e.UpdateLiveAsync(id, new LiveScoreRequest { HomeScore = 0, AwayScore = 7, Progress = 0.95, Clock = "3er período" }));
            await _factory.EventsAsync(e => e.FinishAsync(id, new EventResultRequest { HomeScore = 0, AwayScore = 7 }));

            var calibration = await GetAsync("sport=hockey");

            Assert.Equal(closing.Count, calibration.Selections);
            Assert.Equal(closing.Sum(), calibration.Buckets.Sum(b => b.Expected * b.Selections), 6);
            Assert.Equal(calibration.Markets, calibration.Buckets.Sum(b => b.Observed * b.Selections), 6);
            Assert.Contains("hockey", calibration.Sports);
        }

        [Fact]
        public async Task Leaves_out_group_events_pushes_and_scratched_runners()
        {
            var groupId = await _factory.InScopeAsync(services => services.GetRequiredService<ApplicationDbContext>().Groups.Select(g => g.Id).FirstAsync());
            var groupEvent = await _factory.MatchAsync("softball", groupId);
            await _factory.EventsAsync(e => e.FinishAsync(groupEvent, new EventResultRequest { HomeScore = 4, AwayScore = 1 }));
            Assert.Equal(0, (await GetAsync("sport=softball")).Markets);

            var raceId = await _factory.RaceAsync(6, "cycling");
            var race = await _factory.EventAsync(raceId);
            await _factory.EventsAsync(e => e.ScratchAsync(raceId, race.Entrants.Single(r => r.Number == 1).Id));
            race = await _factory.EventAsync(raceId);
            await _factory.EventsAsync(e => e.FinishAsync(raceId, race.Order(2, 3, 4)));

            var calibration = await GetAsync("sport=cycling");
            Assert.Equal((1, 1, 5), (calibration.Events, calibration.Markets, calibration.Selections));
        }

        [Fact]
        public async Task Keeps_simulated_events_apart()
        {
            var id = await _factory.MatchAsync("volleyball");
            await _factory.InScopeAsync(services => services.GetRequiredService<ApplicationDbContext>().Competitions
                .Where(c => c.Sport.Code == "volleyball")
                .ExecuteUpdateAsync(c => c.SetProperty(x => x.IsVirtual, true)));
            await _factory.EventsAsync(e => e.FinishAsync(id, new EventResultRequest { HomeScore = 3, AwayScore = 1 }));

            Assert.Equal(0, (await GetAsync("sport=volleyball")).Markets);
            Assert.True((await GetAsync("sport=volleyball&simulated=true")).Markets > 0);
        }

        [Fact]
        public async Task Needs_a_session_and_a_valid_period()
        {
            Assert.Equal(HttpStatusCode.Unauthorized, (await _factory.CreateClient().GetAsync("api/calibration")).StatusCode);

            var client = await _factory.ClientForAsync(TestApi.Player1);
            Assert.Equal(HttpStatusCode.BadRequest, (await client.GetAsync("api/calibration?days=0")).StatusCode);
        }

        private async Task<CalibrationDto> GetAsync(string query)
        {
            var client = await _factory.ClientForAsync(TestApi.Player1);
            return await client.GetAsync<CalibrationDto>($"api/calibration?{query}");
        }
    }
}
