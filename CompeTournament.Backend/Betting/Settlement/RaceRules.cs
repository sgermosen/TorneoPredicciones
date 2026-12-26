namespace CompeTournament.Backend.Betting.Settlement
{
    using CompeTournament.Shared.Betting;
    using CompeTournament.Shared.Sportsbook;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class EntrantResult
    {
        public int EntrantId { get; set; }

        public EntrantStatus Status { get; set; }

        public int? Position { get; set; }

        public bool Finished => Status == EntrantStatus.Active && Position.HasValue;
    }

    public static class RaceRules
    {
        public static LegOutcome Evaluate(MarketType type, int entrantId, int places, IReadOnlyCollection<int> marketEntrants, IReadOnlyCollection<EntrantResult> results)
        {
            var entrant = results.FirstOrDefault(r => r.EntrantId == entrantId);
            if (entrant == null || entrant.Status == EntrantStatus.Scratched)
            {
                return LegOutcome.Void;
            }

            switch (type)
            {
                case MarketType.RaceWinner:
                    return Placed(entrant, 1, results);
                case MarketType.TopFinish:
                    return Placed(entrant, places, results);
                case MarketType.Matchup:
                    return Matchup(entrant, marketEntrants, results);
                default:
                    throw new ArgumentException($"El mercado {type} no se liquida con un orden de llegada.", nameof(type));
            }
        }

        private static LegOutcome Placed(EntrantResult entrant, int places, IReadOnlyCollection<EntrantResult> results)
        {
            if (!entrant.Finished || entrant.Position > places)
            {
                return LegOutcome.Lost;
            }

            var tied = results.Count(r => r.Finished && r.Position == entrant.Position);
            return LegOutcome.DeadHeat(places - entrant.Position.Value + 1, tied);
        }

        private static LegOutcome Matchup(EntrantResult entrant, IReadOnlyCollection<int> marketEntrants, IReadOnlyCollection<EntrantResult> results)
        {
            var rivals = results
                .Where(r => r.EntrantId != entrant.EntrantId && marketEntrants.Contains(r.EntrantId))
                .ToList();

            if (rivals.Count == 0 || rivals.Any(r => r.Status == EntrantStatus.Scratched))
            {
                return LegOutcome.Void;
            }

            if (!entrant.Finished)
            {
                return rivals.Any(r => r.Finished) ? LegOutcome.Lost : LegOutcome.Void;
            }

            var best = rivals.Where(r => r.Finished).Select(r => r.Position.Value).DefaultIfEmpty(int.MaxValue).Min();
            if (entrant.Position == best)
            {
                return LegOutcome.DeadHeat(1, 1 + rivals.Count(r => r.Finished && r.Position == best));
            }

            return entrant.Position < best ? LegOutcome.Won : LegOutcome.Lost;
        }
    }
}
