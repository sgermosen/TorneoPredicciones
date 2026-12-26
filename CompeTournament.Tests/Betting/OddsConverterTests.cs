using System;
using CompeTournament.Shared.Betting;
using Xunit;

namespace CompeTournament.Tests.Betting
{
    public class OddsConverterTests
    {
        [Theory]
        [InlineData(1.9091, -110)]
        [InlineData(2.0, 100)]
        [InlineData(2.5, 150)]
        [InlineData(1.5, -200)]
        [InlineData(11.0, 1000)]
        [InlineData(1.2, -500)]
        public void ToAmerican_MatchesKnownPrices(double odds, int expected)
        {
            Assert.Equal(expected, OddsConverter.ToAmerican((decimal)odds));
        }

        [Theory]
        [InlineData(-110, 1.909091)]
        [InlineData(150, 2.5)]
        [InlineData(-200, 1.5)]
        [InlineData(100, 2.0)]
        [InlineData(-100, 2.0)]
        public void FromAmerican_MatchesKnownPrices(int american, double expected)
        {
            Assert.Equal((decimal)expected, OddsConverter.FromAmerican(american));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(99)]
        [InlineData(-99)]
        public void FromAmerican_RejectsImpossiblePrices(int american)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => OddsConverter.FromAmerican(american));
        }

        [Theory]
        [InlineData(2.5, 3, 2)]
        [InlineData(1.9091, 10, 11)]
        [InlineData(1.5, 1, 2)]
        [InlineData(3.25, 9, 4)]
        [InlineData(1.4, 2, 5)]
        [InlineData(1.3333, 1, 3)]
        [InlineData(21.0, 20, 1)]
        [InlineData(1.01, 1, 100)]
        public void ToFraction_MatchesKnownPrices(double odds, int numerator, int denominator)
        {
            Assert.Equal((numerator, denominator), OddsConverter.ToFraction((decimal)odds));
        }

        [Theory]
        [InlineData(1.9091, OddsFormat.American, "-110")]
        [InlineData(2.5, OddsFormat.American, "+150")]
        [InlineData(2.5, OddsFormat.Decimal, "2.50")]
        [InlineData(12.0, OddsFormat.Decimal, "12.0")]
        [InlineData(2.5, OddsFormat.Fractional, "3/2")]
        public void Format_WritesEachStyle(double odds, OddsFormat format, string expected)
        {
            Assert.Equal(expected, OddsConverter.Format((decimal)odds, format));
        }

        [Fact]
        public void SnapToLadder_KeepsPricesOnAmericanSteps()
        {
            for (var odds = 1.01m; odds < 200m; odds += 0.037m)
            {
                var american = OddsConverter.ToAmerican(OddsConverter.SnapToLadder(odds));
                Assert.Equal(0, american % 5);
            }
        }

        [Fact]
        public void ImpliedProbability_OfStandardLine_IncludesTheMargin()
        {
            var side = OddsConverter.ImpliedProbability(OddsConverter.FromAmerican(-110));
            Assert.InRange(side * 2, 1.047m, 1.048m);
        }
    }
}
