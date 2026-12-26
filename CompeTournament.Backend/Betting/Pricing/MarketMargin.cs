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

        public static IReadOnlyList<decimal> FairProbabilities(IReadOnlyList<decimal> odds)
        {
            var overround = Overround(odds);
            return odds.Select(o => 1m / o / overround).ToList();
        }

        public static IReadOnlyList<decimal> FairProbabilitiesByPower(IReadOnlyList<decimal> odds)
        {
            var implied = odds.Select(o => (double)(1m / o)).ToList();
            double low = 0.1, high = 10;

            for (var i = 0; i < 80; i++)
            {
                var middle = (low + high) / 2;
                if (implied.Sum(p => Math.Pow(p, middle)) > 1)
                {
                    low = middle;
                }
                else
                {
                    high = middle;
                }
            }

            var exponent = (low + high) / 2;
            return implied.Select(p => (decimal)Math.Pow(p, exponent)).ToList();
        }
    }
}
