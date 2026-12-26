namespace CompeTournament.Backend.Betting.Pricing
{
    using CompeTournament.Backend.Betting.Catalog;
    using CompeTournament.Backend.Betting.Settlement;
    using CompeTournament.Backend.Data.Entities;
    using CompeTournament.Shared.Betting;
    using CompeTournament.Shared.Sportsbook;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class BuilderPrice
    {
        public decimal Odds { get; set; }

        public decimal Probability { get; set; }

        public string Error { get; set; }
    }

    public class BuilderPricer
    {
        private const decimal BaseMargin = 0.045m;
        private const decimal MarginPerLeg = 0.015m;

        private static readonly MarketType[] Allowed =
        {
            MarketType.Winner, MarketType.MatchResult, MarketType.DoubleChance, MarketType.DrawNoBet, MarketType.Handicap,
            MarketType.Total, MarketType.HomeTotal, MarketType.AwayTotal, MarketType.BothScore, MarketType.OddEven
        };

        public static bool Accepts(Market market, Selection selection) =>
            market.Period == MarketPeriod.FullTime
            && Allowed.Contains(market.Type)
            && Math.Abs((selection.Line ?? 0m) % 0.5m) != 0.25m;

        public BuilderPrice Price(SportEvent sportEvent, SportProfile profile, IReadOnlyCollection<(Market Market, Selection Selection)> parts)
        {
            var grid = EventModel.Build(profile, PricingEngine.StateOf(sportEvent));
            var together = Joint(grid, parts);
            if (together < 0.0005)
            {
                return new BuilderPrice { Error = "Esas jugadas no pueden darse juntas." };
            }

            foreach (var part in parts)
            {
                var others = parts.Where(p => p != part).ToList();
                if (others.Count > 0 && Joint(grid, others) - together < 0.0005)
                {
                    return new BuilderPrice { Error = $"\"{part.Selection.Name}\" ya está incluida en las otras jugadas." };
                }
            }

            var margin = BaseMargin + MarginPerLeg * parts.Count;
            var odds = 1m / ((decimal)together * (1 + margin));
            return new BuilderPrice
            {
                Probability = Math.Round((decimal)together, 8),
                Odds = OddsConverter.SnapToLadder(Math.Clamp(odds, OddsConverter.MinOdds, OddsConverter.MaxOdds))
            };
        }

        private static double Joint(ScoreGrid grid, IReadOnlyCollection<(Market Market, Selection Selection)> parts)
        {
            LegStatus Status(int home, int away)
            {
                var statuses = parts.Select(p => MarketRules.Evaluate(p.Market.Type, p.Selection.Code, p.Selection.Line, home, away).Status).ToList();
                return statuses.Contains(LegStatus.Lost) ? LegStatus.Lost : statuses.Contains(LegStatus.Void) ? LegStatus.Void : LegStatus.Won;
            }

            var won = grid.Probability((h, a) => Status(h, a) == LegStatus.Won);
            var tied = grid.Probability((h, a) => Status(h, a) == LegStatus.Void);
            return won / (1 - tied);
        }
    }
}
