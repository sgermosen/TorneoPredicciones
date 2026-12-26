namespace CompeTournament.Backend.Betting.Pricing
{
    using System;
    using System.Collections.Generic;

    public static class EloRating
    {
        public const double Initial = 1500;

        private const double Scale = 400;
        private const double Factor = 24;

        public static double WinProbability(double difference) => 1 / (1 + Math.Pow(10, -difference / Scale));

        public static double Steps(double difference) => difference / Scale;

        public static (double Home, double Away) Update(double home, double away, int homeScore, int awayScore)
        {
            var actual = homeScore > awayScore ? 1.0 : homeScore < awayScore ? 0.0 : 0.5;
            var change = Factor * (actual - WinProbability(home - away));
            return (home + change, away - change);
        }

        public static double[] UpdateRace(IReadOnlyList<double> ratings, IReadOnlyList<int> positions)
        {
            var updated = new double[ratings.Count];
            for (var i = 0; i < ratings.Count; i++)
            {
                var change = 0.0;
                for (var rival = 0; rival < ratings.Count; rival++)
                {
                    if (rival == i)
                    {
                        continue;
                    }

                    var actual = positions[i] < positions[rival] ? 1.0 : positions[i] > positions[rival] ? 0.0 : 0.5;
                    change += actual - WinProbability(ratings[i] - ratings[rival]);
                }

                updated[i] = ratings[i] + Factor * change / Math.Max(1, ratings.Count - 1);
            }

            return updated;
        }
    }
}
