namespace CompeTournament.Backend.Betting.Pricing
{
    using System;

    public enum ScoreDistribution
    {
        Poisson,
        NegativeBinomial,
        Normal
    }

    public static class ScoreModel
    {
        public static double[] Build(ScoreDistribution distribution, double mean, double dispersion)
        {
            if (mean <= 0.0001)
            {
                return new[] { 1.0 };
            }

            switch (distribution)
            {
                case ScoreDistribution.Normal:
                    return Normal(mean, dispersion);
                case ScoreDistribution.NegativeBinomial:
                    return NegativeBinomial(mean, dispersion);
                default:
                    return Poisson(mean);
            }
        }

        private static double[] Poisson(double mean)
        {
            var size = (int)Math.Ceiling(mean + 8 * Math.Sqrt(mean)) + 6;
            var values = new double[size];
            values[0] = Math.Exp(-mean);
            for (var i = 1; i < size; i++)
            {
                values[i] = values[i - 1] * mean / i;
            }

            return Normalize(values);
        }

        private static double[] NegativeBinomial(double mean, double shape)
        {
            var deviation = Math.Sqrt(mean + mean * mean / shape);
            var size = (int)Math.Ceiling(mean + 10 * deviation) + 6;
            var success = shape / (shape + mean);
            var values = new double[size];
            values[0] = Math.Pow(success, shape);
            for (var i = 1; i < size; i++)
            {
                values[i] = values[i - 1] * (shape + i - 1) / i * (1 - success);
            }

            return Normalize(values);
        }

        private static double[] Normal(double mean, double deviation)
        {
            var size = (int)Math.Ceiling(mean + 5 * deviation) + 1;
            var values = new double[size];
            for (var i = 0; i < size; i++)
            {
                var z = (i - mean) / deviation;
                values[i] = Math.Exp(-0.5 * z * z);
            }

            return Normalize(values);
        }

        private static double[] Normalize(double[] values)
        {
            var sum = 0.0;
            foreach (var value in values)
            {
                sum += value;
            }

            for (var i = 0; i < values.Length; i++)
            {
                values[i] /= sum;
            }

            return values;
        }
    }
}
