namespace CompeTournament.Backend.Betting.Pricing
{
    using CompeTournament.Shared.Betting;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public static class MarketMargin
    {
        private const decimal MinProbability = 0.0009m;
        private const decimal MaxProbability = 0.9950m;

        public static decimal Overround(IEnumerable<decimal> odds) => odds.Sum(o => 1m / o);

        public static decimal TheoreticalHold(IEnumerable<decimal> odds) => 1m - 1m / Overround(odds);

        public static decimal Apply(decimal fairProbability, decimal margin, int outcomes)
        {
            var probability = Math.Clamp(fairProbability + margin / outcomes, MinProbability, MaxProbability);
            return OddsConverter.SnapToLadder(1m / probability);
        }

        public static IReadOnlyList<decimal> Remove(IReadOnlyList<decimal> odds)
        {
            var margin = (Overround(odds) - 1m) / odds.Count;
            var fair = odds.Select(o => Math.Max(MinProbability, 1m / o - margin)).ToList();
            var total = fair.Sum();
            return fair.Select(p => p / total).ToList();
        }
    }
}
