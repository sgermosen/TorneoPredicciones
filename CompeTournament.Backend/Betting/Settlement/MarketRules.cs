namespace CompeTournament.Backend.Betting.Settlement
{
    using CompeTournament.Shared.Betting;
    using CompeTournament.Shared.Sportsbook;
    using System;

    public static class MarketRules
    {
        public const int MaxCorrectScore = 4;

        public static LegOutcome Evaluate(MarketType type, string code, decimal? line, int home, int away)
        {
            var margin = home - away;

            switch (type)
            {
                case MarketType.Winner:
                case MarketType.DrawNoBet:
                    return margin == 0 ? LegOutcome.Void : FromBool(code == (margin > 0 ? SelectionCodes.Home : SelectionCodes.Away));

                case MarketType.MatchResult:
                    return FromBool(code == ResultCode(margin));

                case MarketType.DoubleChance:
                    return FromBool(CoversResult(code, margin));

                case MarketType.Handicap:
                    return Compare(code == SelectionCodes.Home ? margin : -margin, -RequireLine(line));

                case MarketType.Total:
                    return OverUnder(code, home + away, RequireLine(line));

                case MarketType.HomeTotal:
                    return OverUnder(code, home, RequireLine(line));

                case MarketType.AwayTotal:
                    return OverUnder(code, away, RequireLine(line));

                case MarketType.BothScore:
                    return FromBool(code == SelectionCodes.Yes == (home > 0 && away > 0));

                case MarketType.OddEven:
                    return FromBool(code == SelectionCodes.Odd == ((home + away) % 2 != 0));

                case MarketType.CorrectScore:
                    return FromBool(code == SelectionCodes.AnyOther
                        ? home > MaxCorrectScore || away > MaxCorrectScore
                        : code == $"{home}-{away}");

                default:
                    throw new ArgumentException($"El mercado {type} no se liquida con un marcador.", nameof(type));
            }
        }

        private static LegOutcome OverUnder(string code, int total, decimal line)
        {
            return code == SelectionCodes.Over ? Compare(total, line) : Compare(-total, -line);
        }

        private static LegOutcome Compare(decimal value, decimal line)
        {
            var quarter = Math.Abs(line % 0.5m) == 0.25m;
            if (!quarter)
            {
                return value == line ? LegOutcome.Void : FromBool(value > line);
            }

            var low = value.CompareTo(line - 0.25m);
            var high = value.CompareTo(line + 0.25m);

            if (low > 0 && high > 0)
            {
                return LegOutcome.Won;
            }

            if (low < 0 && high < 0)
            {
                return LegOutcome.Lost;
            }

            return high == 0 ? LegOutcome.HalfWon : LegOutcome.HalfLost;
        }

        private static string ResultCode(int margin) =>
            margin > 0 ? SelectionCodes.Home : margin < 0 ? SelectionCodes.Away : SelectionCodes.Draw;

        private static bool CoversResult(string code, int margin)
        {
            switch (code)
            {
                case SelectionCodes.HomeOrDraw:
                    return margin >= 0;
                case SelectionCodes.DrawOrAway:
                    return margin <= 0;
                default:
                    return margin != 0;
            }
        }

        private static decimal RequireLine(decimal? line) =>
            line ?? throw new ArgumentException("El mercado necesita una línea.", nameof(line));

        private static LegOutcome FromBool(bool won) => won ? LegOutcome.Won : LegOutcome.Lost;
    }
}
