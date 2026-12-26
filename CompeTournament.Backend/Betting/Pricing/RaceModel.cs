namespace CompeTournament.Backend.Betting.Pricing
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public static class RaceModel
    {
        public static double[] WinProbabilities(IReadOnlyList<double> ratings)
        {
            var strongest = ratings.Max();
            var weights = ratings.Select(r => Math.Exp(r - strongest)).ToList();
            var total = weights.Sum();
            return weights.Select(w => w / total).ToArray();
        }

        public static double Exact(IReadOnlyList<double> win, params int[] order)
        {
            var probability = 1.0;
            var remaining = 1.0;
            foreach (var runner in order)
            {
                if (remaining <= 0)
                {
                    return 0;
                }

                probability *= win[runner] / remaining;
                remaining -= win[runner];
            }

            return probability;
        }

        public static double[] TopFinish(IReadOnlyList<double> win, int places)
        {
            var count = win.Count;
            if (places >= count)
            {
                return Enumerable.Repeat(1.0, count).ToArray();
            }

            return places <= 3 ? TopFinishByOrder(win, places) : TopFinishBySampling(win, places);
        }

        public static double Matchup(double first, double second) => first / (first + second);

        public static int[] SampleOrder(IReadOnlyList<double> win, Random random)
        {
            return win
                .Select((probability, index) => new { index, time = -Math.Log(1 - random.NextDouble()) / Math.Max(probability, 1e-9) })
                .OrderBy(runner => runner.time)
                .Select(runner => runner.index)
                .ToArray();
        }

        private static double[] TopFinishByOrder(IReadOnlyList<double> win, int places)
        {
            var result = new double[win.Count];

            for (var first = 0; first < win.Count; first++)
            {
                result[first] += win[first];
                if (places < 2)
                {
                    continue;
                }

                for (var second = 0; second < win.Count; second++)
                {
                    if (second == first)
                    {
                        continue;
                    }

                    var pair = Exact(win, first, second);
                    result[second] += pair;
                    if (places < 3)
                    {
                        continue;
                    }

                    var left = 1 - win[first] - win[second];
                    for (var third = 0; third < win.Count && left > 0; third++)
                    {
                        if (third != first && third != second)
                        {
                            result[third] += pair * win[third] / left;
                        }
                    }
                }
            }

            return result;
        }

        private static double[] TopFinishBySampling(IReadOnlyList<double> win, int places)
        {
            const int samples = 20000;
            var random = new Random(7919);
            var hits = new double[win.Count];

            for (var i = 0; i < samples; i++)
            {
                foreach (var runner in SampleOrder(win, random).Take(places))
                {
                    hits[runner]++;
                }
            }

            return hits.Select(h => h / samples).ToArray();
        }
    }
}
