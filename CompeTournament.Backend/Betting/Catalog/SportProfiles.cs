namespace CompeTournament.Backend.Betting.Catalog
{
    using CompeTournament.Backend.Betting.Pricing;
    using System.Collections.Generic;
    using System.Linq;

    public static class SportProfiles
    {
        public const string Baseball = "baseball";
        public const string Basketball = "basketball";
        public const string Soccer = "soccer";
        public const string HorseRacing = "horse_racing";
        public const string FormulaOne = "formula1";

        public static readonly IReadOnlyList<SportProfile> All = new List<SportProfile>
        {
            new SportProfile
            {
                Code = Baseball, Name = "Béisbol", Family = SportFamily.Runs, Distribution = ScoreDistribution.NegativeBinomial,
                Mean = 4.5, Dispersion = 4, HomeAdvantage = 0.25, RatingEffect = 5.6, HalfShare = 0.56, PeriodShare = 0.115, Unit = "carreras",
                WinnerName = "A ganar", HandicapName = "Run line", HalfName = "Primeras 5 entradas", PeriodName = "Primera entrada", DurationMinutes = 180,
                Periods = 9, OfficialPeriods = 5, EarlyPayoutLead = 5,
                PeriodUnit = "entradas",
                ResultRule = "Vale el marcador final. Las entradas extra cuentan."
            },
            new SportProfile
            {
                Code = Basketball, Name = "Baloncesto", Family = SportFamily.Points, Distribution = ScoreDistribution.Normal,
                Mean = 112, Dispersion = 10.5, HomeAdvantage = 2.5, RatingEffect = 21, HalfShare = 0.5, PeriodShare = 0.25, Unit = "puntos",
                WinnerName = "A ganar", DurationMinutes = 150, Periods = 4, OfficialPeriods = 4, EarlyPayoutLead = 18,
                PeriodUnit = "cuartos",
                ResultRule = "Vale el marcador final. La prórroga cuenta."
            },
            new SportProfile
            {
                Code = Soccer, Name = "Fútbol", Family = SportFamily.Goals, Distribution = ScoreDistribution.Poisson,
                Mean = 1.35, HomeAdvantage = 0.3, RatingEffect = 2, HalfShare = 0.45, Unit = "goles", HandicapName = "Hándicap asiático",
                Margin = 0.05m, DurationMinutes = 115, Periods = 2, OfficialPeriods = 2, EarlyPayoutLead = 2,
                PeriodUnit = "tiempos",
                ResultRule = "Vale el marcador de los 90 minutos y el tiempo añadido. La prórroga y los penales no cuentan."
            },
            new SportProfile
            {
                Code = "american_football", Name = "Fútbol americano", Family = SportFamily.Points, Distribution = ScoreDistribution.Normal,
                Mean = 22.5, Dispersion = 9.5, HomeAdvantage = 1.8, RatingEffect = 19, HalfShare = 0.5, PeriodShare = 0.22, Unit = "puntos",
                WinnerName = "A ganar", DurationMinutes = 200, Periods = 4, OfficialPeriods = 4, EarlyPayoutLead = 17,
                PeriodUnit = "cuartos",
                ResultRule = "Vale el marcador final. La prórroga cuenta."
            },
            new SportProfile
            {
                Code = "boxing", Name = "Boxeo", Family = SportFamily.Fight, BestOf = 1, RatingEffect = 1, Unit = "asaltos", DurationMinutes = 60,
                ResultRule = "Vale la decisión que se anuncia al terminar la pelea, aunque otro día la cambien."
            },
            new SportProfile
            {
                Code = "mma", Name = "Artes marciales mixtas", Family = SportFamily.Fight, BestOf = 1, RatingEffect = 1, Unit = "asaltos", DurationMinutes = 40,
                ResultRule = "Vale la decisión que se anuncia al terminar la pelea, aunque otro día la cambien."
            },
            new SportProfile
            {
                Code = "tennis", Name = "Tenis", Family = SportFamily.Sets, BestOf = 3, RatingEffect = 0.62, Unit = "sets", DurationMinutes = 120,
                ResultRule = "Vale el resultado en sets. El súper desempate cuenta como un set."
            },
            new SportProfile
            {
                Code = "volleyball", Name = "Voleibol", Family = SportFamily.Sets, BestOf = 5, HomeAdvantage = 0.02, RatingEffect = 0.5, Unit = "sets", DurationMinutes = 120,
                ResultRule = "Vale el resultado en sets. El set de oro no cuenta."
            },
            new SportProfile
            {
                Code = "domino", Name = "Dominó", Family = SportFamily.Sets, BestOf = 3, RatingEffect = 0.6, Unit = "partidas", DurationMinutes = 90,
                ResultRule = "Vale el resultado en partidas ganadas."
            },
            new SportProfile
            {
                Code = "esports", Name = "Videojuegos", Family = SportFamily.Sets, BestOf = 3, RatingEffect = 0.62, Unit = "mapas", DurationMinutes = 120,
                ResultRule = "Vale el resultado en mapas."
            },
            new SportProfile
            {
                Code = "hockey", Name = "Hockey sobre hielo", Family = SportFamily.Points, Distribution = ScoreDistribution.Poisson,
                Mean = 3.05, HomeAdvantage = 0.2, RatingEffect = 2.4, HalfShare = 0.33, Unit = "goles", WinnerName = "A ganar",
                HandicapName = "Puck line", HalfName = "Primer período", DurationMinutes = 150, Periods = 3, OfficialPeriods = 3, EarlyPayoutLead = 3,
                PeriodUnit = "períodos",
                ResultRule = "Vale el marcador final. La prórroga y los penales cuentan: quien gana la tanda suma un gol."
            },
            new SportProfile
            {
                Code = "softball", Name = "Softbol", Family = SportFamily.Runs, Distribution = ScoreDistribution.NegativeBinomial,
                Mean = 5.5, Dispersion = 3, HomeAdvantage = 0.1, RatingEffect = 6.5, HalfShare = 0.43, PeriodShare = 0.15, Unit = "carreras",
                WinnerName = "A ganar", HandicapName = "Run line", HalfName = "Primeras 3 entradas", PeriodName = "Primera entrada", DurationMinutes = 120,
                Periods = 7, OfficialPeriods = 5, EarlyPayoutLead = 5,
                PeriodUnit = "entradas",
                ResultRule = "Vale el marcador final. Las entradas extra cuentan."
            },
            new SportProfile
            {
                Code = "padel", Name = "Pádel", Family = SportFamily.Sets, BestOf = 3, RatingEffect = 0.62, Unit = "sets", DurationMinutes = 90,
                ResultRule = "Vale el resultado en sets. El súper desempate cuenta como un set."
            },
            new SportProfile
            {
                Code = "chess", Name = "Ajedrez", Family = SportFamily.Goals, Distribution = ScoreDistribution.Poisson,
                Mean = 0.8, RatingEffect = 1.2, Unit = "puntos", ResultOnly = true, DurationMinutes = 180,
                ResultRule = "Vale el resultado de la partida. Los desempates rápidos no cuentan."
            },
            new SportProfile
            {
                Code = HorseRacing, Name = "Hípica", Family = SportFamily.Race, RatingEffect = 1, Places = new[] { 2, 3 }, Margin = 0.16m,
                Unit = "cuerpos", DurationMinutes = 5, LiveDelaySeconds = 0,
                ResultRule = "Vale la llegada oficial, la que se publica después de resolver los reclamos."
            },
            new SportProfile
            {
                Code = FormulaOne, Name = "Fórmula 1", Family = SportFamily.Race, RatingEffect = 1.4, Places = new[] { 3, 6, 10 }, Margin = 0.12m,
                Unit = "vueltas", DurationMinutes = 120,
                ResultRule = "Vale la primera clasificación oficial de la carrera. Las sanciones que se anuncien después no cambian las jugadas."
            },
            new SportProfile
            {
                Code = "motorsport", Name = "Automovilismo y motos", Family = SportFamily.Race, RatingEffect = 1.2, Places = new[] { 3, 10 }, Margin = 0.14m,
                Unit = "vueltas", DurationMinutes = 150,
                ResultRule = "Vale la primera clasificación oficial de la carrera. Las sanciones que se anuncien después no cambian las jugadas."
            },
            new SportProfile
            {
                Code = "cycling", Name = "Ciclismo", Family = SportFamily.Race, RatingEffect = 1.1, Places = new[] { 3, 10 }, Margin = 0.15m,
                Unit = "kilómetros", DurationMinutes = 240,
                ResultRule = "Vale la clasificación oficial del día de la carrera o de la etapa."
            },
            new SportProfile
            {
                Code = "athletics", Name = "Atletismo", Family = SportFamily.Race, RatingEffect = 1.5, Places = new[] { 3 }, Margin = 0.12m,
                Unit = "metros", DurationMinutes = 10,
                ResultRule = "Vale la primera clasificación oficial de la prueba."
            },
            new SportProfile
            {
                Code = "swimming", Name = "Natación", Family = SportFamily.Race, RatingEffect = 1.5, Places = new[] { 3 }, Margin = 0.12m,
                Unit = "metros", DurationMinutes = 10,
                ResultRule = "Vale la primera clasificación oficial de la prueba."
            },
            new SportProfile
            {
                Code = "golf", Name = "Golf", Family = SportFamily.Race, RatingEffect = 0.7, Places = new[] { 5, 10, 20 }, Margin = 0.16m,
                Unit = "golpes", DurationMinutes = 5000,
                ResultRule = "Vale la clasificación final del torneo. El desempate cuenta para decidir quién gana."
            },
            new SportProfile
            {
                Code = "other", Name = "Otros duelos", Family = SportFamily.Fight, BestOf = 1, RatingEffect = 1, Unit = "puntos", DurationMinutes = 120,
                ResultRule = "Vale el resultado que anuncia quien organiza el evento."
            },
            new SportProfile
            {
                Code = "contest", Name = "Concursos y votaciones", Family = SportFamily.Race, RatingEffect = 1, Places = new[] { 3 }, Margin = 0.12m,
                Unit = "votos", DurationMinutes = 180,
                ResultRule = "Vale el resultado que anuncia la organización."
            }
        };

        public static SportProfile Get(string code) => All.FirstOrDefault(p => p.Code == code) ?? All.First(p => p.Code == "other");
    }
}
