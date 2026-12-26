namespace CompeTournament.Backend.Betting.Settlement
{
    using System.Collections.Generic;
    using System.Linq;

    public static class BuilderCode
    {
        public static string Format(IEnumerable<int> selectionIds) => string.Join("+", selectionIds.Distinct().OrderBy(id => id));

        public static IReadOnlyList<int> Parse(string code) => code.Split('+').Select(int.Parse).ToList();
    }
}
