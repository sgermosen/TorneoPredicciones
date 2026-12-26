using System.Collections.Generic;
using System.Linq;
using CompeTournament.Backend.Betting.Pricing;
using Xunit;

namespace CompeTournament.Tests.Betting
{
    public class ModelCalibrationTests
    {
        [Fact]
        public void Odds_that_come_true_have_no_gap()
        {
            var calibration = ModelCalibration.Measure(Markets(0.75m, wins: 75, losses: 25));

            Assert.Equal((100, 200), (calibration.Markets, calibration.Selections));
            Assert.Equal(new[] { 0.2, 0.7 }, calibration.Buckets.Select(b => b.From));
            Assert.All(calibration.Buckets, b => Assert.Equal(b.Expected, b.Observed, 9));
            Assert.All(calibration.Buckets, b => Assert.True(b.IsWithinRange));
            Assert.Equal(0, calibration.AverageGap, 9);
            Assert.Equal(0.25, calibration.Skill, 9);
        }

        [Fact]
        public void Favorites_that_fail_too_often_fall_outside_the_range()
        {
            var calibration = ModelCalibration.Measure(Markets(0.90m, wins: 60, losses: 40));

            var favorites = calibration.Buckets.Last();
            Assert.Equal(0.9, favorites.Expected, 9);
            Assert.Equal(0.6, favorites.Observed, 9);
            Assert.Equal(0.8412, favorites.Low, 4);
            Assert.Equal(0.9588, favorites.High, 4);
            Assert.False(favorites.IsWithinRange);
            Assert.Equal(0.3, calibration.AverageGap, 9);
            Assert.True(calibration.Skill < 0.2);
        }

        [Fact]
        public void A_few_results_are_not_enough_to_blame_the_model()
        {
            var calibration = ModelCalibration.Measure(Markets(0.60m, wins: 1, losses: 3));

            Assert.All(calibration.Buckets, b => Assert.True(b.IsWithinRange));
        }

        [Fact]
        public void Without_results_there_is_nothing_to_measure()
        {
            var calibration = ModelCalibration.Measure(new List<ClosedMarket>());

            Assert.Equal((0, 0, 0d, 0d), (calibration.Markets, calibration.Selections, calibration.Skill, calibration.AverageGap));
            Assert.Empty(calibration.Buckets);
        }

        private static List<ClosedMarket> Markets(decimal favorite, int wins, int losses)
        {
            var odds = new[] { 1m / favorite, 1m / (1m - favorite) };
            return Enumerable.Range(0, wins + losses).Select(index => new ClosedMarket(odds, index < wins ? 0 : 1)).ToList();
        }
    }
}
