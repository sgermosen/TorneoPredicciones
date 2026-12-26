namespace CompeTournament.Backend.Betting.Bets
{
    using CompeTournament.Backend.Betting.Catalog;
    using CompeTournament.Backend.Data.Entities;
    using CompeTournament.Shared.Betting;
    using CompeTournament.Shared.Sportsbook;
    using System.Collections.Generic;
    using System.Linq;

    public static class TeaserTable
    {
        private static readonly int[][] American =
        {
            new[] { -120, 160, 260, 400, 600 },
            new[] { -130, 140, 240, 350, 500 },
            new[] { -140, 120, 200, 300, 450 }
        };

        private static readonly Dictionary<string, decimal[]> Points = new Dictionary<string, decimal[]>
        {
            ["american_football"] = new[] { 6m, 6.5m, 7m },
            [SportProfiles.Basketball] = new[] { 4m, 4.5m, 5m }
        };

        public const int MinLegs = 2;

        public const int MaxLegs = 6;

        public static IReadOnlyList<decimal> PointsFor(string sport) =>
            Points.TryGetValue(sport, out var points) ? points : System.Array.Empty<decimal>();

        public static bool Accepts(string sport, Market market) =>
            Points.ContainsKey(sport)
            && market.Period == MarketPeriod.FullTime
            && (market.Type == MarketType.Handicap || market.Type == MarketType.Total);

        public static decimal? Odds(decimal points, int legs)
        {
            var row = Points.Values.Select(p => System.Array.IndexOf(p, points)).DefaultIfEmpty(-1).Max();
            if (row < 0 || legs < MinLegs || legs > MaxLegs)
            {
                return null;
            }

            return OddsConverter.FromAmerican(American[row][legs - MinLegs]);
        }

        public static decimal Move(MarketType type, string code, decimal line, decimal points)
        {
            return type == MarketType.Total && code == SelectionCodes.Over ? line - points : line + points;
        }
    }
}
