namespace CompeTournament.Shared.Betting
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public static class BetCalculator
    {
        public static int Combinations(int total, int size)
        {
            if (size < 0 || size > total)
            {
                return 0;
            }

            var result = 1L;
            for (var i = 1; i <= size; i++)
            {
                result = result * (total - size + i) / i;
            }

            return (int)result;
        }

        public static int CountLines(int legs, int bankers, IEnumerable<int> folds)
        {
            var free = legs - bankers;
            return folds.Distinct().Sum(fold => Combinations(free, fold - bankers));
        }

        public static decimal TotalMultiplier(IReadOnlyCollection<decimal> multipliers, IReadOnlyCollection<decimal> bankers, IEnumerable<int> folds)
        {
            var sums = new decimal[multipliers.Count + 1];
            sums[0] = 1m;
            var used = 0;
            foreach (var multiplier in multipliers)
            {
                used++;
                for (var size = used; size >= 1; size--)
                {
                    sums[size] += sums[size - 1] * multiplier;
                }
            }

            var fixedPart = bankers.Aggregate(1m, (product, multiplier) => product * multiplier);
            var total = folds.Distinct()
                .Select(fold => fold - bankers.Count)
                .Where(size => size >= 0 && size <= multipliers.Count)
                .Sum(size => sums[size]);

            return total * fixedPart;
        }

        public static int ReverseChains(int legs) => legs * (legs - 1);

        public static decimal? ConditionalReturn(IReadOnlyList<(LegOutcome Outcome, decimal Odds)> chain, bool continueOnTie)
        {
            var units = 1m;
            foreach (var (outcome, odds) in chain)
            {
                if (outcome.Status == LegStatus.Open)
                {
                    return null;
                }

                units += outcome.Multiplier(odds) - 1m;
                var advances = outcome.Status == LegStatus.Won
                    || outcome.Status == LegStatus.HalfWon
                    || (outcome.Status == LegStatus.Void && continueOnTie);
                if (!advances)
                {
                    return units;
                }
            }

            return units;
        }

        public static long Payout(decimal stakePerLine, decimal totalMultiplier)
        {
            return (long)Math.Floor(Math.Round(stakePerLine * totalMultiplier, 6, MidpointRounding.AwayFromZero));
        }

        public static decimal ApplyBoost(decimal odds, decimal boostPercent)
        {
            return 1m + (odds - 1m) * (1m + boostPercent / 100m);
        }
    }
}
