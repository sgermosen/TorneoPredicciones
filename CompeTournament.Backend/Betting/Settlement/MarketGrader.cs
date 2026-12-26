namespace CompeTournament.Backend.Betting.Settlement
{
    using CompeTournament.Backend.Betting.Catalog;
    using CompeTournament.Backend.Data.Entities;
    using CompeTournament.Shared.Betting;
    using CompeTournament.Shared.Sportsbook;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class MarketGrader
    {
        public void Grade(SportEvent sportEvent, DateTime now)
        {
            var pending = sportEvent.Markets.Where(m => m.Type != MarketType.Special && m.Type != MarketType.Builder && m.Status != MarketStatus.Void);
            foreach (var market in pending)
            {
                var outcome = sportEvent.Format == EventFormat.Field ? GradeRace(sportEvent, market) : GradeScore(sportEvent, market);
                Apply(market, outcome, now);
            }

            var byId = sportEvent.Markets.SelectMany(m => m.Selections).Where(s => s.Id != 0).ToDictionary(s => s.Id);
            foreach (var market in sportEvent.Markets.Where(m => m.Type == MarketType.Builder && m.Status != MarketStatus.Void))
            {
                Apply(market, s => Combine(BuilderCode.Parse(s.Code).Select(id => byId.TryGetValue(id, out var part) ? OutcomeOf(part) : LegOutcome.Void)), now);
            }
        }

        public bool GradePeriods(SportEvent sportEvent, DateTime now)
        {
            var finished = sportEvent.Markets
                .Where(m => m.Status == MarketStatus.Closed)
                .Where(m => (m.Period == MarketPeriod.FirstHalf && sportEvent.HalfHomeScore != null && sportEvent.HalfAwayScore != null)
                    || (m.Period == MarketPeriod.FirstPeriod && sportEvent.FirstHomeScore != null && sportEvent.FirstAwayScore != null))
                .ToList();
            foreach (var market in finished)
            {
                Apply(market, GradeScore(sportEvent, market), now);
            }

            return finished.Count > 0;
        }

        public LegOutcome OutcomeFor(SportEvent sportEvent, Market market, Selection selection, decimal? line)
        {
            if (line == selection.Line || market.Status != MarketStatus.Settled)
            {
                return market.Status == MarketStatus.Settled || market.Status == MarketStatus.Void ? OutcomeOf(selection) : LegOutcome.Open;
            }

            return sportEvent.HomeScore == null || sportEvent.AwayScore == null
                ? LegOutcome.Void
                : Evaluate(sportEvent, market, selection.Code, line, sportEvent.HomeScore.Value, sportEvent.AwayScore.Value);
        }

        public void GradeSpecial(Market market, IReadOnlyCollection<int> winners, DateTime now)
        {
            Apply(market, s => winners.Contains(s.Id) ? LegOutcome.DeadHeat(1, winners.Count) : LegOutcome.Lost, now);
        }

        public void Void(Market market, DateTime now)
        {
            Apply(market, _ => LegOutcome.Void, now);
            market.Status = MarketStatus.Void;
        }

        public static List<EntrantResult> RaceResults(SportEvent sportEvent)
        {
            var excluded = sportEvent.Entrants.Where(e => e.Excluded && e.Position != null).Select(e => e.Position.Value).ToList();
            return sportEvent.Entrants
                .Where(e => !e.Excluded)
                .Select(e => new EntrantResult
                {
                    EntrantId = e.Id,
                    Status = e.Status,
                    Position = e.Position - excluded.Count(p => p < e.Position)
                })
                .ToList();
        }

        public static LegOutcome OutcomeOf(Selection selection) => new LegOutcome(selection.Result, selection.ResultShare);

        public static LegOutcome Combine(IEnumerable<LegOutcome> parts)
        {
            var outcomes = parts.ToList();
            if (outcomes.Any(o => o.Status == LegStatus.Lost))
            {
                return LegOutcome.Lost;
            }

            if (outcomes.Any(o => o.Status == LegStatus.Open))
            {
                return LegOutcome.Open;
            }

            return outcomes.All(o => o.Status == LegStatus.Won) ? LegOutcome.Won : LegOutcome.Void;
        }

        private static void Apply(Market market, Func<Selection, LegOutcome> grade, DateTime now)
        {
            foreach (var selection in market.Selections)
            {
                var outcome = grade(selection);
                selection.Result = outcome.Status;
                selection.ResultShare = outcome.Share;
            }

            market.Status = MarketStatus.Settled;
            market.SettledAt = now;
        }

        private static Func<Selection, LegOutcome> GradeScore(SportEvent sportEvent, Market market)
        {
            var (home, away) = market.Period switch
            {
                MarketPeriod.FirstHalf => (sportEvent.HalfHomeScore, sportEvent.HalfAwayScore),
                MarketPeriod.FirstPeriod => (sportEvent.FirstHomeScore, sportEvent.FirstAwayScore),
                _ => (sportEvent.HomeScore, sportEvent.AwayScore)
            };

            if (home == null || away == null)
            {
                return _ => LegOutcome.Void;
            }

            return s => Evaluate(sportEvent, market, s.Code, s.Line, home.Value, away.Value);
        }

        private static LegOutcome Evaluate(SportEvent sportEvent, Market market, string code, decimal? line, int home, int away)
        {
            return IsOfficial(sportEvent, market)
                ? MarketRules.Evaluate(market.Type, code, line, home, away)
                : UnfinishedGame.Evaluate(SportProfiles.Get(sportEvent.Competition.Sport.Code), market.Type, code, line, home, away);
        }

        public static bool IsOfficial(SportEvent sportEvent, Market market)
        {
            var profile = SportProfiles.Get(sportEvent.Competition.Sport.Code);
            switch (market.Period)
            {
                case MarketPeriod.FirstHalf:
                    return sportEvent.HalfHomeScore != null && sportEvent.HalfAwayScore != null;
                case MarketPeriod.FirstPeriod:
                    return sportEvent.FirstHomeScore != null && sportEvent.FirstAwayScore != null;
            }

            if (profile.Family == SportFamily.Sets)
            {
                return Math.Max(sportEvent.HomeScore ?? 0, sportEvent.AwayScore ?? 0) >= profile.SetsToWin;
            }

            var needed = market.Type == MarketType.Winner ? profile.OfficialPeriods : profile.Periods;
            return sportEvent.PeriodsPlayed == null || sportEvent.PeriodsPlayed >= needed;
        }

        private static Func<Selection, LegOutcome> GradeRace(SportEvent sportEvent, Market market)
        {
            var results = RaceResults(sportEvent);
            var entrants = market.Selections.Where(s => s.EntrantId != null).Select(s => s.EntrantId.Value).ToList();

            return s => RaceRules.Evaluate(market.Type, s.EntrantId ?? 0, market.Places, entrants, results);
        }
    }
}
