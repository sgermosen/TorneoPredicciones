using CompeTournament.Backend.Betting.Settlement;
using CompeTournament.Shared.Betting;
using CompeTournament.Shared.Sportsbook;
using Xunit;

namespace CompeTournament.Tests.Betting
{
    public class MarketRulesTests
    {
        [Theory]
        [InlineData(MarketType.Winner, "HOME", 3, 2, LegStatus.Won)]
        [InlineData(MarketType.Winner, "AWAY", 3, 2, LegStatus.Lost)]
        [InlineData(MarketType.Winner, "HOME", 2, 2, LegStatus.Void)]
        [InlineData(MarketType.MatchResult, "DRAW", 1, 1, LegStatus.Won)]
        [InlineData(MarketType.MatchResult, "HOME", 1, 1, LegStatus.Lost)]
        [InlineData(MarketType.DoubleChance, "HOME_DRAW", 1, 1, LegStatus.Won)]
        [InlineData(MarketType.DoubleChance, "HOME_AWAY", 1, 1, LegStatus.Lost)]
        [InlineData(MarketType.DoubleChance, "DRAW_AWAY", 0, 1, LegStatus.Won)]
        [InlineData(MarketType.DrawNoBet, "AWAY", 0, 0, LegStatus.Void)]
        [InlineData(MarketType.BothScore, "YES", 2, 1, LegStatus.Won)]
        [InlineData(MarketType.BothScore, "NO", 2, 0, LegStatus.Won)]
        [InlineData(MarketType.BothScore, "YES", 0, 0, LegStatus.Lost)]
        [InlineData(MarketType.OddEven, "ODD", 2, 1, LegStatus.Won)]
        [InlineData(MarketType.OddEven, "EVEN", 0, 0, LegStatus.Won)]
        [InlineData(MarketType.CorrectScore, "2-1", 2, 1, LegStatus.Won)]
        [InlineData(MarketType.CorrectScore, "1-2", 2, 1, LegStatus.Lost)]
        public void Evaluate_WithoutLine(MarketType type, string code, int home, int away, LegStatus expected)
        {
            Assert.Equal(expected, MarketRules.Evaluate(type, code, null, home, away).Status);
        }

        [Theory]
        [InlineData("HOME", -1.5, 5, 3, LegStatus.Won)]
        [InlineData("HOME", -1.5, 4, 3, LegStatus.Lost)]
        [InlineData("AWAY", 1.5, 4, 3, LegStatus.Won)]
        [InlineData("HOME", -3, 27, 24, LegStatus.Void)]
        [InlineData("AWAY", 3, 27, 24, LegStatus.Void)]
        [InlineData("HOME", -0.75, 1, 0, LegStatus.HalfWon)]
        [InlineData("AWAY", 0.75, 1, 0, LegStatus.HalfLost)]
        [InlineData("HOME", -0.25, 1, 1, LegStatus.HalfLost)]
        [InlineData("AWAY", 0.25, 1, 1, LegStatus.HalfWon)]
        [InlineData("HOME", -0.75, 2, 0, LegStatus.Won)]
        [InlineData("HOME", -0.75, 0, 0, LegStatus.Lost)]
        public void Evaluate_Handicap(string code, double line, int home, int away, LegStatus expected)
        {
            Assert.Equal(expected, MarketRules.Evaluate(MarketType.Handicap, code, (decimal)line, home, away).Status);
        }

        [Theory]
        [InlineData("OVER", 8.5, 5, 4, LegStatus.Won)]
        [InlineData("UNDER", 8.5, 5, 4, LegStatus.Lost)]
        [InlineData("OVER", 9, 5, 4, LegStatus.Void)]
        [InlineData("UNDER", 9, 5, 4, LegStatus.Void)]
        [InlineData("OVER", 2.25, 1, 1, LegStatus.HalfLost)]
        [InlineData("UNDER", 2.25, 1, 1, LegStatus.HalfWon)]
        [InlineData("OVER", 2.75, 2, 1, LegStatus.HalfWon)]
        [InlineData("UNDER", 2.75, 2, 1, LegStatus.HalfLost)]
        public void Evaluate_Total(string code, double line, int home, int away, LegStatus expected)
        {
            Assert.Equal(expected, MarketRules.Evaluate(MarketType.Total, code, (decimal)line, home, away).Status);
        }

        [Fact]
        public void Evaluate_TeamTotals_OnlyCountTheirOwnSide()
        {
            Assert.Equal(LegStatus.Won, MarketRules.Evaluate(MarketType.HomeTotal, SelectionCodes.Over, 4.5m, 5, 0).Status);
            Assert.Equal(LegStatus.Won, MarketRules.Evaluate(MarketType.AwayTotal, SelectionCodes.Under, 4.5m, 5, 0).Status);
        }

        [Fact]
        public void OppositeSides_NeverWinTogether()
        {
            for (var home = 0; home < 6; home++)
            {
                for (var away = 0; away < 6; away++)
                {
                    for (var line = -2.5m; line <= 2.5m; line += 0.25m)
                    {
                        var first = MarketRules.Evaluate(MarketType.Handicap, SelectionCodes.Home, line, home, away);
                        var second = MarketRules.Evaluate(MarketType.Handicap, SelectionCodes.Away, -line, home, away);
                        Assert.Equal(2m, first.Multiplier(2m) + second.Multiplier(2m));
                    }
                }
            }
        }
    }
}
