namespace CompeTournament.Backend.Betting.Settlement
{
    using CompeTournament.Backend.Betting.Catalog;
    using CompeTournament.Shared.Betting;
    using CompeTournament.Shared.Sportsbook;
    using System.Collections.Generic;
    using System.Linq;

    public static class UnfinishedGame
    {
        private const int MaxScoreLeft = 100;

        public static LegOutcome Evaluate(SportProfile profile, MarketType type, string code, decimal? line, int home, int away)
        {
            var results = Endings(profile, home, away)
                .Select(e => MarketRules.Evaluate(type, code, line, e.Home, e.Away).Status)
                .Distinct()
                .Take(2)
                .ToList();

            return results.Count == 1 ? new LegOutcome(results[0], 1m) : LegOutcome.Void;
        }

        private static IEnumerable<(int Home, int Away)> Endings(SportProfile profile, int home, int away)
        {
            if (profile.Family != SportFamily.Sets)
            {
                return Enumerable.Range(home, MaxScoreLeft).SelectMany(h => Enumerable.Range(away, MaxScoreLeft).Select(a => (h, a)));
            }

            var target = profile.SetsToWin;
            return Enumerable.Range(away, target - away).Select(a => (target, a))
                .Concat(Enumerable.Range(home, target - home).Select(h => (h, target)));
        }
    }
}
