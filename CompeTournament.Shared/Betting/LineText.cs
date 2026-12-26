namespace CompeTournament.Shared.Betting
{
    using System;
    using System.Globalization;

    public static class LineText
    {
        public static string Number(decimal line)
        {
            var size = Math.Abs(line);
            var whole = Math.Truncate(size);
            var fraction = (size - whole) switch
            {
                0m => string.Empty,
                0.25m => "¼",
                0.5m => "½",
                0.75m => "¾",
                _ => null
            };

            if (fraction == null)
            {
                return size.ToString("0.##", CultureInfo.InvariantCulture);
            }

            return whole == 0 && fraction.Length > 0 ? fraction : $"{whole:0}{fraction}";
        }

        public static string Signed(decimal line)
        {
            var sign = line > 0 ? "+" : line < 0 ? "−" : string.Empty;
            return sign + Number(line);
        }
    }
}
