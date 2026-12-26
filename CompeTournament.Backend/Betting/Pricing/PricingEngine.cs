namespace CompeTournament.Backend.Betting.Pricing
{
    using CompeTournament.Backend.Betting.Catalog;
    using CompeTournament.Backend.Betting.Settlement;
    using CompeTournament.Backend.Data.Entities;
    using CompeTournament.Shared.Sportsbook;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class PricingEngine
    {
        public const double ExposureSensitivity = 0.00002;

        private const decimal DecidedProbability = 0.985m;

        public List<Selection> Price(SportEvent sportEvent, SportProfile profile, IReadOnlyDictionary<int, long> houseResults = null)
        {
            var changed = new List<Selection>();
            var markets = sportEvent.Markets
                .Where(m => !m.ManualOdds && m.Type != MarketType.Builder && (m.Status == MarketStatus.Open || m.Status == MarketStatus.Suspended))
                .ToList();

            var probabilities = sportEvent.Format == EventFormat.Field
                ? RaceProbabilities(sportEvent, profile)
                : ScoreProbabilities(sportEvent, profile);

            foreach (var market in markets)
            {
                var selections = market.Selections.Where(s => s.Active).OrderBy(s => s.Order).ToList();
                var fair = selections.Select(s => probabilities(market, s)).ToList();
                var weighted = Shade(fair, selections, houseResults);
                var margin = Margin(profile, market, selections.Count);

                for (var i = 0; i < selections.Count; i++)
                {
                    selections[i].Probability = Math.Round((decimal)fair[i], 8);
                    if (Update(selections[i], MarketMargin.Apply((decimal)weighted[i], margin, selections.Count)))
                    {
                        changed.Add(selections[i]);
                    }
                }
            }

            return changed;
        }

        public static bool IsDecided(Market market) =>
            market.Selections.Any(s => s.Active && s.Probability > DecidedProbability);

        public static EventState StateOf(SportEvent sportEvent)
        {
            return new EventState
            {
                HomeRating = sportEvent.Home?.Rating ?? EloRating.Initial,
                AwayRating = sportEvent.Away?.Rating ?? EloRating.Initial,
                HomeScore = sportEvent.HomeScore ?? 0,
                AwayScore = sportEvent.AwayScore ?? 0,
                Progress = sportEvent.Progress,
                Neutral = sportEvent.GroupId != null
            };
        }

        public static double[] WinProbabilities(IReadOnlyCollection<EventEntrant> runners, SportProfile profile)
        {
            return RaceModel.WinProbabilities(runners
                .Select(r => EloRating.Steps(r.Competitor.Rating - EloRating.Initial) * Math.Log(10) * profile.RatingEffect)
                .ToList());
        }

        private static bool Update(Selection selection, decimal odds)
        {
            if (selection.Odds == odds)
            {
                return false;
            }

            if (selection.OpeningOdds == 0)
            {
                selection.OpeningOdds = odds;
            }
            else
            {
                selection.PreviousOdds = selection.Odds;
            }

            selection.Odds = odds;
            return true;
        }

        private static List<double> Shade(List<double> fair, List<Selection> selections, IReadOnlyDictionary<int, long> houseResults)
        {
            if (houseResults == null || !selections.Any(s => houseResults.ContainsKey(s.Id)))
            {
                return fair;
            }

            var weights = fair
                .Select((p, i) => p * Math.Exp(-ExposureSensitivity * houseResults.GetValueOrDefault(selections[i].Id)))
                .ToList();
            var scale = fair.Sum() / weights.Sum();
            return weights.Select(w => Math.Min(w * scale, 0.99)).ToList();
        }

        private static decimal Margin(SportProfile profile, Market market, int outcomes)
        {
            var margin = market.Type switch
            {
                MarketType.MatchResult => profile.Margin * 1.3m,
                MarketType.CorrectScore => 0.16m,
                MarketType.TopFinish => profile.Margin * market.Places,
                MarketType.Matchup => 0.05m,
                _ => profile.Margin
            };

            return market.Period == MarketPeriod.FullTime ? margin : margin + 0.01m;
        }

        private static Func<Market, Selection, double> ScoreProbabilities(SportEvent sportEvent, SportProfile profile)
        {
            var state = StateOf(sportEvent);
            var grids = new Dictionary<MarketPeriod, ScoreGrid>();

            return (market, selection) =>
            {
                if (!grids.TryGetValue(market.Period, out var grid))
                {
                    grid = EventModel.Build(profile, state, market.Period);
                    grids[market.Period] = grid;
                }

                var odds = grid.FairOdds((h, a) => MarketRules.Evaluate(market.Type, selection.Code, selection.Line, h, a));
                return (double)(1m / odds);
            };
        }

        private static Func<Market, Selection, double> RaceProbabilities(SportEvent sportEvent, SportProfile profile)
        {
            var runners = sportEvent.Entrants.Where(e => e.Status == EntrantStatus.Active && !e.Excluded).OrderBy(e => e.Number).ToList();
            var win = WinProbabilities(runners, profile);
            var places = new Dictionary<int, double[]>();

            double Win(EventEntrant entrant) => win[runners.IndexOf(entrant)];

            return (market, selection) =>
            {
                if (market.Type == MarketType.Matchup)
                {
                    var rivals = market.Selections.Where(s => s.Active).Sum(s => Win(s.Entrant));
                    return Win(selection.Entrant) / rivals;
                }

                if (market.Type == MarketType.RaceWinner)
                {
                    return Win(selection.Entrant);
                }

                if (!places.TryGetValue(market.Places, out var finish))
                {
                    finish = RaceModel.TopFinish(win, market.Places);
                    places[market.Places] = finish;
                }

                return finish[runners.IndexOf(selection.Entrant)];
            };
        }
    }
}
