using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using CompeTournament.Backend.Betting.Catalog;
using CompeTournament.Backend.Data;
using CompeTournament.Backend.Data.Entities;
using CompeTournament.Backend.Jobs;
using CompeTournament.Shared.Notifications;
using CompeTournament.Shared.Sportsbook;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CompeTournament.Tests
{
    public class FavoritesJobTests : IClassFixture<ApiFactory>
    {
        private readonly ApiFactory _factory;

        public FavoritesJobTests(ApiFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Fans_hear_once_before_the_game_and_once_at_the_end()
        {
            var email = await _factory.CreatePlayerAsync();
            var fan = await _factory.ClientForAsync(email);
            var game = await _factory.EventAsync(await _factory.MatchAsync(startsInHours: 0.4));
            var later = await _factory.EventAsync(await _factory.MatchAsync(startsInHours: 2));
            await FollowAsync(email, game.Home, game.Away, later.Home);

            await RunAsync();
            await RunAsync();
            var reminder = Assert.Single(await NoticesAsync(fan));
            Assert.Equal($"{game.Home.Name} juega en 24 minutos: {game.Name}.", reminder.Body);
            Assert.Equal($"events/{game.Id}", reminder.Link);

            await FinishAsync(game.Id, new EventResultRequest { HomeScore = 5, AwayScore = 3 });
            await RunAsync();
            await RunAsync();
            var notices = await NoticesAsync(fan);
            Assert.Equal(2, notices.Count);
            Assert.Contains(notices, n => n.Body == $"Final: {game.Away.Name} 3, {game.Home.Name} 5.");
        }

        [Fact]
        public async Task Races_tell_the_place_and_skip_scratched_runners()
        {
            var email = await _factory.CreatePlayerAsync();
            var other = await _factory.CreatePlayerAsync();
            var race = await _factory.EventAsync(await _factory.RaceAsync(startsInHours: 0.2));
            await FollowAsync(email, race.Entrants.Single(e => e.Number == 3).Competitor);
            await FollowAsync(other, race.Entrants.Single(e => e.Number == 8).Competitor);
            await _factory.EventsAsync(e => e.ScratchAsync(race.Id, race.Entrants.Single(x => x.Number == 8).Id));

            race = await _factory.EventAsync(race.Id);
            await FinishAsync(race.Id, race.Order(1, 3, 2));
            await RunAsync();

            var notice = Assert.Single(await NoticesAsync(await _factory.ClientForAsync(email)));
            Assert.Equal($"{race.Entrants.Single(e => e.Number == 3).Competitor.Name} terminó en el puesto 2: {race.Name}.", notice.Body);
            Assert.Empty(await NoticesAsync(await _factory.ClientForAsync(other)));
        }

        [Fact]
        public async Task Group_games_are_only_announced_to_its_members()
        {
            var outsider = await _factory.CreatePlayerAsync();
            var groupId = await _factory.InScopeAsync(services => services.GetRequiredService<ApplicationDbContext>().Groups.Select(g => g.Id).FirstAsync());
            var fight = await _factory.EventAsync(await _factory.MatchAsync("boxing", groupId, startsInHours: 0.4));
            await FollowAsync(outsider, fight.Home);
            await FollowAsync(TestApi.Player1, fight.Home);
            await _factory.InScopeAsync(async services =>
            {
                var context = services.GetRequiredService<ApplicationDbContext>();
                var userId = context.Users.Single(u => u.Email == TestApi.Player1).Id;
                if (!await context.GroupUsers.AnyAsync(gu => gu.GroupId == groupId && gu.ApplicationUserId == userId))
                {
                    context.GroupUsers.Add(new GroupUser { GroupId = groupId, ApplicationUserId = userId, IsAccepted = true });
                }

                return await context.SaveChangesAsync();
            });

            await FinishAsync(fight.Id, new EventResultRequest { HomeScore = 0, AwayScore = 1 });
            await RunAsync();

            var notice = Assert.Single(await NoticesAsync(await _factory.ClientForAsync(TestApi.Player1)));
            Assert.Equal($"Final: {fight.Away.Name} venció a {fight.Home.Name}.", notice.Body);
            Assert.Empty(await NoticesAsync(await _factory.ClientForAsync(outsider)));
        }

        private Task<bool> RunAsync()
        {
            return _factory.InScopeAsync(async services =>
            {
                await services.GetRequiredService<FavoritesJob>().RunAsync(default);
                return true;
            });
        }

        private async Task FinishAsync(int eventId, EventResultRequest result)
        {
            Assert.True((await _factory.EventsAsync(e => e.FinishAsync(eventId, result))).Succeeded);
            Assert.NotNull((await _factory.EventAsync(eventId)).SettledAt);
        }

        private Task<int> FollowAsync(string email, params Competitor[] competitors)
        {
            return _factory.InScopeAsync(async services =>
            {
                var context = services.GetRequiredService<ApplicationDbContext>();
                var userId = context.Users.Single(u => u.Email == email).Id;
                for (var i = 0; i < competitors.Length; i++)
                {
                    context.Favorites.Add(new Favorite
                    {
                        ApplicationUserId = userId,
                        Kind = FavoriteKind.Competitor,
                        Key = competitors[i].Id.ToString(),
                        Name = competitors[i].Name,
                        CreatedAt = DateTime.UtcNow.AddSeconds(i)
                    });
                }

                return await context.SaveChangesAsync();
            });
        }

        private static Task<List<NotificationDto>> NoticesAsync(HttpClient client) =>
            client.GetAsync<List<NotificationDto>>("/api/notifications?category=Favorites");
    }
}
