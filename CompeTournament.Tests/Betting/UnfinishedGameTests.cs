using CompeTournament.Backend.Betting.Catalog;
using CompeTournament.Backend.Betting.Settlement;
using CompeTournament.Shared.Betting;
using CompeTournament.Shared.Sportsbook;
using Xunit;

namespace CompeTournament.Tests.Betting
{
    public class UnfinishedGameTests
    {
        [Theory]
        [InlineData(MarketType.Total, "OVER", 8.5, 6, 3, LegStatus.Won)]
        [InlineData(MarketType.Total, "UNDER", 8.5, 6, 3, LegStatus.Lost)]
        [InlineData(MarketType.Total, "OVER", 9.0, 6, 3, LegStatus.Void)]
        [InlineData(MarketType.Total, "UNDER", 9.5, 6, 3, LegStatus.Void)]
        [InlineData(MarketType.HomeTotal, "OVER", 5.5, 6, 3, LegStatus.Won)]
        [InlineData(MarketType.AwayTotal, "OVER", 5.5, 6, 3, LegStatus.Void)]
        [InlineData(MarketType.Winner, "HOME", null, 12, 0, LegStatus.Void)]
        [InlineData(MarketType.Handicap, "HOME", -1.5, 12, 0, LegStatus.Void)]
        [InlineData(MarketType.OddEven, "ODD", null, 6, 3, LegStatus.Void)]
        public void Baseball_pays_only_what_could_not_change(MarketType type, string code, double? line, int home, int away, LegStatus expected)
        {
            Assert.Equal(expected, Evaluate(SportProfiles.Baseball, type, code, line, home, away));
        }

        [Theory]
        [InlineData(MarketType.BothScore, "YES", null, 1, 1, LegStatus.Won)]
        [InlineData(MarketType.BothScore, "NO", null, 1, 1, LegStatus.Lost)]
        [InlineData(MarketType.BothScore, "NO", null, 2, 0, LegStatus.Void)]
        [InlineData(MarketType.CorrectScore, "0-0", null, 1, 0, LegStatus.Lost)]
        [InlineData(MarketType.CorrectScore, "2-1", null, 1, 0, LegStatus.Void)]
        [InlineData(MarketType.CorrectScore, "OTHER", null, 5, 0, LegStatus.Won)]
        [InlineData(MarketType.MatchResult, "HOME", null, 3, 0, LegStatus.Void)]
        [InlineData(MarketType.Total, "OVER", 2.75, 3, 0, LegStatus.Void)]
        [InlineData(MarketType.Total, "OVER", 2.75, 3, 1, LegStatus.Won)]
        public void Football_pays_only_what_could_not_change(MarketType type, string code, double? line, int home, int away, LegStatus expected)
        {
            Assert.Equal(expected, Evaluate(SportProfiles.Soccer, type, code, line, home, away));
        }

        [Theory]
        [InlineData(MarketType.Winner, "HOME", null, 1, 0, LegStatus.Void)]
        [InlineData(MarketType.Total, "OVER", 2.5, 1, 1, LegStatus.Won)]
        [InlineData(MarketType.Total, "UNDER", 2.5, 1, 1, LegStatus.Lost)]
        [InlineData(MarketType.Total, "OVER", 2.5, 1, 0, LegStatus.Void)]
        [InlineData(MarketType.Handicap, "AWAY", -1.5, 1, 0, LegStatus.Lost)]
        [InlineData(MarketType.Handicap, "HOME", 1.5, 1, 0, LegStatus.Won)]
        [InlineData(MarketType.Handicap, "HOME", -1.5, 1, 0, LegStatus.Void)]
        [InlineData(MarketType.CorrectScore, "0-2", null, 1, 0, LegStatus.Lost)]
        [InlineData(MarketType.CorrectScore, "2-0", null, 1, 0, LegStatus.Void)]
        [InlineData(MarketType.CorrectScore, "2-0", null, 0, 0, LegStatus.Void)]
        public void Tennis_retirement_pays_only_what_could_not_change(MarketType type, string code, double? line, int home, int away, LegStatus expected)
        {
            Assert.Equal(expected, Evaluate("tennis", type, code, line, home, away));
        }

        private static LegStatus Evaluate(string sport, MarketType type, string code, double? line, int home, int away) =>
            UnfinishedGame.Evaluate(SportProfiles.Get(sport), type, code, (decimal?)line, home, away).Status;
    }
}
