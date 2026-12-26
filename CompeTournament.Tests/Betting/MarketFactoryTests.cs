using System;
using System.Collections.Generic;
using System.Linq;
using CompeTournament.Backend.Betting.Catalog;
using CompeTournament.Backend.Betting.Pricing;
using CompeTournament.Backend.Data.Entities;
using CompeTournament.Shared.Betting;
using CompeTournament.Shared.Sportsbook;
using Xunit;
using Xunit.Abstractions;

namespace CompeTournament.Tests.Betting
{
    public class MarketFactoryTests
    {
        private readonly ITestOutputHelper _output;

        public MarketFactoryTests(ITestOutputHelper output)
        {
            _output = output;
        }

        public static IEnumerable<object[]> Sports => SportProfiles.All.Select(p => new object[] { p.Code });

        [Theory]
        [MemberData(nameof(Sports))]
        public void Every_sport_opens_with_sensible_prices(string code)
        {
            var profile = SportProfiles.Get(code);
            var sportEvent = profile.Format == EventFormat.Field ? Race(10) : Match(1540, 1480);
            Open(sportEvent, profile);

            Assert.NotEmpty(sportEvent.Markets);
            Assert.InRange(sportEvent.Markets.Count(m => m.IsMain), 1, 3);
            foreach (var market in sportEvent.Markets)
            {
                var overround = market.Selections.Sum(s => 1m / s.Odds) / Math.Max(1, market.Type == MarketType.TopFinish ? market.Places : market.Type == MarketType.DoubleChance ? 2 : 1);
                _output.WriteLine($"{market.Name}: " + string.Join("  ", market.Selections.Take(12).Select(s => $"{s.Name} {OddsConverter.Format(s.Odds, OddsFormat.American)}")) + $"  [{overround:0.000}]");
                Assert.All(market.Selections, s => Assert.InRange(s.Odds, OddsConverter.MinOdds, OddsConverter.MaxOdds));
                Assert.InRange(overround, 1.0m, 1.3m);
                Assert.Equal(market.Selections.Count, market.Selections.Select(s => s.Code).Distinct().Count());
            }
        }

        [Fact]
        public void Better_team_is_the_favourite()
        {
            var sportEvent = Match(1650, 1450);
            Open(sportEvent, SportProfiles.Get(SportProfiles.Baseball));

            var winner = sportEvent.Markets.First(m => m.Type == MarketType.Winner && m.Period == MarketPeriod.FullTime);
            Assert.True(Odds(winner, SelectionCodes.Home) < 1.5m);
            Assert.Equal(-1.5m, sportEvent.Markets.First(m => m.Type == MarketType.Handicap && m.IsMain).Line);
        }

        [Fact]
        public void Live_prices_follow_the_score()
        {
            var profile = SportProfiles.Get(SportProfiles.Soccer);
            var sportEvent = Match(1500, 1500);
            Open(sportEvent, profile);
            var result = sportEvent.Markets.First(m => m.Type == MarketType.MatchResult && m.Period == MarketPeriod.FullTime);
            var before = Odds(result, SelectionCodes.Away);

            sportEvent.HomeScore = 0;
            sportEvent.AwayScore = 1;
            sportEvent.Progress = 0.7;
            var changed = new PricingEngine().Price(sportEvent, profile);

            Assert.NotEmpty(changed);
            Assert.True(Odds(result, SelectionCodes.Away) < before / 1.8m);
            Assert.Equal(before, result.Selections.First(s => s.Code == SelectionCodes.Away).PreviousOdds);

            sportEvent.AwayScore = 4;
            sportEvent.Progress = 0.95;
            new PricingEngine().Price(sportEvent, profile);
            Assert.True(PricingEngine.IsDecided(result));
        }

        [Fact]
        public void Heavy_action_moves_the_line()
        {
            var profile = SportProfiles.Get(SportProfiles.Basketball);
            var sportEvent = Match(1500, 1500);
            Open(sportEvent, profile);
            var id = 1;
            foreach (var selection in sportEvent.Markets.SelectMany(m => m.Selections))
            {
                selection.Id = id++;
            }

            var winner = sportEvent.Markets.First(m => m.Type == MarketType.Winner && m.Period == MarketPeriod.FullTime);
            var home = winner.Selections.First(s => s.Code == SelectionCodes.Home);
            var away = winner.Selections.First(s => s.Code == SelectionCodes.Away);
            var before = (home.Odds, away.Odds);

            new PricingEngine().Price(sportEvent, profile, new Dictionary<int, long> { [home.Id] = -9000, [away.Id] = 10000 });

            Assert.True(home.Odds < before.Item1);
            Assert.True(away.Odds > before.Item2);
        }

        private static void Open(SportEvent sportEvent, SportProfile profile)
        {
            sportEvent.Markets = new MarketFactory().Create(sportEvent, profile, PricingEngine.StateOf(sportEvent));
            new PricingEngine().Price(sportEvent, profile);
        }

        private static decimal Odds(Market market, string code) => market.Selections.First(s => s.Code == code).Odds;

        private static SportEvent Match(double home, double away)
        {
            return new SportEvent
            {
                Format = EventFormat.HeadToHead,
                Home = new Competitor { Name = "Local", Rating = home },
                Away = new Competitor { Name = "Visita", Rating = away }
            };
        }

        private static SportEvent Race(int runners)
        {
            return new SportEvent
            {
                Format = EventFormat.Field,
                Entrants = Enumerable.Range(1, runners).Select(n => new EventEntrant
                {
                    Number = n,
                    Competitor = new Competitor { Name = $"Participante {n}", Rating = 1650 - 30 * n }
                }).ToList()
            };
        }
    }
}
