using System;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using CompeTournament.Backend.Betting.Catalog;
using CompeTournament.Backend.Betting.Settlement;
using CompeTournament.Backend.Data;
using CompeTournament.Shared;
using CompeTournament.Shared.Betting;
using CompeTournament.Shared.Sportsbook;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CompeTournament.Tests
{
    public class SportsbookTests : IClassFixture<ApiFactory>
    {
        private readonly ApiFactory _factory;

        public SportsbookTests(ApiFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Catalogue_lists_sports_and_events()
        {
            var id = await _factory.MatchAsync();
            var client = await _factory.ClientForAsync(TestApi.Player1);

            var sports = await client.GetAsync<SportDto[]>("/api/sportsbook/sports");
            Assert.Contains(sports, s => s.Code == SportProfiles.FormulaOne && s.Format == EventFormat.Field);
            Assert.True(sports.Single(s => s.Code == SportProfiles.Baseball).Upcoming > 0);

            var page = await client.GetAsync<PagedResult<EventSummaryDto>>("/api/sportsbook/events?sport=baseball&pageSize=50");
            var summary = page.Items.Single(e => e.Id == id);
            Assert.Equal(3, summary.MainMarkets.Count);
            Assert.True(summary.MarketsCount > summary.MainMarkets.Count);

            var detail = await client.GetAsync<EventDetailDto>($"/api/sportsbook/events/{id}");
            Assert.Contains(detail.Markets, m => m.Name == "¿Anotan en la primera entrada?" && m.Selections.Any(s => s.Name == "Sí"));
            Assert.All(detail.Markets, m => Assert.InRange(m.Overround, 1.0m, 1.3m));

            var selection = detail.Markets[0].Selections[0];
            var history = await client.GetAsync<OddsPointDto[]>($"/api/sportsbook/selections/{selection.Id}/history");
            Assert.Equal(selection.Odds, Assert.Single(history).Odds);
        }

        [Fact]
        public async Task Group_events_stay_inside_the_group()
        {
            var groupId = await _factory.InScopeAsync(services => services.GetRequiredService<ApplicationDbContext>().Groups
                .Where(g => !g.GroupUsers.Any(gu => gu.ApplicationUser.Email == TestApi.Player2))
                .Select(g => (int?)g.Id)
                .FirstOrDefaultAsync());
            if (groupId == null)
            {
                groupId = await _factory.InScopeAsync(async services =>
                {
                    var context = services.GetRequiredService<ApplicationDbContext>();
                    var template = await context.Groups.AsNoTracking().FirstAsync();
                    template.Id = 0;
                    template.Name = "Grupo cerrado";
                    context.Groups.Add(template);
                    await context.SaveChangesAsync();
                    return (int?)template.Id;
                });
            }

            var id = await _factory.MatchAsync(groupId: groupId);
            var outsider = await _factory.ClientForAsync(TestApi.Player2);

            Assert.Equal(HttpStatusCode.NotFound, (await outsider.GetAsync($"/api/sportsbook/events/{id}")).StatusCode);
            var page = await outsider.GetAsync<PagedResult<EventSummaryDto>>("/api/sportsbook/events?pageSize=50");
            Assert.DoesNotContain(page.Items, e => e.Id == id);
        }

        [Fact]
        public async Task Match_goes_live_and_is_graded()
        {
            var id = await _factory.MatchAsync(SportProfiles.Basketball);
            var before = await _factory.EventAsync(id);

            var live = await _factory.EventsAsync(e => e.UpdateLiveAsync(id, new LiveScoreRequest { HomeScore = 70, AwayScore = 48, Progress = 0.55, Clock = "3er cuarto", HalfHomeScore = 60, HalfAwayScore = 45, FirstHomeScore = 30, FirstAwayScore = 20 }));
            Assert.True(live.Succeeded);
            var playing = await _factory.EventAsync(id);
            Assert.Equal(EventStatus.Live, playing.Status);
            Assert.NotNull(playing.StartedAt);
            Assert.All(playing.Markets.Where(m => m.Period != MarketPeriod.FullTime), m => Assert.Equal(MarketStatus.Settled, m.Status));
            Assert.Equal(LegStatus.Won, playing.Selection(MarketType.Winner, SelectionCodes.Home, MarketPeriod.FirstHalf).Result);
            Assert.True(playing.Selection(MarketType.Winner, SelectionCodes.Home).Odds < before.Selection(MarketType.Winner, SelectionCodes.Home).Odds);
            var line = playing.Markets.Single(m => m.Type == MarketType.Handicap && m.IsMain).Line;
            Assert.True(line < -10, $"línea {line}");

            Assert.True((await _factory.EventsAsync(e => e.FinishAsync(id, new EventResultRequest { HomeScore = 110, AwayScore = 101 }))).Succeeded);
            var final = await _factory.EventAsync(id);
            Assert.Equal(EventStatus.Finished, final.Status);
            Assert.NotNull(final.SettledAt);
            Assert.All(final.Markets, m => Assert.Equal(MarketStatus.Settled, m.Status));
            Assert.Equal(LegStatus.Won, final.Selection(MarketType.Winner, SelectionCodes.Home).Result);
            Assert.Equal(LegStatus.Lost, final.Selection(MarketType.Handicap, SelectionCodes.Home, line: line).Result);
            Assert.True(final.Home.Rating > before.Home.Rating);
        }

        [Fact]
        public async Task Shortened_baseball_game_only_keeps_the_winner()
        {
            var id = await _factory.MatchAsync();
            var result = new EventResultRequest { HomeScore = 3, AwayScore = 1, HalfHomeScore = 2, HalfAwayScore = 1, FirstHomeScore = 0, FirstAwayScore = 0, PeriodsPlayed = 6 };
            await _factory.EventsAsync(e => e.FinishAsync(id, result));

            var sportEvent = await _factory.EventAsync(id);
            Assert.Equal(LegStatus.Won, sportEvent.Selection(MarketType.Winner, SelectionCodes.Home).Result);
            Assert.Equal(LegStatus.Void, sportEvent.Selection(MarketType.Handicap, SelectionCodes.Home).Result);
            Assert.Equal(LegStatus.Void, sportEvent.Selection(MarketType.Total, SelectionCodes.Under).Result);
            Assert.Equal(LegStatus.Won, sportEvent.Selection(MarketType.Winner, SelectionCodes.Home, MarketPeriod.FirstHalf).Result);
            Assert.Equal(LegStatus.Won, sportEvent.Selection(MarketType.Total, SelectionCodes.Under, MarketPeriod.FirstPeriod).Result);

            result.PeriodsPlayed = 4;
            await _factory.EventsAsync(e => e.FinishAsync(id, result));
            sportEvent = await _factory.EventAsync(id);
            Assert.Equal(LegStatus.Void, sportEvent.Selection(MarketType.Winner, SelectionCodes.Home).Result);
        }

        [Theory]
        [InlineData(SportProfiles.Basketball, 80, 60, 3, LegStatus.Void)]
        [InlineData(SportProfiles.Basketball, 80, 60, 4, LegStatus.Won)]
        [InlineData("hockey", 4, 1, 2, LegStatus.Void)]
        [InlineData("tennis", 1, 0, 1, LegStatus.Void)]
        [InlineData("tennis", 2, 0, 2, LegStatus.Won)]
        public async Task Winner_needs_the_minimum_of_each_sport(string sport, int home, int away, int periods, LegStatus expected)
        {
            var id = await _factory.MatchAsync(sport);
            await _factory.EventsAsync(e => e.FinishAsync(id, new EventResultRequest { HomeScore = home, AwayScore = away, PeriodsPlayed = periods }));

            var sportEvent = await _factory.EventAsync(id);
            Assert.Equal(expected, sportEvent.Selection(MarketType.Winner, SelectionCodes.Home).Result);
        }

        [Fact]
        public async Task Excluded_runner_can_win_but_does_not_count_for_bets()
        {
            var id = await _factory.RaceAsync(8);
            var race = await _factory.EventAsync(id);
            var excluded = race.Entrants.Single(e => e.Number == 1);
            Assert.True((await _factory.EventsAsync(e => e.ScratchAsync(id, excluded.Id, true))).Succeeded);
            await _factory.EventsAsync(e => e.FinishAsync(id, race.Order(1, 4, 2)));

            var finished = await _factory.EventAsync(id);
            Assert.Equal(1, finished.Entrants.Single(e => e.Number == 1).Position);
            Assert.Equal(LegStatus.Void, finished.Selection(MarketType.RaceWinner, "E1").Result);
            Assert.Equal(LegStatus.Won, finished.Selection(MarketType.RaceWinner, "E4").Result);
            Assert.Equal(LegStatus.Lost, finished.Selection(MarketType.RaceWinner, "E2").Result);
        }

        [Fact]
        public async Task Postponed_event_keeps_its_date_until_it_gets_a_new_one()
        {
            var id = await _factory.MatchAsync();
            await _factory.EventsAsync(e => e.PostponeAsync(id, null));
            Assert.Equal(EventStatus.Postponed, (await _factory.EventAsync(id)).Status);

            var startsAt = DateTime.UtcNow.AddDays(2);
            await _factory.EventsAsync(e => e.PostponeAsync(id, startsAt));
            var sportEvent = await _factory.EventAsync(id);
            Assert.Equal(EventStatus.Scheduled, sportEvent.Status);
            Assert.Equal(startsAt, sportEvent.StartsAt);
        }

        [Fact]
        public async Task Scratched_runner_leaves_the_race_and_moves_the_prices()
        {
            var id = await _factory.RaceAsync();
            var before = await _factory.EventAsync(id);
            var favourite = before.Entrants.Single(e => e.Number == 1);
            var second = before.Selection(MarketType.RaceWinner, "E2").Odds;

            Assert.True((await _factory.EventsAsync(e => e.ScratchAsync(id, favourite.Id))).Succeeded);

            var after = await _factory.EventAsync(id);
            var scratched = after.Entrants.Single(e => e.Id == favourite.Id);
            Assert.Equal(EntrantStatus.Scratched, scratched.Status);
            Assert.Equal(Scratches.Percent(before.Selection(MarketType.RaceWinner, "E1").Odds), scratched.Deduction);
            Assert.False(after.Selection(MarketType.RaceWinner, "E1").Active);
            Assert.True(after.Selection(MarketType.RaceWinner, "E2").Odds < second);

            await _factory.EventsAsync(e => e.FinishAsync(id, after.Order(3, 2, 4)));
            var final = await _factory.EventAsync(id);
            Assert.Equal(LegStatus.Won, final.Selection(MarketType.RaceWinner, "E3").Result);
            Assert.Equal(LegStatus.Won, final.Selection(MarketType.TopFinish, "E2").Result);
            Assert.Equal(LegStatus.Void, final.Selection(MarketType.RaceWinner, "E1").Result);
        }

        [Fact]
        public async Task Cancelled_event_voids_every_market()
        {
            var id = await _factory.MatchAsync(SportProfiles.Soccer);
            Assert.True((await _factory.EventsAsync(e => e.VoidAsync(id, "postponed"))).Succeeded);

            var sportEvent = await _factory.EventAsync(id);
            Assert.All(sportEvent.Markets, m => Assert.Equal(MarketStatus.Void, m.Status));
            Assert.All(sportEvent.Markets.SelectMany(m => m.Selections), s => Assert.Equal(LegStatus.Void, s.Result));
            var retry = await _factory.EventsAsync(e => e.FinishAsync(id, new EventResultRequest { HomeScore = 1, AwayScore = 0 }));
            Assert.False(retry.Succeeded);
        }

        [Fact]
        public async Task Results_of_a_day_show_the_podium_and_the_cancelled_events()
        {
            var raceId = await _factory.RaceAsync(6, startsInHours: -50);
            var matchId = await _factory.MatchAsync(startsInHours: -50);
            var otherDayId = await _factory.MatchAsync(startsInHours: -80);
            var race = await _factory.EventAsync(raceId);
            await _factory.EventsAsync(e => e.FinishAsync(raceId, race.Order(5, 2, 6)));
            await _factory.EventsAsync(e => e.VoidAsync(matchId, "lluvia"));
            await _factory.EventsAsync(e => e.FinishAsync(otherDayId, new EventResultRequest { HomeScore = 4, AwayScore = 1 }));

            var client = await _factory.ClientForAsync(TestApi.Player1);
            var from = DateTime.UtcNow.AddHours(-60).ToString("O");
            var to = DateTime.UtcNow.AddHours(-40).ToString("O");
            var page = await client.GetAsync<PagedResult<EventSummaryDto>>($"/api/sportsbook/events?finished=true&from={from}&to={to}&pageSize=50");

            Assert.Equal(new[] { 5, 2, 6 }, page.Items.Single(e => e.Id == raceId).Finishers.Select(f => f.Number));
            Assert.Equal(EventStatus.Cancelled, page.Items.Single(e => e.Id == matchId).Status);
            Assert.DoesNotContain(page.Items, e => e.Id == otherDayId);
        }

        [Theory]
        [InlineData(1.25, 75)]
        [InlineData(2.0, 45)]
        [InlineData(4.5, 20)]
        [InlineData(21, 0)]
        public void Deduction_depends_on_the_scratched_price(double odds, int percent)
        {
            Assert.Equal(percent, Scratches.Percent((decimal)odds));
        }
    }
}
