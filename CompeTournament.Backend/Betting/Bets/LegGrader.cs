namespace CompeTournament.Backend.Betting.Bets
{
    using CompeTournament.Backend.Betting.Settlement;
    using CompeTournament.Backend.Data.Entities;
    using CompeTournament.Shared.Betting;
    using CompeTournament.Shared.Sportsbook;
    using System.Collections.Generic;
    using System.Linq;

    public class LegGrader
    {
        private readonly MarketGrader _markets;

        public LegGrader(MarketGrader markets)
        {
            _markets = markets;
        }

        public void Grade(Bet bet, BetLeg leg, IReadOnlyCollection<EventEntrant> scratched)
        {
            if (leg.EarlyPaid)
            {
                return;
            }

            var outcome = Outcome(bet, leg);
            leg.Status = outcome.Status;
            leg.Share = outcome.Share;

            var type = leg.Selection.Market.Type;
            if (type == MarketType.RaceWinner || type == MarketType.TopFinish)
            {
                leg.Deduction = scratched.Where(e => e.ScratchedAt > bet.PlacedAt && e.Id != leg.Selection.EntrantId).Sum(e => e.Deduction);
            }
        }

        private LegOutcome Outcome(Bet bet, BetLeg leg)
        {
            var outcome = _markets.OutcomeFor(leg.SportEvent, leg.Selection.Market, leg.Selection, leg.Line);
            if (outcome.Status == LegStatus.Open)
            {
                return outcome;
            }

            return IsLate(bet, leg) || HasOtherStarters(leg) ? LegOutcome.Void : outcome;
        }

        public static bool IsLate(Bet bet, BetLeg leg) =>
            !leg.IsLive && leg.SportEvent.StartedAt != null && bet.PlacedAt > leg.SportEvent.StartedAt;

        public static bool HasOtherStarters(BetLeg leg) =>
            leg.ListedStarters != null && leg.ListedStarters != $"{leg.SportEvent.HomeStarter}|{leg.SportEvent.AwayStarter}";
    }
}
