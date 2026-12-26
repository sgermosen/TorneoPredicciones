namespace CompeTournament.Backend.Betting.Pricing
{
    using CompeTournament.Backend.Betting.Catalog;
    using CompeTournament.Shared.Sportsbook;
    using System;

    public class EventState
    {
        public double HomeRating { get; set; } = EloRating.Initial;

        public double AwayRating { get; set; } = EloRating.Initial;

        public int HomeScore { get; set; }

        public int AwayScore { get; set; }

        public double Progress { get; set; }

        public bool Neutral { get; set; }
    }

    public static class EventModel
    {
        private const double LowScoreCorrelation = -0.08;
        private const double MinMean = 0.15;

        public static ScoreGrid Build(SportProfile profile, EventState state, MarketPeriod period = MarketPeriod.FullTime)
        {
            if (profile.BestOf > 0)
            {
                var difference = state.HomeRating - state.AwayRating;
                var single = 1 / (1 + Math.Exp(-(EloRating.Steps(difference) * Math.Log(10) * profile.RatingEffect)));
                var advantage = state.Neutral ? 0 : profile.HomeAdvantage;
                return ScoreGrid.BestOf(profile.BestOf, Math.Clamp(single + advantage, 0.02, 0.98), state.HomeScore, state.AwayScore);
            }

            var share = Share(profile, period);
            var remaining = period == MarketPeriod.FullTime ? Math.Clamp(1 - state.Progress, 0, 1) : share;
            var (home, away) = Means(profile, state);
            var allowsDraw = profile.AllowsDraw || period != MarketPeriod.FullTime;
            var live = period == MarketPeriod.FullTime;

            return ScoreGrid.Create(
                Side(profile, home * remaining, remaining),
                Side(profile, away * remaining, remaining),
                allowsDraw,
                live ? state.HomeScore : 0,
                live ? state.AwayScore : 0,
                profile.Family == SportFamily.Goals && state.Progress == 0 ? LowScoreCorrelation : 0);
        }

        public static (double Home, double Away) Means(SportProfile profile, EventState state)
        {
            var edge = EloRating.Steps(state.HomeRating - state.AwayRating) * profile.RatingEffect
                + (state.Neutral ? 0 : profile.HomeAdvantage);

            return (Math.Max(MinMean, profile.Mean + edge / 2), Math.Max(MinMean, profile.Mean - edge / 2));
        }

        private static double[] Side(SportProfile profile, double mean, double share)
        {
            var dispersion = profile.Distribution switch
            {
                ScoreDistribution.Normal => profile.Dispersion * Math.Sqrt(share),
                ScoreDistribution.NegativeBinomial => profile.Dispersion * share,
                _ => 0
            };

            return ScoreModel.Build(profile.Distribution, mean, dispersion);
        }

        private static double Share(SportProfile profile, MarketPeriod period)
        {
            switch (period)
            {
                case MarketPeriod.FirstHalf:
                    return profile.HalfShare;
                case MarketPeriod.FirstPeriod:
                    return profile.PeriodShare;
                default:
                    return 1;
            }
        }
    }
}
