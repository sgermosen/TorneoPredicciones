using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using CompeTournament.Shared.Auth;
using CompeTournament.Shared.Tournaments;
using Xunit;

namespace CompeTournament.Tests
{
    public class GroupPrivacyTests : IClassFixture<ApiFactory>
    {
        private readonly ApiFactory _factory;

        public GroupPrivacyTests(ApiFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Private_group_is_hidden_from_strangers()
        {
            var owner = await LoginAsync("jugador1@example.com");
            var group = await CreateGroupAsync(owner, isPublic: false);
            var match = await CreateMatchAsync(owner, group.Id, DateTime.UtcNow.AddDays(1));

            var stranger = await LoginAsync("jugador2@example.com");
            foreach (var url in new[]
            {
                $"/api/groups/{group.Id}",
                $"/api/groups/{group.Id}/leaderboard",
                $"/api/groups/{group.Id}/recap",
                $"/api/matches/{match.Id}"
            })
            {
                var response = await stranger.GetAsync(url);
                Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            }
        }

        [Fact]
        public async Task Private_group_is_visible_for_members_owner_and_admin()
        {
            var owner = await LoginAsync("jugador1@example.com");
            var group = await CreateGroupAsync(owner, isPublic: false);
            await owner.PostAsJsonAsync($"/api/groups/{group.Id}/members/invite", new InviteMemberRequest { Email = "jugador2@example.com" });

            foreach (var email in new[] { "jugador1@example.com", "jugador2@example.com", "admin@example.com" })
            {
                var client = await LoginAsync(email);
                var response = await client.GetAsync($"/api/groups/{group.Id}/leaderboard");
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            }
        }

        [Fact]
        public async Task Blocked_member_loses_access_to_a_public_group()
        {
            var owner = await LoginAsync("jugador1@example.com");
            var group = await CreateGroupAsync(owner, isPublic: true);
            var invited = await owner.PostAsJsonAsync($"/api/groups/{group.Id}/members/invite", new InviteMemberRequest { Email = "jugador2@example.com" });
            var member = await invited.Content.ReadFromJsonAsync<LeaderboardEntryDto>();

            await owner.PostAsync($"/api/groups/{group.Id}/members/{member!.UserId}/block", null);

            var blocked = await LoginAsync("jugador2@example.com");
            var response = await blocked.GetAsync($"/api/groups/{group.Id}");
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        [Fact]
        public async Task Predictions_stop_at_the_group_cutoff()
        {
            var owner = await LoginAsync("jugador1@example.com");
            var group = await CreateGroupAsync(owner, isPublic: true, cutoffMinutes: 60);
            var closing = await CreateMatchAsync(owner, group.Id, DateTime.UtcNow.AddMinutes(45));
            var open = await CreateMatchAsync(owner, group.Id, DateTime.UtcNow.AddMinutes(90));

            Assert.False(closing.IsOpen);
            Assert.True(open.IsOpen);
            Assert.Equal(open.DateTime.AddMinutes(-60), open.ClosesAt);

            var late = await owner.PostAsJsonAsync("/api/predictions", new PredictionRequest { MatchId = closing.Id, LocalPoints = 1, VisitorPoints = 0 });
            var onTime = await owner.PostAsJsonAsync("/api/predictions", new PredictionRequest { MatchId = open.Id, LocalPoints = 1, VisitorPoints = 0 });

            Assert.Equal(HttpStatusCode.BadRequest, late.StatusCode);
            Assert.Equal(HttpStatusCode.OK, onTime.StatusCode);
        }

        [Fact]
        public async Task Duels_need_an_open_match()
        {
            var owner = await LoginAsync("jugador1@example.com");
            var group = await CreateGroupAsync(owner, isPublic: true, cutoffMinutes: 60);
            var invited = await owner.PostAsJsonAsync($"/api/groups/{group.Id}/members/invite", new InviteMemberRequest { Email = "jugador2@example.com" });
            var rival = await invited.Content.ReadFromJsonAsync<LeaderboardEntryDto>();
            var closing = await CreateMatchAsync(owner, group.Id, DateTime.UtcNow.AddMinutes(30));

            var response = await owner.PostAsJsonAsync($"/api/groups/{group.Id}/duels", new CreateDuelRequest { MatchId = closing.Id, OpponentUserId = rival!.UserId });

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        private async Task<HttpClient> LoginAsync(string email)
        {
            var client = _factory.CreateClient();
            var response = await client.PostAsJsonAsync("/api/auth/token", new TokenRequest { Username = email, Password = "Torneo2026" });
            response.EnsureSuccessStatusCode();
            var token = await response.Content.ReadFromJsonAsync<TokenResponse>();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token!.Token);
            return client;
        }

        private static async Task<GroupDto> CreateGroupAsync(HttpClient client, bool isPublic, int cutoffMinutes = 0)
        {
            var response = await client.PostAsJsonAsync("/api/groups", new CreateGroupRequest
            {
                Name = "Peña de prueba",
                TournamentTypeId = 1,
                IsPublic = isPublic,
                PredictionCutoffMinutes = cutoffMinutes
            });
            response.EnsureSuccessStatusCode();
            return (await response.Content.ReadFromJsonAsync<GroupDto>())!;
        }

        private static async Task<MatchDto> CreateMatchAsync(HttpClient client, int groupId, DateTime kickoff)
        {
            var league = await PostAsync<LeagueDto>(client, $"/api/groups/{groupId}/leagues", new CreateLeagueRequest { Name = "Liga" });
            var local = await PostAsync<StandingDto>(client, $"/api/groups/{groupId}/teams", new CreateTeamRequest { LeagueId = league.Id, Name = "Local" });
            var visitor = await PostAsync<StandingDto>(client, $"/api/groups/{groupId}/teams", new CreateTeamRequest { LeagueId = league.Id, Name = "Visitante" });
            return await PostAsync<MatchDto>(client, $"/api/groups/{groupId}/matches", new CreateMatchRequest
            {
                LocalId = local.TeamId,
                VisitorId = visitor.TeamId,
                DateTime = kickoff
            });
        }

        private static async Task<T> PostAsync<T>(HttpClient client, string url, object body)
        {
            var response = await client.PostAsJsonAsync(url, body);
            response.EnsureSuccessStatusCode();
            return (await response.Content.ReadFromJsonAsync<T>())!;
        }
    }
}
