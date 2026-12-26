namespace CompeTournament.Backend.Betting.Settlement
{
    using System.Collections.Generic;
    using System.Linq;

    public class PoolWinner
    {
        public string Combination { get; set; }

        public decimal Weight { get; set; }

        public long Stake { get; set; }
    }

    public static class PariMutuel
    {
        public static IReadOnlyDictionary<string, decimal> Dividends(long total, decimal takeoutPercent, long carryover, IEnumerable<PoolWinner> winners)
        {
            var paid = winners.Where(w => w.Stake > 0 && w.Weight > 0).ToList();
            if (paid.Count == 0)
            {
                return new Dictionary<string, decimal>();
            }

            var net = total * (1m - takeoutPercent / 100m) + carryover;
            var profit = net - paid.Sum(w => w.Stake);
            if (profit < 0)
            {
                profit = 0;
            }

            var weights = paid.Sum(w => w.Weight);
            return paid.ToDictionary(w => w.Combination, w => 1m + profit * w.Weight / weights / w.Stake);
        }

        public static IReadOnlyDictionary<int, decimal> FinishWeights(IEnumerable<EntrantResult> results, int places)
        {
            var weights = new Dictionary<int, decimal>();
            var finishers = results
                .Where(r => r.Finished && r.Position <= places)
                .GroupBy(r => r.Position.Value);

            foreach (var group in finishers)
            {
                var tied = group.Count();
                var slots = System.Math.Min(tied, places - group.Key + 1);
                foreach (var entrant in group)
                {
                    weights[entrant.EntrantId] = (decimal)slots / tied;
                }
            }

            return weights;
        }
    }
}
