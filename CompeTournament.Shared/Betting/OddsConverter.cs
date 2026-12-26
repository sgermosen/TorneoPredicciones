namespace CompeTournament.Shared.Betting
{
    using System;
    using System.Globalization;

    public static class OddsConverter
    {
        public const decimal MinOdds = 1.01m;
        public const decimal MaxOdds = 1001m;

        private const int Precision = 6;
        private const int MaxDenominator = 20;
        private const decimal FractionTolerance = 0.004m;

        public static int ToAmerican(decimal odds)
        {
            EnsureValid(odds);

            var profit = odds - 1m;
            var american = odds >= 2m ? profit * 100m : -100m / profit;
            return (int)Math.Round(american, MidpointRounding.AwayFromZero);
        }

        public static decimal FromAmerican(int american)
        {
            if (american > -100 && american < 100)
            {
                throw new ArgumentOutOfRangeException(nameof(american), "Una cuota americana va de -100 hacia abajo o de +100 hacia arriba.");
            }

            var profit = american > 0 ? american / 100m : 100m / -american;
            return Math.Round(1m + profit, Precision, MidpointRounding.AwayFromZero);
        }

        public static decimal FromFraction(int numerator, int denominator)
        {
            if (numerator <= 0 || denominator <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(numerator), "La fracción debe ser positiva.");
            }

            return Math.Round(1m + (decimal)numerator / denominator, Precision, MidpointRounding.AwayFromZero);
        }

        public static (int Numerator, int Denominator) ToFraction(decimal odds)
        {
            EnsureValid(odds);

            var profit = odds - 1m;
            var best = (Numerator: 1, Denominator: 1);
            var bestError = decimal.MaxValue;

            for (var denominator = 1; denominator <= MaxDenominator; denominator++)
            {
                var numerator = (int)Math.Round(profit * denominator, MidpointRounding.AwayFromZero);
                if (numerator == 0)
                {
                    continue;
                }

                var error = Math.Abs((decimal)numerator / denominator - profit) / profit;
                if (error < bestError)
                {
                    best = (numerator, denominator);
                    bestError = error;
                }

                if (bestError <= FractionTolerance)
                {
                    return best;
                }
            }

            if (profit < 1m)
            {
                var denominator = (int)Math.Round(1m / profit, MidpointRounding.AwayFromZero);
                if (Math.Abs(1m / denominator - profit) / profit < bestError)
                {
                    return (1, denominator);
                }
            }

            return best;
        }

        public static decimal ImpliedProbability(decimal odds)
        {
            EnsureValid(odds);
            return 1m / odds;
        }

        public static string Format(decimal odds, OddsFormat format)
        {
            switch (format)
            {
                case OddsFormat.Decimal:
                    return odds.ToString(odds < 10m ? "0.00" : "0.0", CultureInfo.InvariantCulture);
                case OddsFormat.Fractional:
                    var (numerator, denominator) = ToFraction(odds);
                    return $"{numerator}/{denominator}";
                default:
                    var american = ToAmerican(odds);
                    return american > 0 ? $"+{american}" : american.ToString(CultureInfo.InvariantCulture);
            }
        }

        public static decimal SnapToLadder(decimal odds)
        {
            var american = ToAmerican(Math.Clamp(odds, MinOdds, MaxOdds));
            var size = Math.Abs(american);
            var step = size <= 300 ? 5 : size <= 500 ? 10 : size <= 1000 ? 25 : size <= 2000 ? 50 : size <= 10000 ? 100 : 1000;
            var snapped = (int)Math.Round((decimal)size / step, MidpointRounding.AwayFromZero) * step;
            return FromAmerican(american < 0 ? -snapped : snapped);
        }

        private static void EnsureValid(decimal odds)
        {
            if (odds <= 1m)
            {
                throw new ArgumentOutOfRangeException(nameof(odds), "La cuota decimal debe ser mayor que 1.");
            }
        }
    }
}
