namespace CompeTournament.Backend.Betting.Catalog
{
    using CompeTournament.Backend.Betting.Pricing;
    using CompeTournament.Backend.Betting.Settlement;
    using CompeTournament.Backend.Data.Entities;
    using CompeTournament.Shared.Betting;
    using CompeTournament.Shared.Sportsbook;
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;

    public class MarketFactory
    {
        private static readonly CultureInfo Spanish = new CultureInfo("es-DO");

        public List<Market> Create(SportEvent sportEvent, SportProfile profile, EventState state)
        {
            var markets = profile.Family switch
            {
                SportFamily.Race => Race(sportEvent, profile),
                SportFamily.Fight => new List<Market> { Winner(sportEvent, profile) },
                SportFamily.Sets => Sets(sportEvent, profile, state),
                SportFamily.Goals => Goals(sportEvent, profile, state),
                SportFamily.Runs => Runs(sportEvent, profile, state),
                _ => Points(sportEvent, profile, state)
            };

            for (var i = 0; i < markets.Count; i++)
            {
                markets[i].Order = i + 1;
            }

            return markets;
        }

        public Market CreateLine(SportEvent sportEvent, SportProfile profile, MarketType type, MarketPeriod period, decimal line)
        {
            return type == MarketType.Handicap
                ? Handicap(sportEvent, profile, line, period)
                : Total(sportEvent, profile, type, line, period);
        }

        public static decimal BestLine(ScoreGrid grid, MarketType type, decimal center, decimal step)
        {
            var side = type == MarketType.Handicap ? SelectionCodes.Home : SelectionCodes.Over;
            var start = Math.Round(center / step) * step;
            var best = start;
            var bestDistance = decimal.MaxValue;

            for (var offset = -6; offset <= 6; offset++)
            {
                var line = start + offset * step;
                if (type != MarketType.Handicap && line <= 0)
                {
                    continue;
                }

                var odds = grid.FairOdds((h, a) => MarketRules.Evaluate(type, side, line, h, a));
                var distance = Math.Abs(1 / odds - 0.5m);
                if (distance < bestDistance)
                {
                    best = line;
                    bestDistance = distance;
                }
            }

            return best;
        }

        private static List<Market> Race(SportEvent sportEvent, SportProfile profile)
        {
            var runners = sportEvent.Entrants.Where(e => e.Status == EntrantStatus.Active && !e.Excluded).OrderBy(e => e.Number).ToList();
            var markets = new List<Market> { Field(MarketType.RaceWinner, profile.WinnerName, 1, runners, true) };

            foreach (var places in profile.Places.Where(p => p < runners.Count))
            {
                markets.Add(Field(MarketType.TopFinish, places == 3 ? "Podio (entre los 3 primeros)" : $"Entre los {places} primeros", places, runners, false));
            }

            var favourites = runners.OrderByDescending(r => r.Competitor.Rating).Take(8).ToList();
            for (var i = 0; i + 1 < favourites.Count; i += 2)
            {
                var pair = new List<EventEntrant> { favourites[i], favourites[i + 1] };
                markets.Add(Field(MarketType.Matchup, $"Cara a cara: {pair[0].Competitor.Name} o {pair[1].Competitor.Name}", 1, pair, false));
            }

            return markets;
        }

        private static List<Market> Sets(SportEvent sportEvent, SportProfile profile, EventState state)
        {
            var target = profile.BestOf / 2 + 1;
            var home = state.HomeRating >= state.AwayRating;
            var markets = new List<Market>
            {
                Winner(sportEvent, profile),
                Handicap(sportEvent, profile, home ? -1.5m : 1.5m, MarketPeriod.FullTime, true),
                Total(sportEvent, profile, MarketType.Total, target + (profile.BestOf - target) / 2 + 0.5m, MarketPeriod.FullTime, true)
            };

            var exact = Build(MarketType.CorrectScore, $"Resultado exacto en {profile.Unit}");
            for (var lost = 0; lost < target; lost++)
            {
                exact.Selections.Add(Option($"{target}-{lost}", $"{sportEvent.Home.Name} {target}-{lost}", exact));
                exact.Selections.Add(Option($"{lost}-{target}", $"{sportEvent.Away.Name} {target}-{lost}", exact));
            }

            markets.Add(exact);
            return markets;
        }

        private static List<Market> Goals(SportEvent sportEvent, SportProfile profile, EventState state)
        {
            var home = sportEvent.Home.Name;
            var away = sportEvent.Away.Name;
            var markets = new List<Market> { Result(sportEvent, MarketPeriod.FullTime, "Resultado final", true) };

            var doubleChance = Build(MarketType.DoubleChance, "Doble oportunidad");
            doubleChance.Selections.Add(Option(SelectionCodes.HomeOrDraw, $"{home} o empate", doubleChance));
            doubleChance.Selections.Add(Option(SelectionCodes.HomeOrAway, $"{home} o {away}", doubleChance));
            doubleChance.Selections.Add(Option(SelectionCodes.DrawOrAway, $"Empate o {away}", doubleChance));
            markets.Add(doubleChance);
            markets.Add(TwoSides(sportEvent, profile, MarketType.DrawNoBet, "Empate no apuesta"));

            if (profile.ResultOnly)
            {
                return markets;
            }

            var grid = EventModel.Build(profile, state);
            var (homeMean, awayMean) = EventModel.Means(profile, state);
            var handicap = BestLine(grid, MarketType.Handicap, (decimal)(awayMean - homeMean), 0.25m);
            markets.Insert(1, Total(sportEvent, profile, MarketType.Total, 2.5m, MarketPeriod.FullTime, true));
            markets.Insert(2, YesNo(MarketType.BothScore, "Ambos equipos marcan", true));
            markets.Add(Handicap(sportEvent, profile, handicap));
            markets.AddRange(new[] { 1.5m, 3.5m, 4.5m }.Select(line => Total(sportEvent, profile, MarketType.Total, line)));
            markets.Add(Total(sportEvent, profile, MarketType.HomeTotal, homeMean > 1.6 ? 1.5m : 0.5m));
            markets.Add(Total(sportEvent, profile, MarketType.AwayTotal, awayMean > 1.6 ? 1.5m : 0.5m));
            markets.Add(Result(sportEvent, MarketPeriod.FirstHalf, $"{profile.HalfName}: resultado", false));
            markets.Add(Total(sportEvent, profile, MarketType.Total, 0.5m, MarketPeriod.FirstHalf));
            markets.Add(Total(sportEvent, profile, MarketType.Total, 1.5m, MarketPeriod.FirstHalf));
            markets.Add(OddEven(profile));
            markets.Add(CorrectScore());
            return markets;
        }

        private static List<Market> Runs(SportEvent sportEvent, SportProfile profile, EventState state)
        {
            var grid = EventModel.Build(profile, state);
            var half = EventModel.Build(profile, state, MarketPeriod.FirstHalf);
            var (homeMean, awayMean) = EventModel.Means(profile, state);
            var favourite = homeMean >= awayMean ? -1m : 1m;
            var total = BestLine(grid, MarketType.Total, (decimal)(homeMean + awayMean), 0.5m);
            var halfTotal = BestLine(half, MarketType.Total, (decimal)((homeMean + awayMean) * profile.HalfShare), 0.5m);

            return new List<Market>
            {
                Winner(sportEvent, profile),
                Handicap(sportEvent, profile, 1.5m * favourite, MarketPeriod.FullTime, true),
                Total(sportEvent, profile, MarketType.Total, total, MarketPeriod.FullTime, true),
                Named(Handicap(sportEvent, profile, 2.5m * favourite), $"Super {profile.HandicapName.ToLower(Spanish)}"),
                Named(Handicap(sportEvent, profile, -1.5m * favourite), $"{profile.HandicapName} alterno"),
                Total(sportEvent, profile, MarketType.Total, total - 1),
                Total(sportEvent, profile, MarketType.Total, total + 1),
                Total(sportEvent, profile, MarketType.HomeTotal, BestLine(grid, MarketType.HomeTotal, (decimal)homeMean, 0.5m)),
                Total(sportEvent, profile, MarketType.AwayTotal, BestLine(grid, MarketType.AwayTotal, (decimal)awayMean, 0.5m)),
                Winner(sportEvent, profile, MarketPeriod.FirstHalf),
                Handicap(sportEvent, profile, 0.5m * favourite, MarketPeriod.FirstHalf),
                Total(sportEvent, profile, MarketType.Total, halfTotal, MarketPeriod.FirstHalf),
                FirstInning(sportEvent, profile),
                OddEven(profile)
            };
        }

        private static List<Market> Points(SportEvent sportEvent, SportProfile profile, EventState state)
        {
            var grid = EventModel.Build(profile, state);
            var (homeMean, awayMean) = EventModel.Means(profile, state);
            var lowScoring = profile.Mean < 10;
            var spread = lowScoring
                ? (homeMean >= awayMean ? -1.5m : 1.5m)
                : BestLine(grid, MarketType.Handicap, (decimal)(awayMean - homeMean), 0.5m);
            var total = BestLine(grid, MarketType.Total, (decimal)(homeMean + awayMean), 0.5m);
            var step = lowScoring ? 1m : Math.Max(3m, Math.Round((decimal)profile.Dispersion / 2.5m));

            var markets = new List<Market>
            {
                Winner(sportEvent, profile),
                Handicap(sportEvent, profile, spread, MarketPeriod.FullTime, true),
                Total(sportEvent, profile, MarketType.Total, total, MarketPeriod.FullTime, true),
                Handicap(sportEvent, profile, spread - step),
                Handicap(sportEvent, profile, spread + step),
                Total(sportEvent, profile, MarketType.Total, total - step),
                Total(sportEvent, profile, MarketType.Total, total + step),
                Total(sportEvent, profile, MarketType.HomeTotal, BestLine(grid, MarketType.HomeTotal, (decimal)homeMean, 0.5m)),
                Total(sportEvent, profile, MarketType.AwayTotal, BestLine(grid, MarketType.AwayTotal, (decimal)awayMean, 0.5m))
            };

            foreach (var (period, share) in new[] { (MarketPeriod.FirstHalf, profile.HalfShare), (MarketPeriod.FirstPeriod, profile.PeriodShare) })
            {
                if (share <= 0)
                {
                    continue;
                }

                var part = EventModel.Build(profile, state, period);
                markets.Add(Winner(sportEvent, profile, period));
                if (!lowScoring)
                {
                    markets.Add(Handicap(sportEvent, profile, BestLine(part, MarketType.Handicap, (decimal)((awayMean - homeMean) * share), 0.5m), period));
                }

                markets.Add(Total(sportEvent, profile, MarketType.Total, BestLine(part, MarketType.Total, (decimal)((homeMean + awayMean) * share), 0.5m), period));
            }

            markets.Add(OddEven(profile));
            return markets;
        }

        private static Market Winner(SportEvent sportEvent, SportProfile profile, MarketPeriod period = MarketPeriod.FullTime)
        {
            var market = TwoSides(sportEvent, profile, MarketType.Winner, PeriodName(profile, period, profile.WinnerName));
            market.Period = period;
            market.IsMain = period == MarketPeriod.FullTime;
            return market;
        }

        private static Market TwoSides(SportEvent sportEvent, SportProfile profile, MarketType type, string name)
        {
            var market = Build(type, name);
            foreach (var code in SidesOf(profile))
            {
                market.Selections.Add(Option(code, code == SelectionCodes.Home ? sportEvent.Home.Name : sportEvent.Away.Name, market));
            }

            return market;
        }

        private static Market Result(SportEvent sportEvent, MarketPeriod period, string name, bool main)
        {
            var market = Build(MarketType.MatchResult, name);
            market.Period = period;
            market.IsMain = main;
            market.Selections.Add(Option(SelectionCodes.Home, sportEvent.Home.Name, market));
            market.Selections.Add(Option(SelectionCodes.Draw, "Empate", market));
            market.Selections.Add(Option(SelectionCodes.Away, sportEvent.Away.Name, market));
            return market;
        }

        private static Market Handicap(SportEvent sportEvent, SportProfile profile, decimal line, MarketPeriod period = MarketPeriod.FullTime, bool main = false)
        {
            var market = Build(MarketType.Handicap, PeriodName(profile, period, profile.HandicapName));
            market.Period = period;
            market.Line = line;
            market.IsMain = main;

            foreach (var code in SidesOf(profile))
            {
                var isHome = code == SelectionCodes.Home;
                var side = isHome ? line : -line;
                var option = Option(code, $"{(isHome ? sportEvent.Home : sportEvent.Away).Name} {LineText.Signed(side)}", market);
                option.Line = side;
                market.Selections.Add(option);
            }

            return market;
        }

        private static Market Total(SportEvent sportEvent, SportProfile profile, MarketType type, decimal line, MarketPeriod period = MarketPeriod.FullTime, bool main = false)
        {
            var name = type switch
            {
                MarketType.HomeTotal => $"Solo de {sportEvent.Home.Name}",
                MarketType.AwayTotal => $"Solo de {sportEvent.Away.Name}",
                _ => $"{profile.TotalName} de {profile.Unit}"
            };

            var market = Build(type, PeriodName(profile, period, name));
            market.Period = period;
            market.Line = line;
            market.IsMain = main;

            foreach (var (code, label) in new[] { (SelectionCodes.Over, "Más de"), (SelectionCodes.Under, "Menos de") })
            {
                var option = Option(code, $"{label} {LineText.Number(line)}", market);
                option.Line = line;
                market.Selections.Add(option);
            }

            return market;
        }

        private static Market FirstInning(SportEvent sportEvent, SportProfile profile)
        {
            var market = Named(Total(sportEvent, profile, MarketType.Total, 0.5m, MarketPeriod.FirstPeriod), $"¿Anotan en la {profile.PeriodName.ToLower(Spanish)}?");
            market.Selections.First(s => s.Code == SelectionCodes.Over).Name = "Sí";
            market.Selections.First(s => s.Code == SelectionCodes.Under).Name = "No";
            return market;
        }

        private static Market Named(Market market, string name)
        {
            market.Name = name;
            return market;
        }

        private static Market OddEven(SportProfile profile)
        {
            var market = Build(MarketType.OddEven, $"Total de {profile.Unit}: par o impar");
            market.Selections.Add(Option(SelectionCodes.Odd, "Impar", market));
            market.Selections.Add(Option(SelectionCodes.Even, "Par", market));
            return market;
        }

        private static Market YesNo(MarketType type, string name, bool main)
        {
            var market = Build(type, name);
            market.IsMain = main;
            market.Selections.Add(Option(SelectionCodes.Yes, "Sí", market));
            market.Selections.Add(Option(SelectionCodes.No, "No", market));
            return market;
        }

        private static Market CorrectScore()
        {
            var market = Build(MarketType.CorrectScore, "Marcador exacto");
            for (var home = 0; home <= MarketRules.MaxCorrectScore; home++)
            {
                for (var away = 0; away <= MarketRules.MaxCorrectScore; away++)
                {
                    market.Selections.Add(Option($"{home}-{away}", $"{home}-{away}", market));
                }
            }

            market.Selections.Add(Option(SelectionCodes.AnyOther, "Cualquier otro", market));
            return market;
        }

        private static Market Field(MarketType type, string name, int places, IEnumerable<EventEntrant> runners, bool main)
        {
            var market = Build(type, name);
            market.Places = places;
            market.IsMain = main;
            foreach (var runner in runners)
            {
                var option = Option($"E{runner.Number}", runner.Competitor.Name, market);
                option.Entrant = runner;
                market.Selections.Add(option);
            }

            return market;
        }

        private static Market Build(MarketType type, string name)
        {
            return new Market { Type = type, Name = name, Status = MarketStatus.Open, Selections = new List<Selection>() };
        }

        private static Selection Option(string code, string name, Market market)
        {
            return new Selection
            {
                Code = code,
                Name = name,
                Active = true,
                Result = LegStatus.Open,
                ResultShare = 1m,
                Order = market.Selections.Count + 1
            };
        }

        private static string PeriodName(SportProfile profile, MarketPeriod period, string name)
        {
            switch (period)
            {
                case MarketPeriod.FirstHalf:
                    return $"{profile.HalfName}: {name}";
                case MarketPeriod.FirstPeriod:
                    return $"{profile.PeriodName}: {name}";
                default:
                    return name;
            }
        }

        private static string[] SidesOf(SportProfile profile)
        {
            return profile.HomeFirst
                ? new[] { SelectionCodes.Home, SelectionCodes.Away }
                : new[] { SelectionCodes.Away, SelectionCodes.Home };
        }
    }
}
