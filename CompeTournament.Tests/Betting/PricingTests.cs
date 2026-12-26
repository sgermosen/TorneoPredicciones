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

        [Theory]
        [InlineData(0.045, 0.595, 0.405)]
        [InlineData(0.05, 0.48, 0.27, 0.25)]
        [InlineData(0.16, 0.42, 0.25, 0.15, 0.09, 0.05, 0.03, 0.01)]
        public void RemovingTheMargin_GivesBackTheProbabilityOfTheModel(double margin, params double[] fair)
        {
            var odds = fair.Select(p => MarketMargin.Apply((decimal)p, (decimal)margin, fair.Length)).ToList();

            var recovered = MarketMargin.Remove(odds);

            Assert.InRange(recovered.Sum(), 0.9999m, 1.0001m);
            Assert.All(recovered.Zip(fair), pair => Assert.InRange((double)pair.First, pair.Second - 0.008, pair.Second + 0.008));
        }

        private static ScoreGrid Football(double home, double away)
        {
            return ScoreGrid.Create(
                ScoreModel.Build(ScoreDistribution.Poisson, home, 0),
                ScoreModel.Build(ScoreDistribution.Poisson, away, 0),
                true);
        }
    }
}
