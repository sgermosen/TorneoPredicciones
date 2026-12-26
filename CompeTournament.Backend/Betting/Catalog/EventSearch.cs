namespace CompeTournament.Backend.Betting.Catalog
{
    using CompeTournament.Backend.Data.Entities;
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Text;

    public static class EventSearch
    {
        public const int MaxLength = 1000;

        private static readonly Dictionary<string, string> Nicknames = new Dictionary<string, string>
        {
            ["tigres del licey"] = "azules glorioso felinos",
            ["aguilas cibaenas"] = "amarillos cuyayas aguiluchos",
            ["leones del escogido"] = "rojos escarlatas melenudos",
            ["estrellas orientales"] = "verdes elefantes paquidermos",
            ["toros del este"] = "taurinos romanenses",
            ["gigantes del cibao"] = "potros francomacorisanos",
            ["new york yankees"] = "mulos del bronx",
            ["new york mets"] = "metropolitanos",
            ["boston red sox"] = "medias rojas patirrojos",
            ["chicago white sox"] = "medias blancas",
            ["chicago cubs"] = "cachorros",
            ["los angeles dodgers"] = "esquivadores",
            ["los angeles angels"] = "angelinos",
            ["st louis cardinals"] = "cardenales",
            ["toronto blue jays"] = "azulejos",
            ["san diego padres"] = "frailes",
            ["san francisco giants"] = "gigantes",
            ["atlanta braves"] = "bravos",
            ["philadelphia phillies"] = "filis",
            ["cincinnati reds"] = "rojos",
            ["pittsburgh pirates"] = "piratas bucaneros",
            ["milwaukee brewers"] = "cerveceros",
            ["detroit tigers"] = "tigres",
            ["minnesota twins"] = "mellizos",
            ["kansas city royals"] = "reales",
            ["texas rangers"] = "vigilantes",
            ["athletics"] = "atleticos oakland",
            ["seattle mariners"] = "marineros",
            ["baltimore orioles"] = "oropendolas",
            ["tampa bay rays"] = "mantarrayas",
            ["cleveland guardians"] = "guardianes",
            ["miami marlins"] = "peces",
            ["washington nationals"] = "nacionales",
            ["colorado rockies"] = "rocosos",
            ["arizona diamondbacks"] = "cascabeles",
            ["houston astros"] = "siderales"
        };

        public static string Normalize(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return string.Empty;
            }

            var letters = text.Normalize(NormalizationForm.FormD)
                .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                .Select(c => char.IsLetterOrDigit(c) ? char.ToLowerInvariant(c) : ' ')
                .ToArray();
            return string.Join(' ', Words(new string(letters)));
        }

        public static string[] Terms(string search) => Words(Normalize(search));

        public static string Describe(SportEvent sportEvent)
        {
            var competitors = new[] { sportEvent.Home, sportEvent.Away }
                .Concat((sportEvent.Entrants ?? Array.Empty<EventEntrant>()).Select(e => e.Competitor))
                .Where(c => c != null);
            var texts = new[] { sportEvent.Name, sportEvent.Competition.Name, sportEvent.Competition.Country, sportEvent.Competition.Sport.Name }
                .Concat(competitors.SelectMany(c => new[] { c.Name, c.ShortName, Nicknames.GetValueOrDefault(Normalize(c.Name)) }))
                .Select(Normalize)
                .Where(t => t.Length > 0)
                .Distinct();
            var description = string.Join(' ', texts);
            return description.Length > MaxLength ? description[..MaxLength] : description;
        }

        private static string[] Words(string text) => text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    }
}
