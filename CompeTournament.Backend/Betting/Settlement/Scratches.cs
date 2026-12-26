namespace CompeTournament.Backend.Betting.Settlement
{
    using CompeTournament.Backend.Data.Entities;
    using CompeTournament.Shared.Sportsbook;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public static class Scratches
    {
        public const int MaxDeduction = 90;

        public static readonly IReadOnlyList<(decimal MaxOdds, int Percent)> Table = new[]
        {
            (1.30m, 75), (1.40m, 70), (1.53m, 65), (1.62m, 60), (1.80m, 55), (1.95m, 50), (2.20m, 45), (2.50m, 40),
            (2.75m, 35), (3.25m, 30), (4.00m, 25), (5.00m, 20), (6.50m, 15), (10.00m, 10), (15.00m, 5)
        };

        public static int Percent(decimal odds) => Table.Where(t => odds <= t.MaxOdds).Select(t => t.Percent).FirstOrDefault();

        public static int Deduction(SportEvent sportEvent, int entrantId)
        {
            var odds = sportEvent.Markets
                .Where(m => m.Type == MarketType.RaceWinner)
                .SelectMany(m => m.Selections)
                .Where(s => s.EntrantId == entrantId)
                .Select(s => s.Odds)
                .FirstOrDefault();
            return odds == 0 ? 0 : Percent(odds);
        }

        public static decimal Reduce(decimal odds, int deduction)
        {
            var percent = Math.Min(deduction, MaxDeduction);
            return Math.Round(1 + (odds - 1) * (100 - percent) / 100m, 6);
        }
    }
}
