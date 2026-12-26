using System;
using System.Linq;
using CompeTournament.Shared.Betting;
using Xunit;

namespace CompeTournament.Tests.Betting
{
    public class BetCalculatorTests
    {
        [Theory]
        [InlineData("trixie", 4)]
        [InlineData("patent", 7)]
        [InlineData("yankee", 11)]
        [InlineData("lucky15", 15)]
        [InlineData("canadian", 26)]
        [InlineData("lucky31", 31)]
        [InlineData("heinz", 57)]
        [InlineData("lucky63", 63)]
        [InlineData("superheinz", 120)]
        [InlineData("goliath", 247)]
        public void NamedSystems_HaveTheirStandardNumberOfLines(string code, int lines)
        {
            Assert.Equal(lines, SystemBets.Named.Single(s => s.Code == code).Lines);
        }

        [Fact]
        public void TotalMultiplier_ForAParlay_IsTheProduct()
        {
            var total = BetCalculator.TotalMultiplier(new[] { 2m, 3m, 1.5m }, Array.Empty<decimal>(), new[] { 3 });
            Assert.Equal(9m, total);
        }

        [Fact]
        public void TotalMultiplier_ForASystem_AddsEveryCombination()
        {
            var total = BetCalculator.TotalMultiplier(new[] { 2m, 3m, 4m }, Array.Empty<decimal>(), new[] { 2 });
            Assert.Equal(26m, total);
            Assert.Equal(260, BetCalculator.Payout(10, total));
        }

        [Fact]
        public void TotalMultiplier_WithALostLeg_OnlyPaysTheCombinationsWithoutIt()
        {
            var total = BetCalculator.TotalMultiplier(new[] { 2m, 0m, 4m }, Array.Empty<decimal>(), new[] { 2, 3 });
            Assert.Equal(8m, total);
        }

        [Fact]
        public void TotalMultiplier_WithBankers_PutsThemInEveryCombination()
        {
            var total = BetCalculator.TotalMultiplier(new[] { 2m, 3m, 4m }, new[] { 1.5m }, new[] { 3 });
            Assert.Equal(1.5m * 26m, total);
            Assert.Equal(3, BetCalculator.CountLines(4, 1, new[] { 3 }));
            Assert.Equal(0m, BetCalculator.TotalMultiplier(new[] { 2m, 3m, 4m }, new[] { 0m }, new[] { 3 }));
        }

        [Theory]
        [InlineData(LegStatus.Won, 2.0)]
        [InlineData(LegStatus.Lost, 0.0)]
        [InlineData(LegStatus.Void, 1.0)]
        [InlineData(LegStatus.HalfWon, 1.5)]
        [InlineData(LegStatus.HalfLost, 0.5)]
        public void Multiplier_DependsOnTheOutcome(LegStatus status, double expected)
        {
            Assert.Equal((decimal)expected, new LegOutcome(status, 1m).Multiplier(2m));
        }

        [Fact]
        public void DeadHeat_ReducesTheStakeInsteadOfTheOdds()
        {
            var outcome = LegOutcome.DeadHeat(1, 2);
            Assert.Equal(LegStatus.DeadHeat, outcome.Status);
            Assert.Equal(5m, outcome.Multiplier(10m));
            Assert.Equal(LegStatus.Won, LegOutcome.DeadHeat(2, 2).Status);
        }

        [Theory]
        [InlineData(10, 1.9091, 19)]
        [InlineData(100, 1.9091, 190)]
        [InlineData(110, 1.9091, 210)]
        [InlineData(10, 0, 0)]
        public void Payout_RoundsDownToWholeChips(int stake, double multiplier, long expected)
        {
            Assert.Equal(expected, BetCalculator.Payout(stake, (decimal)multiplier));
        }

        [Fact]
        public void ApplyBoost_OnlyIncreasesTheProfit()
        {
            Assert.Equal(3.5m, BetCalculator.ApplyBoost(3m, 25m));
        }

        [Theory]
        [InlineData(1, new[] { 1 }, "Directa")]
        [InlineData(3, new[] { 3 }, "Combinada de 3")]
        [InlineData(3, new[] { 2, 3 }, "Trixie")]
        [InlineData(4, new[] { 2 }, "Sistema 2/4")]
        [InlineData(4, new[] { 3, 2 }, "Sistema 2,3/4")]
        public void Describe_NamesTheTicket(int legs, int[] folds, string expected)
        {
            Assert.Equal(expected, SystemBets.Describe(legs, folds));
        }
    }
}
