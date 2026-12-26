namespace CompeTournament.Backend.Betting.Pricing
{
    using System.Collections.Generic;

    public class ClosedMarket
    {
        public ClosedMarket(IReadOnlyList<decimal> odds, int winner)
        {
            Probabilities = MarketMargin.Remove(odds);
            Winner = winner;
        }

        public IReadOnlyList<decimal> Probabilities { get; }

        public int Winner { get; }
    }
}
