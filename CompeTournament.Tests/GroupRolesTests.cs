using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using CompeTournament.Backend.Betting.Catalog;
using CompeTournament.Shared;
using CompeTournament.Shared.Groups;
using CompeTournament.Shared.Sportsbook;
using CompeTournament.Shared.Tournaments;
using CompeTournament.Shared.Wallets;
using Xunit;

namespace CompeTournament.Tests
{
    public class GroupRolesTests : IClassFixture<ApiFactory>
    {
        private readonly ApiFactory _factory;

        public GroupRolesTests(ApiFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Referee_closes_matches_but_does_not_manage()
        {
            var owner = await _factory.ClientForAsync(TestApi.Player1);
            var referee = await _factory.ClientForAsync(TestApi.Player2);
            var group = await CreateAsync(owner, new CreateGroupRequest { Name = "Liga con árbitro", TournamentTypeId = 1, JoinMode = GroupJoinMode.Open });
            Assert.Equal(GroupRole.Owner, group.MyRole);
            Assert.Equal(HttpStatusCode.NoContent, (await referee.PostAsync($"/api/groups/{group.Id}/join", null)).StatusCode);
            var matchId = await MatchAsync(owner, group.Id);
            var score = new CloseMatchRequest { LocalPoints = 1, VisitorPoints = 0 };

            Assert.Equal(HttpStatusCode.Forbidden, (await referee.PostAsJsonAsync($"/api/matches/{matchId}/close", score)).StatusCode);
            await SetRoleAsync(owner, group.Id, TestApi.Player2, GroupRole.Referee);
            Assert.Equal(HttpStatusCode.Forbidden, (await referee.PostAsJsonAsync($"/api/groups/{group.Id}/leagues", new CreateLeagueRequest { Name = "Otra" })).StatusCode);
            Assert.Equal(HttpStatusCode.NoContent, (await referee.PostAsJsonAsync($"/api/matches/{matchId}/close", score)).StatusCode);

            var detail = await referee.GetAsync<GroupDetailDto>($"/api/groups/{group.Id}");
            Assert.True(detail.CanSettle);
            Assert.False(detail.CanManage);
            var log = await referee.GetAsync<PagedResult<GroupLogDto>>($"/api/groups/{group.Id}/log");
            Assert.Contains(log.Items, l => l.Text.Contains("ahora es árbitro"));
        }

        [Fact]
        public async Task Spectator_cannot_predict()
        {
            var owner = await _factory.ClientForAsync(TestApi.Player1);
            var spectator = await _factory.ClientForAsync(TestApi.Player2);
            var group = await CreateAsync(owner, new CreateGroupRequest { Name = "Con gradas", TournamentTypeId = 1, JoinMode = GroupJoinMode.Open });
            await spectator.PostAsync($"/api/groups/{group.Id}/join", null);
            var matchId = await MatchAsync(owner, group.Id);
            await SetRoleAsync(owner, group.Id, TestApi.Player2, GroupRole.Spectator);

            var response = await spectator.PostAsJsonAsync("/api/predictions", new PredictionRequest { MatchId = matchId, LocalPoints = 1, VisitorPoints = 0 });
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        [Fact]
        public async Task Join_mode_decides_who_gets_in()
        {
            var owner = await _factory.ClientForAsync(TestApi.Player1);
            var other = await _factory.ClientForAsync(TestApi.Player2);
            var approval = await CreateAsync(owner, new CreateGroupRequest { Name = "Con aprobación", TournamentTypeId = 1 });
            await other.PostAsync($"/api/groups/{approval.Id}/join", null);
            Assert.False((await other.GetAsync<GroupDetailDto>($"/api/groups/{approval.Id}")).IsAccepted);

            var invite = await CreateAsync(owner, new CreateGroupRequest { Name = "Por invitación", TournamentTypeId = 1, JoinMode = GroupJoinMode.InviteOnly });
            Assert.Equal(HttpStatusCode.Forbidden, (await other.PostAsync($"/api/groups/{invite.Id}/join", null)).StatusCode);

            var old = await owner.GetAsync<GroupInviteDto>($"/api/groups/{invite.Id}/invite");
            var renewed = await (await owner.PostAsync($"/api/groups/{invite.Id}/invite/renew", null)).Content.ReadFromJsonAsync<GroupInviteDto>();
            Assert.Equal(HttpStatusCode.NotFound, (await other.PostAsJsonAsync("/api/groups/join-by-code", new JoinByCodeRequest { Code = old.Code })).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await other.PostAsJsonAsync("/api/groups/join-by-code", new JoinByCodeRequest { Code = renewed!.Code })).StatusCode);
        }

        [Fact]
        public async Task Owner_transfers_before_leaving_and_archives()
        {
            var owner = await _factory.ClientForAsync(TestApi.Player1);
            var heir = await _factory.ClientForAsync(TestApi.Player2);
            var group = await CreateAsync(owner, new CreateGroupRequest { Name = "Cambio de mando", TournamentTypeId = 1, JoinMode = GroupJoinMode.Open });
            await heir.PostAsync($"/api/groups/{group.Id}/join", null);
            var heirId = await _factory.UserIdAsync(TestApi.Player2);

            Assert.Equal(HttpStatusCode.Conflict, (await owner.PostAsync($"/api/groups/{group.Id}/leave", null)).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await heir.PostAsync($"/api/groups/{group.Id}/members/{heirId}/transfer", null)).StatusCode);
            Assert.Equal(HttpStatusCode.NoContent, (await owner.PostAsync($"/api/groups/{group.Id}/members/{heirId}/transfer", null)).StatusCode);
            Assert.Equal(HttpStatusCode.NoContent, (await owner.PostAsync($"/api/groups/{group.Id}/leave", null)).StatusCode);
            Assert.Equal(HttpStatusCode.NoContent, (await heir.PostAsync($"/api/groups/{group.Id}/archive", null)).StatusCode);
            Assert.DoesNotContain(await heir.GetAsync<GroupDto[]>("/api/groups/mine"), g => g.Id == group.Id);
        }

        [Fact]
        public async Task Betting_rules_open_the_group_wallet()
        {
            var owner = await _factory.ClientForAsync(TestApi.Player1);
            var group = await CreateAsync(owner, new CreateGroupRequest { Name = "Con jugadas", TournamentTypeId = 1, CreditsEnabled = true, InitialCredits = 500 });
            var url = $"/api/groups/{group.Id}/betting-rules";
            Assert.False((await owner.GetAsync<BettingRulesDto>(url)).Enabled);

            var home = (await _factory.EventAsync(await _factory.MatchAsync(SportProfiles.Soccer))).Selection(MarketType.MatchResult, SelectionCodes.Home);
            var slip = BetSeed.Slip(50, home);
            slip.Wallet = WalletKind.Group;
            slip.ScopeId = group.Id;
            Assert.Contains("activadas", await owner.RejectedAsync(slip));

            Assert.Equal(HttpStatusCode.BadRequest, (await owner.PutAsJsonAsync(url, new BettingRulesDto { Enabled = true, MinStake = 50, MaxStake = 10 })).StatusCode);
            Assert.Equal(HttpStatusCode.NoContent, (await owner.PutAsJsonAsync(url, new BettingRulesDto { Enabled = true, MinStake = 10, MaxStake = 200 })).StatusCode);
            await owner.PlaceAsync(slip);
            Assert.Equal(HttpStatusCode.Conflict, (await owner.PostAsync($"/api/groups/{group.Id}/archive", null)).StatusCode);

            var log = await owner.GetAsync<PagedResult<GroupLogDto>>($"/api/groups/{group.Id}/log");
            Assert.Contains(log.Items, l => l.Text.Contains("máximo 200"));
        }

        private static async Task<GroupDto> CreateAsync(HttpClient client, CreateGroupRequest request) =>
            (await (await client.PostAsJsonAsync("/api/groups", request)).Content.ReadFromJsonAsync<GroupDto>())!;

        private async Task SetRoleAsync(HttpClient client, int groupId, string email, GroupRole role)
        {
            var userId = await _factory.UserIdAsync(email);
            var response = await client.PutAsJsonAsync($"/api/groups/{groupId}/members/{userId}/role", new SetRoleRequest { Role = role });
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        }

        private static async Task<int> MatchAsync(HttpClient owner, int groupId)
        {
            var league = await (await owner.PostAsJsonAsync($"/api/groups/{groupId}/leagues", new CreateLeagueRequest { Name = "Liga" })).Content.ReadFromJsonAsync<LeagueDto>();
            var teams = new int[2];
            for (var i = 0; i < teams.Length; i++)
            {
                var team = await owner.PostAsJsonAsync($"/api/groups/{groupId}/teams", new CreateTeamRequest { LeagueId = league!.Id, Name = $"Equipo {i}" });
                teams[i] = (await team.Content.ReadFromJsonAsync<StandingDto>())!.TeamId;
            }

            var match = await owner.PostAsJsonAsync($"/api/groups/{groupId}/matches", new CreateMatchRequest
            {
                LocalId = teams[0],
                VisitorId = teams[1],
                DateTime = System.DateTime.UtcNow.AddDays(1)
            });
            return (await match.Content.ReadFromJsonAsync<MatchDto>())!.Id;
        }
    }
}
