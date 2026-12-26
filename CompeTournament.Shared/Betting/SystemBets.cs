namespace CompeTournament.Shared.Betting
{
    using System.Collections.Generic;
    using System.Linq;

    public class SystemBet
    {
        public SystemBet(string code, string name, int legs, params int[] folds)
        {
            Code = code;
            Name = name;
            Legs = legs;
            Folds = folds;
        }

        public string Code { get; }

        public string Name { get; }

        public int Legs { get; }

        public IReadOnlyList<int> Folds { get; }

        public int Lines => BetCalculator.CountLines(Legs, 0, Folds);
    }

    public static class SystemBets
    {
        public static readonly IReadOnlyList<SystemBet> Named = new List<SystemBet>
        {
            new SystemBet("trixie", "Trixie", 3, 2, 3),
            new SystemBet("patent", "Patent", 3, 1, 2, 3),
            new SystemBet("yankee", "Yankee", 4, 2, 3, 4),
            new SystemBet("lucky15", "Lucky 15", 4, 1, 2, 3, 4),
            new SystemBet("canadian", "Canadian", 5, 2, 3, 4, 5),
            new SystemBet("lucky31", "Lucky 31", 5, 1, 2, 3, 4, 5),
            new SystemBet("heinz", "Heinz", 6, 2, 3, 4, 5, 6),
            new SystemBet("lucky63", "Lucky 63", 6, 1, 2, 3, 4, 5, 6),
            new SystemBet("superheinz", "Super Heinz", 7, 2, 3, 4, 5, 6, 7),
            new SystemBet("goliath", "Goliath", 8, 2, 3, 4, 5, 6, 7, 8)
        };

        public static IReadOnlyList<SystemBet> ForLegs(int legs)
        {
            var systems = Named.Where(s => s.Legs == legs).ToList();
            for (var size = 2; size < legs; size++)
            {
                systems.Add(new SystemBet($"{size}/{legs}", $"Sistema {size}/{legs}", legs, size));
            }

            return systems;
        }

        public static string Describe(int legs, IReadOnlyCollection<int> folds)
        {
            var ordered = folds.Distinct().OrderBy(f => f).ToList();
            if (ordered.Count == 1 && ordered[0] == legs)
            {
                return legs == 1 ? "Directa" : $"Combinada de {legs}";
            }

            var named = Named.FirstOrDefault(s => s.Legs == legs && s.Folds.SequenceEqual(ordered));
            return named != null ? named.Name : $"Sistema {string.Join(",", ordered)}/{legs}";
        }
    }
}
