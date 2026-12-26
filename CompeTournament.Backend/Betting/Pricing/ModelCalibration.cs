namespace CompeTournament.Backend.Betting.Pricing
{
    using CompeTournament.Shared.Sportsbook;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public static class ModelCalibration
    {
        private const int Ranges = 10;
        private const double Deviations = 1.96;

        public static CalibrationDto Measure(IReadOnlyCollection<ClosedMarket> markets)
        {
            var picks = markets
                .SelectMany(m => m.Probabilities.Select((p, index) => (Probability: (double)p, Hit: index == m.Winner)))
                .ToList();
            var buckets = picks
                .GroupBy(p => Math.Min(Ranges - 1, (int)(p.Probability * Ranges)))
                .OrderBy(g => g.Key)
                .Select(g => Bucket(g.Key, g.ToList()))
                .ToList();

            return new CalibrationDto
            {
                Markets = markets.Count,
                Selections = picks.Count,
                Skill = Skill(markets),
                AverageGap = picks.Count == 0 ? 0 : buckets.Sum(b => Math.Abs(b.Observed - b.Expected) * b.Selections) / picks.Count,
                Buckets = buckets
            };
        }

        private static CalibrationBucketDto Bucket(int range, List<(double Probability, bool Hit)> picks)
        {
            var expected = picks.Average(p => p.Probability);
            var margin = Deviations * Math.Sqrt(picks.Sum(p => p.Probability * (1 - p.Probability))) / picks.Count;

            return new CalibrationBucketDto
            {
                From = range / (double)Ranges,
                To = (range + 1) / (double)Ranges,
                Selections = picks.Count,
                Expected = expected,
                Observed = picks.Count(p => p.Hit) / (double)picks.Count,
                Low = Math.Max(0, expected - margin),
                High = Math.Min(1, expected + margin)
            };
        }

        private static double Skill(IReadOnlyCollection<ClosedMarket> markets)
        {
            var guessing = markets.Sum(m => 1 - 1.0 / m.Probabilities.Count);
            var error = markets.Sum(m => m.Probabilities.Select((p, index) => Math.Pow((double)p - (index == m.Winner ? 1 : 0), 2)).Sum());
            return guessing == 0 ? 0 : 1 - error / guessing;
        }
    }
}
