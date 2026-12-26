using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using CompeTournament.Backend.Data;
using CompeTournament.Backend.Home;
using CompeTournament.Shared.Sportsbook;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CompeTournament.Tests
{
    public class LandingTests : IClassFixture<ApiFactory>
    {
        private static readonly DateTime Noon = new DateTime(2026, 12, 26, 12, 0, 0);

        private readonly ApiFactory _factory;

        public LandingTests(ApiFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Visitors_see_the_public_board()
        {
            var open = await _factory.EventAsync(await _factory.MatchAsync(startsInHours: 2));
            var groupId = await _factory.InScopeAsync(services => Task.FromResult(services.GetRequiredService<ApplicationDbContext>().Groups.First().Id));
            var hidden = await _factory.MatchAsync(groupId: groupId, startsInHours: 1);

            var page = WebUtility.HtmlDecode(await _factory.CreateClient().GetStringAsync("/"));

            Assert.Contains(open.Home.Name, page);
            Assert.Contains($"/app/eventos/{open.Id}\"", page);
            Assert.DoesNotContain($"/app/eventos/{hidden}\"", page);
            Assert.Contains("10,000 fichas", page);
            Assert.DoesNotMatch("(src|href)=\"https?://", page);
        }

        [Theory]
        [InlineData("/Home/Privacy", HttpStatusCode.OK, "Privacidad")]
        [InlineData("/no-existe", HttpStatusCode.NotFound, "Esa página no existe")]
        public async Task Public_pages_only_use_local_files(string path, HttpStatusCode status, string title)
        {
            var response = await _factory.CreateClient().GetAsync(path);
            var page = WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());

            Assert.Equal(status, response.StatusCode);
            Assert.Contains($"<h1>{title}</h1>", page);
            Assert.DoesNotMatch("(src|href)=\"https?://", page);
        }

        [Fact]
        public void The_visitor_goes_first_in_baseball_with_its_codes_and_lines()
        {
            var game = BoardWriter.Write(Game(homeFirst: false), Noon, TimeZoneInfo.Utc);

            Assert.Equal(new[] { "Visita", "Local" }, game.Lines.Select(l => l.Team));
            Assert.Equal(new[] { "121", "122" }, game.Lines.Select(l => l.Code));
            Assert.Equal(new[] { "+120", "−145" }, game.Lines.Select(l => l.Winner));
            Assert.Equal(new[] { "+1½", "−1½" }, game.Lines.Select(l => l.Handicap.Line));
            Assert.Equal(new[] { "Más 8½", "Menos 8½" }, game.Lines.Select(l => l.Total.Line));
        }

        [Fact]
        public void The_home_team_goes_first_where_the_sport_says_so()
        {
            var game = BoardWriter.Write(Game(homeFirst: true), Noon, TimeZoneInfo.Utc);

            Assert.Equal(new[] { "Local", "Visita" }, game.Lines.Select(l => l.Team));
            Assert.Equal("Más 8½", game.Lines[0].Total.Line);
        }

        [Fact]
        public void Sports_with_draws_get_their_own_row()
        {
            var source = Game(homeFirst: true);
            source.MainMarkets[0] = Market(MarketType.MatchResult, null, (SelectionCodes.Home, null, 2.7m), (SelectionCodes.Draw, null, 3.35m), (SelectionCodes.Away, null, 2.55m));

            var game = BoardWriter.Write(source, Noon, TimeZoneInfo.Utc);

            Assert.Equal(new[] { "Local", "Visita", "Empate" }, game.Lines.Select(l => l.Team));
            Assert.Equal(new[] { "+170", "+155", "+235" }, game.Lines.Select(l => l.Winner));
            Assert.Equal("121X", game.Lines[2].Code);
            Assert.Null(game.Lines[2].Total);
        }

        [Fact]
        public void A_closed_market_leaves_the_price_empty()
        {
            var source = Game(homeFirst: false);
            source.MainMarkets[0].Status = MarketStatus.Suspended;

            Assert.All(BoardWriter.Write(source, Noon, TimeZoneInfo.Utc).Lines, line => Assert.Null(line.Winner));
        }

        [Theory]
        [InlineData(7, "Hoy, ")]
        [InlineData(13, "Mañana, ")]
        [InlineData(72, "martes 29, ")]
        public void The_board_says_when_each_game_starts(int hours, string expected)
        {
            var source = Game(homeFirst: false);
            source.StartsAt = Noon.AddHours(hours);

            Assert.StartsWith(expected, BoardWriter.Write(source, Noon, TimeZoneInfo.Utc).When);
        }

        [Fact]
        public void A_live_game_shows_the_clock_and_the_score()
        {
            var source = Game(homeFirst: false);
            source.Status = EventStatus.Live;
            source.Clock = "Alta 6ta";
            source.HomeScore = 3;

            var game = BoardWriter.Write(source, Noon, TimeZoneInfo.Utc);

            Assert.True(game.Live);
            Assert.Equal("Alta 6ta", game.When);
            Assert.Equal(new int?[] { 0, 3 }, game.Lines.Select(l => l.Score));
        }

        private static EventSummaryDto Game(bool homeFirst)
        {
            return new EventSummaryDto
            {
                Id = 10,
                Name = "Visita vs Local",
                Competition = "Liga",
                HomeFirst = homeFirst,
                StartsAt = Noon.AddHours(3),
                Home = new CompetitorDto { Name = "Local", ShortName = "LOC", Color = "#F2C200" },
                Away = new CompetitorDto { Name = "Visita", ShortName = "VIS", Color = "azul" },
                MainMarkets = new List<MarketDto>
                {
                    Market(MarketType.Winner, null, (SelectionCodes.Home, null, 1.689655m), (SelectionCodes.Away, null, 2.2m)),
                    Market(MarketType.Handicap, -1.5m, (SelectionCodes.Home, -1.5m, 2.25m), (SelectionCodes.Away, 1.5m, 1.666667m)),
                    Market(MarketType.Total, 8.5m, (SelectionCodes.Over, 8.5m, 1.869565m), (SelectionCodes.Under, 8.5m, 1.952381m))
                }
            };
        }

        private static MarketDto Market(MarketType type, decimal? line, params (string Code, decimal? Line, decimal Odds)[] selections)
        {
            return new MarketDto
            {
                Type = type,
                Line = line,
                Selections = selections.Select(s => new SelectionDto { Code = s.Code, Line = s.Line, Odds = s.Odds, Active = true }).ToList()
            };
        }
    }
}
