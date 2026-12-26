namespace CompeTournament.Backend.Home
{
    using CompeTournament.Backend.Helpers;
    using CompeTournament.Backend.Models;
    using CompeTournament.Shared.Betting;
    using CompeTournament.Shared.Sportsbook;
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;

    public static class BoardWriter
    {
        private const int FirstCode = 101;
        private const string DefaultColor = "#3B4A61";
        private const string DarkInk = "#000000";
        private const string LightInk = "#FFFFFF";

        private static readonly CultureInfo Spanish = new CultureInfo("es-DO");

        public static string Day(DateTime date) => date.ToString("dddd d 'de' MMMM", Spanish);

        public static BoardGame Write(EventSummaryDto sportEvent, DateTime now, TimeZoneInfo zone)
        {
            var live = sportEvent.Status == EventStatus.Live;
            var home = Line(sportEvent, sportEvent.Home, SelectionCodes.Home, live ? sportEvent.HomeScore ?? 0 : null);
            var away = Line(sportEvent, sportEvent.Away, SelectionCodes.Away, live ? sportEvent.AwayScore ?? 0 : null);
            var lines = sportEvent.HomeFirst ? new List<BoardLine> { home, away } : new List<BoardLine> { away, home };

            for (var i = 0; i < lines.Count; i++)
            {
                lines[i].Code = Code(sportEvent, i);
                lines[i].Total = Total(sportEvent, i == 0 ? SelectionCodes.Over : SelectionCodes.Under);
            }

            var draw = Find(sportEvent, SelectionCodes.Draw, MarketType.MatchResult);
            if (draw != null)
            {
                lines.Add(new BoardLine
                {
                    Code = $"{Code(sportEvent, 0)}X",
                    Team = "Empate",
                    Initials = "X",
                    Color = DefaultColor,
                    Ink = LightInk,
                    Winner = Price(draw.Odds)
                });
            }

            return new BoardGame
            {
                Id = sportEvent.Id,
                Name = sportEvent.Name,
                Competition = sportEvent.Competition,
                Live = live,
                When = live ? sportEvent.Clock ?? "En vivo" : When(sportEvent.StartsAt.ToTournamentTime(zone), now),
                Lines = lines
            };
        }

        private static string Code(EventSummaryDto sportEvent, int row) => (sportEvent.Id * 2 + FirstCode + row).ToString();

        private static BoardLine Line(EventSummaryDto sportEvent, CompetitorDto team, string code, int? score)
        {
            var color = IsColor(team.Color) ? team.Color : DefaultColor;
            var winner = Find(sportEvent, code, MarketType.Winner, MarketType.MatchResult);
            var handicap = Find(sportEvent, code, MarketType.Handicap);

            return new BoardLine
            {
                Team = team.Name,
                Initials = Initials(team),
                Color = color,
                Ink = InkOn(color),
                Score = score,
                Winner = winner == null ? null : Price(winner.Odds),
                Handicap = handicap?.Line == null ? null : new BoardPrice { Line = LineText.Signed(handicap.Line.Value), Odds = Price(handicap.Odds) }
            };
        }

        private static BoardPrice Total(EventSummaryDto sportEvent, string code)
        {
            var market = sportEvent.MainMarkets.FirstOrDefault(m => m.Type == MarketType.Total);
            var selection = Find(sportEvent, code, MarketType.Total);
            return selection == null || market.Line == null ? null : new BoardPrice
            {
                Line = $"{(code == SelectionCodes.Over ? "Más" : "Menos")} {LineText.Number(market.Line.Value)}",
                Odds = Price(selection.Odds)
            };
        }

        private static SelectionDto Find(EventSummaryDto sportEvent, string code, params MarketType[] types)
        {
            return sportEvent.MainMarkets
                .Where(m => types.Contains(m.Type) && m.Status == MarketStatus.Open)
                .SelectMany(m => m.Selections)
                .FirstOrDefault(s => s.Code == code && s.Active);
        }

        private static string Price(decimal odds) => OddsConverter.Format(odds, OddsFormat.American).Replace('-', '−');

        private static string When(DateTime start, DateTime now)
        {
            var time = start.ToString("h:mm tt", Spanish);
            var days = (start.Date - now.Date).Days;
            return days switch
            {
                0 => $"Hoy, {time}",
                1 => $"Mañana, {time}",
                _ => $"{start.ToString("dddd d", Spanish)}, {time}"
            };
        }

        private static string Initials(CompetitorDto team)
        {
            if (!string.IsNullOrWhiteSpace(team.ShortName))
            {
                return team.ShortName[..Math.Min(4, team.ShortName.Length)].ToUpper();
            }

            var words = team.Name.Split(' ', StringSplitOptions.RemoveEmptyEntries).Where(w => w.Length > 2).Take(3).ToList();
            var letters = words.Count > 1 ? string.Concat(words.Select(w => w[0])) : team.Name[..Math.Min(3, team.Name.Length)];
            return letters.ToUpper();
        }

        private static bool IsColor(string color) =>
            color?.Length == 7 && color[0] == '#' && int.TryParse(color.AsSpan(1), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out _);

        private static string InkOn(string color)
        {
            var channels = Enumerable.Range(0, 3)
                .Select(i => Math.Pow(int.Parse(color.AsSpan(1 + i * 2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture) / 255d, 2.2))
                .ToArray();
            return 0.2126 * channels[0] + 0.7152 * channels[1] + 0.0722 * channels[2] > 0.179 ? DarkInk : LightInk;
        }
    }
}
