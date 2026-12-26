using System;
using System.Collections.Generic;
using System.Linq;
using CompeTournament.Backend.Betting.Pricing;
using CompeTournament.Backend.Betting.Settlement;
using CompeTournament.Shared.Betting;
using CompeTournament.Shared.Sportsbook;
using Xunit;

namespace CompeTournament.Tests.Betting
{
    public class PricingTests
    {
        [Theory]
        [InlineData(ScoreDistribution.Poisson, 1.45, 0)]
        [InlineData(ScoreDistribution.NegativeBinomial, 4.6, 4)]
        [InlineData(ScoreDistribution.Normal, 112, 11)]
        public void ScoreModel_KeepsTheRequestedMean(ScoreDistribution distribution, double mean, double dispersion)
        {
            var values = ScoreModel.Build(distribution, mean, dispersion);

            Assert.InRange(values.Sum(), 0.999999, 1.000001);
            Assert.InRange(values.Select((p, i) => p * i).Sum(), mean * 0.995, mean * 1.005);
        }

        [Fact]
        public void FairOdds_OfOppositeSides_AddUpToOne()
        {
            var grid = Football(1.6, 1.1);
            var home = grid.FairOdds((h, a) => MarketRules.Evaluate(MarketType.MatchResult, SelectionCodes.Home, null, h, a));
            var draw = grid.FairOdds((h, a) => MarketRules.Evaluate(MarketType.MatchResult, SelectionCodes.Draw, null, h, a));
            var away = grid.FairOdds((h, a) => MarketRules.Evaluate(MarketType.MatchResult, SelectionCodes.Away, null, h, a));

            Assert.InRange(1 / home + 1 / draw + 1 / away, 0.9999m, 1.0001m);
            Assert.True(home < away);
        }

        [Fact]
        public void FairOdds_WithPush_IgnoresTheReturnedStake()
        {
            var grid = Football(1.4, 1.4);
            var home = grid.FairOdds((h, a) => MarketRules.Evaluate(MarketType.DrawNoBet, SelectionCodes.Home, null, h, a));
            Assert.InRange(home, 1.999m, 2.001m);
        }

        [Fact]
        public void Grid_WithoutDraws_NeverTies()
        {
            var runs = ScoreModel.Build(ScoreDistribution.NegativeBinomial, 4.5, 4);
            var grid = ScoreGrid.Create(runs, runs, false);

            Assert.Equal(0, grid.Probability((h, a) => h == a));
            Assert.InRange(grid.Probability((h, a) => true), 0.99999, 1.00001);
            Assert.InRange(grid.Probability((h, a) => h > a), 0.4999, 0.5001);
        }

        [Fact]
        public void Grid_WithCurrentScore_StartsFromIt()
        {
            var rest = ScoreModel.Build(ScoreDistribution.Poisson, 0.3, 0);
            var grid = ScoreGrid.Create(rest, rest, true, 2, 0);

            Assert.True(grid.Probability((h, a) => h > a) > 0.95);
            Assert.Equal(0, grid.Probability((h, a) => h < 2));
        }

        [Fact]
        public void LowScoreCorrelation_RaisesDrawsAndKeepsTheTotalProbability()
        {
            var home = ScoreModel.Build(ScoreDistribution.Poisson, 1.4, 0);
            var away = ScoreModel.Build(ScoreDistribution.Poisson, 1.1, 0);
            var plain = ScoreGrid.Create(home, away, true);
            var adjusted = ScoreGrid.Create(home, away, true, lowScoreCorrelation: -0.1);

            Assert.True(adjusted.Probability((h, a) => h == a) > plain.Probability((h, a) => h == a));
            Assert.InRange(adjusted.Probability((h, a) => true), 0.99999, 1.00001);
        }

        [Fact]
        public void Margin_PutsTheHouseAdvantageInEveryMarket()
        {
            var twoWay = new[] { MarketMargin.Apply(0.5m, 0.045m, 2), MarketMargin.Apply(0.5m, 0.045m, 2) };
            Assert.All(twoWay, o => Assert.Equal(OddsConverter.FromAmerican(-110), o));
            Assert.InRange(MarketMargin.TheoreticalHold(twoWay), 0.045m, 0.046m);

            var threeWay = new[] { 0.45m, 0.28m, 0.27m }.Select(p => MarketMargin.Apply(p, 0.06m, 3)).ToList();
            Assert.InRange(MarketMargin.Overround(threeWay), 1.03m, 1.09m);
        }

        [Fact]
        public void RemovingTheMargin_ReturnsProbabilitiesThatAddUpToOne()
        {
            var odds = new List<decimal> { 1.25m, 6.0m, 13.0m };

            var proportional = MarketMargin.FairProbabilities(odds);
            var power = MarketMargin.FairProbabilitiesByPower(odds);

            Assert.InRange(proportional.Sum(), 0.9999m, 1.0001m);
            Assert.InRange(power.Sum(), 0.9999m, 1.0001m);
            Assert.True(power[0] > proportional[0]);
            Assert.True(power[2] < proportional[2]);
        }

        [Fact]
        public void CashOut_FollowsTheCurrentPrice()
        {
            var better = CashOut.Value(100, new[] { 1 }, new[] { Leg(3m, 1.5m) }, 5m, 100000);
            var worse = CashOut.Value(100, new[] { 1 }, new[] { Leg(3m, 6m) }, 5m, 100000);

            Assert.Equal(190, better);
            Assert.Equal(47, worse);
        }

        [Fact]
        public void CashOut_IsNotAvailableWithASuspendedLeg()
        {
            var suspended = new CashOutLeg { PlacedOdds = 2m, CurrentOdds = null, Outcome = LegOutcome.Open };
            Assert.Null(CashOut.Value(100, new[] { 2 }, new[] { Leg(2m, 2m), suspended }, 5m, 100000));
        }

        [Fact]
        public void CashOut_CountsTheLegsAlreadyDecided()
        {
            var won = new CashOutLeg { PlacedOdds = 2m, Outcome = LegOutcome.Won };
            var lost = new CashOutLeg { PlacedOdds = 2m, Outcome = LegOutcome.Lost };

            Assert.Equal(200, CashOut.Value(100, new[] { 2 }, new[] { won, Leg(2m, 2m) }, 0m, 100000));
            Assert.Equal(0, CashOut.Value(100, new[] { 2 }, new[] { lost, Leg(2m, 2m) }, 0m, 100000));
            Assert.Equal(150, CashOut.Value(100, new[] { 2 }, new[] { won, Leg(2m, 2m) }, 0m, 150));
        }

        private static ScoreGrid Football(double home, double away)
        {
            return ScoreGrid.Create(
                ScoreModel.Build(ScoreDistribution.Poisson, home, 0),
                ScoreModel.Build(ScoreDistribution.Poisson, away, 0),
                true);
        }

        private static CashOutLeg Leg(decimal placed, decimal current)
        {
            return new CashOutLeg { PlacedOdds = placed, CurrentOdds = current, Outcome = LegOutcome.Open };
        }
    }
}
