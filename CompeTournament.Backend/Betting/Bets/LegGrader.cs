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
            var sportEvent = leg.SportEvent;
            var outcome = _markets.OutcomeFor(sportEvent, leg.Selection.Market, leg.Selection, leg.Line);
            if (outcome.Status == LegStatus.Open)
            {
                return outcome;
            }

            var isLate = !leg.IsLive && sportEvent.StartedAt != null && bet.PlacedAt > sportEvent.StartedAt;
            var changedStarter = leg.ListedStarters != null && leg.ListedStarters != $"{sportEvent.HomeStarter}|{sportEvent.AwayStarter}";
            return isLate || changedStarter ? LegOutcome.Void : outcome;
        }
    }
}
