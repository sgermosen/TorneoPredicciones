using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using CompeTournament.Backend.Betting.Catalog;
using CompeTournament.Backend.Data;
using CompeTournament.Backend.Data.Entities;
using CompeTournament.Shared;
using CompeTournament.Shared.Home;
using CompeTournament.Shared.Sportsbook;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CompeTournament.Tests
{
    public class HomeTests : IClassFixture<ApiFactory>
    {
        private readonly ApiFactory _factory;

        public HomeTests(ApiFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Search_ignores_accents_and_knows_nicknames()
        {
            var client = await _factory.ClientForAsync(TestApi.Player1);
            var id = await NamedMatchAsync("Águilas Cibaeñas", "Tigres del Licey", 5);

            foreach (var search in new[] { "aguilas", "CIBAEÑAS", "azules", "licey aguilas", "béisbol licey" })
            {
                var found = await client.GetAsync<PagedResult<EventSummaryDto>>($"/api/sportsbook/events?search={Uri.EscapeDataString(search)}");
                Assert.Contains(found.Items, e => e.Id == id);
            }

            var nothing = await client.GetAsync<PagedResult<EventSummaryDto>>("/api/sportsbook/events?search=licey%20escogido");
            Assert.DoesNotContain(nothing.Items, e => e.Id == id);
        }

        [Fact]
        public async Task Favorites_are_kept_once_and_come_first()
        {
            var client = await _factory.ClientForAsync(TestApi.Player1);
            await _factory.MatchAsync(startsInHours: 1);
            var liked = await _factory.EventAsync(await _factory.MatchAsync(startsInHours: 30));

            await AddAsync(client, FavoriteKind.Competitor, liked.HomeId.ToString()!);
            await AddAsync(client, FavoriteKind.Competitor, liked.HomeId.ToString()!);
            var favorites = await client.GetAsync<List<FavoriteDto>>("/api/favorites");
            Assert.Equal(liked.Home.Name, Assert.Single(favorites, f => f.Key == liked.HomeId.ToString()).Name);

            var home = await client.GetAsync<HomeDto>("/api/home");
            Assert.Equal(liked.Id, home.Featured.Id);
            Assert.DoesNotContain(home.Upcoming, e => e.Id == liked.Id);

            var other = await _factory.ClientForAsync(TestApi.Player2);
            Assert.DoesNotContain(await other.GetAsync<List<FavoriteDto>>("/api/favorites"), f => f.Key == liked.HomeId.ToString());

            (await client.DeleteAsync($"/api/favorites/Competitor/{liked.HomeId}")).EnsureSuccessStatusCode();
            Assert.DoesNotContain(await client.GetAsync<List<FavoriteDto>>("/api/favorites"), f => f.Key == liked.HomeId.ToString());
        }

        [Fact]
        public async Task Unknown_or_private_things_cannot_be_favorites()
        {
            var client = await _factory.ClientForAsync(TestApi.Player2);
            var hidden = await _factory.EventAsync(await _factory.MatchAsync(groupId: await PrivateGroupAsync()));

            foreach (var url in new[] { "Sport/quidditch", "Competitor/999999", "Competitor/abc", $"Competitor/{hidden.HomeId}", $"Competition/{hidden.CompetitionId}" })
            {
                Assert.Equal(HttpStatusCode.NotFound, (await client.PutAsync($"/api/favorites/{url}", null)).StatusCode);
            }
        }

        [Fact]
        public async Task Home_shows_what_most_people_play_without_private_events()
        {
            var match = await _factory.EventAsync(await _factory.MatchAsync(startsInHours: 6));
            var hidden = await _factory.MatchAsync(groupId: await PrivateGroupAsync(), startsInHours: 2);
            var home = match.Selection(MarketType.Winner, SelectionCodes.Home);
            var away = match.Selection(MarketType.Winner, SelectionCodes.Away);

            for (var i = 0; i < 4; i++)
            {
                var player = await PlayerAsync();
                await player.PlaceAsync(BetSeed.Slip(100, i < 3 ? home : away));
                await player.PlaceAsync(BetSeed.Slip(100, i < 3 ? home : away));
            }

            var client = await _factory.ClientForAsync(TestApi.Player2);
            var page = await client.GetAsync<HomeDto>("/api/home");
            var pick = Assert.Single(page.Popular, p => p.EventId == match.Id);

            Assert.Equal(home.Id, pick.SelectionId);
            Assert.Equal(3, pick.Players);
            Assert.Equal(0.75m, pick.Share);
            Assert.DoesNotContain(page.Live.Concat(page.Upcoming).Append(page.Featured), e => e.Id == hidden);
        }

        [Fact]
        public async Task Trends_wait_for_five_players_and_form_shows_past_results()
        {
            var client = await _factory.ClientForAsync(TestApi.Player1);
            var past = await _factory.EventAsync(await _factory.MatchAsync(startsInHours: 1));
            await _factory.EventsAsync(events => events.FinishAsync(past.Id, new EventResultRequest { HomeScore = 6, AwayScore = 2, PeriodsPlayed = 9 }));
            var next = await RematchAsync(past);
            var over = next.Selection(MarketType.Total, SelectionCodes.Over);

            for (var i = 1; i <= 5; i++)
            {
                await (await PlayerAsync()).PlaceAsync(BetSeed.Slip(100, over));
                var insights = await client.GetAsync<EventInsightsDto>($"/api/sportsbook/events/{next.Id}/insights");
                Assert.Equal(i == 5, insights.Trends.Count == 1);
            }

            var final = await client.GetAsync<EventInsightsDto>($"/api/sportsbook/events/{next.Id}/insights");
            Assert.Equal(PastResult.Won, Assert.Single(final.HomeForm).Result);
            Assert.Equal(PastResult.Lost, Assert.Single(final.AwayForm).Result);
            Assert.Equal(6, Assert.Single(final.HeadToHead).Score);
            Assert.Equal(1m, Assert.Single(final.Trends).Selections.Single().Share);
        }

        [Fact]
        public async Task Race_card_shows_the_last_positions_of_each_runner()
        {
            var client = await _factory.ClientForAsync(TestApi.Player1);
            var past = await _factory.EventAsync(await _factory.RaceAsync(runners: 4));
            await _factory.EventsAsync(events => events.FinishAsync(past.Id, past.Order(3, 1, 2, 4)));
            var next = await RematchAsync(past);

            var races = await client.GetAsync<PagedResult<EventSummaryDto>>("/api/sportsbook/events?format=Field");
            var insights = await client.GetAsync<EventInsightsDto>($"/api/sportsbook/events/{next.Id}/insights");
            var winner = insights.Runners.Single(r => r.EntrantId == next.Entrants.Single(e => e.Number == 3).Id);

            Assert.Contains(races.Items, e => e.Id == next.Id);
            Assert.All(races.Items, e => Assert.Equal(EventFormat.Field, e.Format));
            Assert.Equal(1, winner.Wins);
            Assert.Equal(1, Assert.Single(winner.LastPositions));
        }

        private static async Task AddAsync(HttpClient client, FavoriteKind kind, string key)
        {
            var response = await client.PutAsync($"/api/favorites/{kind}/{key}", null);
            Assert.True(response.IsSuccessStatusCode, await response.Content.ReadAsStringAsync());
        }

        private Task<int> NamedMatchAsync(string home, string away, double startsInHours)
        {
            return _factory.InScopeAsync(async services =>
            {
                var context = services.GetRequiredService<ApplicationDbContext>();
                var competition = new Competition
                {
                    Sport = await context.Sports.SingleAsync(s => s.Code == SportProfiles.Baseball),
                    Name = "Invernal",
                    Active = true
                };
                var sportEvent = services.GetRequiredService<IEventFactory>().CreateMatch(new MatchDraft
                {
                    Competition = competition,
                    Home = new Competitor { Competition = competition, Name = home, Rating = 1500, Active = true },
                    Away = new Competitor { Competition = competition, Name = away, Rating = 1500, Active = true },
                    StartsAt = DateTime.UtcNow.AddHours(startsInHours)
                });
                await context.SaveChangesAsync();
                return sportEvent.Id;
            });
        }

        private async Task<SportEvent> RematchAsync(SportEvent past)
        {
            var id = await _factory.InScopeAsync(async services =>
            {
                var context = services.GetRequiredService<ApplicationDbContext>();
                var factory = services.GetRequiredService<IEventFactory>();
                var competition = await context.Competitions.Include(c => c.Sport).SingleAsync(c => c.Id == past.CompetitionId);
                var competitors = await context.Competitors.Where(c => c.CompetitionId == competition.Id).ToListAsync();
                var starts = DateTime.UtcNow.AddHours(20);
                var sportEvent = past.Format == EventFormat.Field
                    ? factory.CreateRace(new RaceDraft
                    {
                        Competition = competition,
                        Name = "Revancha",
                        StartsAt = starts,
                        Runners = past.Entrants.Select(e => new RunnerDraft { Number = e.Number, Competitor = competitors.Single(c => c.Id == e.CompetitorId) }).ToList()
                    })
                    : factory.CreateMatch(new MatchDraft
                    {
                        Competition = competition,
                        Home = competitors.Single(c => c.Id == past.HomeId),
                        Away = competitors.Single(c => c.Id == past.AwayId),
                        StartsAt = starts
                    });
                await context.SaveChangesAsync();
                return sportEvent.Id;
            });
            return await _factory.EventAsync(id);
        }

        private Task<int> PrivateGroupAsync()
        {
            return _factory.InScopeAsync(async services =>
            {
                var context = services.GetRequiredService<ApplicationDbContext>();
                var group = await context.Groups.AsNoTracking().FirstAsync();
                group.Id = 0;
                group.Name = $"Peña {Guid.NewGuid():N}";
                group.InviteCode = null;
                context.Groups.Add(group);
                await context.SaveChangesAsync();
                return group.Id;
            });
        }

        private async Task<HttpClient> PlayerAsync() => await _factory.ClientForAsync(await _factory.CreatePlayerAsync());
    }
}
