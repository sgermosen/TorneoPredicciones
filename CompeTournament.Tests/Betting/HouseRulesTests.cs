using System.Linq;
using System.Text.RegularExpressions;
using CompeTournament.Backend.Betting.Bets;
using CompeTournament.Backend.Betting.Catalog;
using CompeTournament.Backend.Betting.Settlement;
using CompeTournament.Backend.Data.Entities;
using CompeTournament.Shared.Betting;
using CompeTournament.Shared.Sportsbook;
using Microsoft.Extensions.Options;
using Xunit;

namespace CompeTournament.Tests.Betting
{
    public class HouseRulesTests
    {
        private readonly HouseRules _rules = new HouseRules(Options.Create(new BettingOptions { CancelMinutes = 7, MaxStake = 12000 }));

        [Fact]
        public void General_rules_use_the_limits_of_the_house()
        {
            var rules = _rules.General().Rules;
            Assert.Contains("Tienes 7 minutos", rules.Single(r => r.Title == "Cancelar una jugada").Text);
            Assert.Contains("entre 10 y 12,000 fichas", rules.Single(r => r.Title == "Mínimos y máximos").Text);
        }

        [Fact]
        public void Every_sport_has_its_own_rules()
        {
            Assert.Null(_rules.ForSport("lottery"));
            Assert.All(SportProfiles.All, profile =>
            {
                var rules = _rules.ForSport(profile.Code).Rules;
                Assert.True(rules.Count >= 2, profile.Code);
                Assert.All(rules, r => Assert.False(string.IsNullOrWhiteSpace(r.Text), $"{profile.Code}: {r.Title}"));
                Assert.Equal(rules.Count, rules.Select(r => r.Title).Distinct().Count());
            });
        }

        [Fact]
        public void Example_of_an_unfinished_game_is_paid_as_written()
        {
            var games = SportProfiles.All.Where(p => p.Periods > 0).ToList();
            Assert.Equal(6, games.Count);
            Assert.All(games, profile =>
            {
                var example = Regex.Match(Unfinished(profile), @"con (\d+) \w+, un «más de (\d+)½» se paga y un «más de (\d+)½» se devuelve");
                Assert.True(example.Success, profile.Code);
                Assert.Equal(LegStatus.Won, Over(profile, Number(example.Groups[1]), 0, Number(example.Groups[2]) + 0.5m));
                Assert.Equal(LegStatus.Void, Over(profile, Number(example.Groups[1]), 0, Number(example.Groups[3]) + 0.5m));
            });
        }

        [Fact]
        public void Example_of_a_retirement_is_paid_as_written()
        {
            var games = SportProfiles.All.Where(p => p.Family == SportFamily.Sets).ToList();
            Assert.Equal(5, games.Count);
            Assert.All(games, profile =>
            {
                var example = Regex.Match(Unfinished(profile), @"con (\d) a (\d), un «más de (\d)½» se paga y el ganador se devuelve");
                Assert.True(example.Success, profile.Code);
                var (home, away) = (Number(example.Groups[1]), Number(example.Groups[2]));
                Assert.Equal(LegStatus.Won, Over(profile, home, away, Number(example.Groups[3]) + 0.5m));
                Assert.Equal(LegStatus.Void, UnfinishedGame.Evaluate(profile, MarketType.Winner, SelectionCodes.Home, null, home, away).Status);
            });
        }

        [Theory]
        [InlineData(SportProfiles.Baseball, MarketType.Winner)]
        [InlineData(SportProfiles.Baseball, MarketType.Total)]
        [InlineData("softball", MarketType.Winner)]
        [InlineData("softball", MarketType.Handicap)]
        [InlineData(SportProfiles.Basketball, MarketType.Winner)]
        [InlineData("hockey", MarketType.Total)]
        public void Periods_in_the_text_are_the_ones_that_make_it_official(string sport, MarketType type)
        {
            var profile = SportProfiles.Get(sport);
            var numbers = Regex.Matches(Unfinished(profile).Split("Si no se llega")[0], @"\d+").Select(m => int.Parse(m.Value)).ToList();
            var needed = type == MarketType.Winner ? numbers[0] : numbers[^1];

            Assert.True(IsOfficial(profile, type, needed));
            Assert.False(IsOfficial(profile, type, needed - 1));
        }

        [Fact]
        public void Tables_show_what_is_really_paid()
        {
            var race = _rules.ForSport(SportProfiles.HorseRacing);
            Assert.Empty(race.Teasers);
            Assert.All(race.Deductions, d => Assert.Equal(d.Percent, Scratches.Percent(d.MaxOdds)));
            Assert.Equal(0, Scratches.Percent(race.Deductions[^1].MaxOdds + 0.01m));

            var football = _rules.ForSport("american_football");
            Assert.Empty(football.Deductions);
            Assert.Equal(new[] { 6m, 6.5m, 7m }, football.Teasers.Select(t => t.Points));
            Assert.All(football.Teasers, t => Assert.All(t.Odds, o => Assert.Equal(TeaserTable.Odds(t.Points, o.Key), o.Value)));
        }

        private string Unfinished(SportProfile profile) => _rules.ForSport(profile.Code).Rules.Single(r => r.Title == "Si no se termina").Text;

        private static int Number(Capture part) => int.Parse(part.Value);

        private static LegStatus Over(SportProfile profile, int home, int away, decimal line) =>
            UnfinishedGame.Evaluate(profile, MarketType.Total, SelectionCodes.Over, line, home, away).Status;

        private static bool IsOfficial(SportProfile profile, MarketType type, int periods)
        {
            var sportEvent = new SportEvent { PeriodsPlayed = periods, Competition = new Competition { Sport = new Sport { Code = profile.Code } } };
            return MarketGrader.IsOfficial(sportEvent, new Market { Type = type });
        }
    }
}
