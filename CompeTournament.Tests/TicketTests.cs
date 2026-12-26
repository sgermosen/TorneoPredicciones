using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using CompeTournament.Backend.Betting.Bets;
using CompeTournament.Backend.Data;
using CompeTournament.Backend.Data.Entities;
using CompeTournament.Shared.Bets;
using CompeTournament.Shared.Betting;
using CompeTournament.Shared.Sportsbook;
using CompeTournament.Shared.Wallets;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CompeTournament.Tests
{
    public class TicketTests : IClassFixture<ApiFactory>
    {
        private readonly ApiFactory _factory;

        public TicketTests(ApiFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task A_shared_ticket_opens_without_an_account_and_without_naming_the_player()
        {
            var home = await PickAsync();
            var away = await PickAsync(SelectionCodes.Away);
            var player = await _factory.ClientForAsync(TestApi.Player1);
            var slip = BetSeed.Slip(137, home, away);
            slip.IsShared = true;
            var bet = await player.PlaceAsync(slip);

            var page = await ReadAsync($"/boleto?codigo={bet.Code.Replace("-", " ").ToLower()}");

            Assert.Contains(bet.Code, page);
            Assert.Contains("Combinada de 2", page);
            Assert.Contains("2 por decidir", page);
            Assert.Contains("Cada 100 fichas cobran", page);
            Assert.Contains($"<strong>{bet.Legs[0].SelectionName}</strong>", page);
            Assert.Contains($"href=\"/app/jugadas/{bet.Code}\"", page);
            Assert.DoesNotContain((await player.BetAsync(bet.Code)).UserName, page);
            Assert.DoesNotContain("137", page);
        }

        [Fact]
        public async Task A_ticket_tells_how_each_leg_ended()
        {
            var home = await PickAsync();
            var away = await PickAsync(SelectionCodes.Away);
            var player = await _factory.ClientForAsync(TestApi.Player1);
            var slip = BetSeed.Slip(100, home, away);
            slip.IsShared = true;
            var bet = await player.PlaceAsync(slip);

            await _factory.EventsAsync(e => e.FinishAsync(EventOf(bet, home), new EventResultRequest { HomeScore = 5, AwayScore = 2 }));
            var page = await ReadAsync($"/boleto/{bet.Code}");
            Assert.Contains("1 ya acertó, 1 por decidir", page);
            Assert.Contains(">2–5</b>", page);

            await _factory.EventsAsync(e => e.FinishAsync(EventOf(bet, away), new EventResultRequest { HomeScore = 4, AwayScore = 3 }));
            page = await ReadAsync($"/boleto/{bet.Code}");
            Assert.Contains("No acertado", page);
            Assert.DoesNotContain("Cada 100 fichas", page);
            Assert.DoesNotContain("Entrar y repetirla", page);
        }

        [Fact]
        public async Task Private_and_group_tickets_are_not_public()
        {
            var player = await _factory.ClientForAsync(TestApi.Player1);
            var bet = await player.PlaceAsync(BetSeed.Slip(100, await PickAsync()));
            await AssertHiddenAsync(bet.Code);

            Assert.True((await player.PutAsync($"/api/bets/{bet.Code}/share?shared=true", null)).IsSuccessStatusCode);
            Assert.Contains(bet.Code, await ReadAsync($"/boleto/{bet.Code}"));

            await _factory.InScopeAsync(async services =>
            {
                var context = services.GetRequiredService<ApplicationDbContext>();
                var group = await context.Groups.FirstAsync();
                return await context.Bets.Where(b => b.Code == bet.Code).ExecuteUpdateAsync(b => b.SetProperty(x => x.GroupId, group.Id));
            });
            await AssertHiddenAsync(bet.Code);
        }

        [Theory]
        [InlineData("/boleto/ABC", "8 letras y números")]
        [InlineData("/boleto?codigo=0000-OOOO", "8 letras y números")]
        [InlineData("/boleto?codigo=%3Cb%3Ehola", "8 letras y números")]
        [InlineData("/boleto/ZZZZ-ZZZZ", "No hay un boleto compartido")]
        public async Task A_wrong_code_keeps_the_form_with_a_clear_message(string path, string message)
        {
            var response = await _factory.CreateClient().GetAsync(path);
            var page = await response.Content.ReadAsStringAsync();

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            Assert.Contains(message, WebUtility.HtmlDecode(page));
            Assert.Contains("name=\"codigo\"", page);
            Assert.DoesNotContain("<b>hola", page);
        }

        [Fact]
        public async Task A_signed_in_player_opens_the_ticket_inside_the_app()
        {
            var browser = await _factory.BrowserAsync(TestApi.Player1);

            var response = await browser.GetAsync("/boleto/abcd2345");

            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            Assert.Equal("/app/jugadas/ABCD-2345", response.Headers.Location!.ToString());
        }

        [Theory]
        [InlineData(" 7kq4-mx2d ", "7KQ4-MX2D")]
        [InlineData("7kq4mx2d", "7KQ4-MX2D")]
        [InlineData("7KQ4 MX2D", "7KQ4-MX2D")]
        [InlineData("7KQ4-MX2", null)]
        [InlineData("7KQ4-MX20", null)]
        [InlineData("7KQ4-MX2D9", null)]
        [InlineData("", null)]
        [InlineData(null, null)]
        public void Codes_are_read_however_people_write_them(string? text, string? code)
        {
            Assert.Equal(code, BetCode.Read(text));
        }

        private async Task<Selection> PickAsync(string code = SelectionCodes.Home) =>
            (await _factory.EventAsync(await _factory.MatchAsync())).Selection(MarketType.Winner, code);

        private static int EventOf(BetDto bet, Selection selection) => bet.Legs.Single(l => l.SelectionId == selection.Id).EventId;

        private async Task<string> ReadAsync(string path) => WebUtility.HtmlDecode(await _factory.CreateClient().GetStringAsync(path));

        private async Task AssertHiddenAsync(string code)
        {
            var response = await _factory.CreateClient().GetAsync($"/boleto/{code}");
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            Assert.Contains("No hay un boleto compartido", WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync()));
        }
    }
}
