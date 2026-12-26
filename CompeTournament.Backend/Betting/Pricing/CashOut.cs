namespace CompeTournament.Backend.Betting.Pricing
{
    using CompeTournament.Shared.Betting;
    using System;
    using System.Collections.Generic;

    public class CashOutLeg
    {
        public decimal PlacedOdds { get; set; }

        public decimal? CurrentOdds { get; set; }

        public LegOutcome Outcome { get; set; }

        public bool IsBanker { get; set; }
    }

    public static class CashOut
    {
        public static long? Value(decimal stakePerLine, IEnumerable<int> folds, IReadOnlyCollection<CashOutLeg> legs, decimal marginPercent, long maxPayout)
        {
            var free = new List<decimal>();
            var bankers = new List<decimal>();

            foreach (var leg in legs)
            {
                if (leg.Outcome.Status == LegStatus.Open && leg.CurrentOdds == null)
                {
                    return null;
                }

                var multiplier = leg.Outcome.Status == LegStatus.Open
                    ? leg.PlacedOdds / leg.CurrentOdds.Value
                    : leg.Outcome.Multiplier(leg.PlacedOdds);

                (leg.IsBanker ? bankers : free).Add(multiplier);
            }

            var total = BetCalculator.TotalMultiplier(free, bankers, folds);
            var value = BetCalculator.Payout(stakePerLine, total * (1m - marginPercent / 100m));
            return Math.Min(value, maxPayout);
        }
    }
}
