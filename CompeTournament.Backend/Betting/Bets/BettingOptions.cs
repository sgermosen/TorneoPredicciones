namespace CompeTournament.Backend.Betting.Bets
{
    public class BettingOptions
    {
        public long MinStake { get; set; } = 10;

        public long MaxStake { get; set; } = 50000;

        public long MaxPayout { get; set; } = 1000000;

        public int MaxLegs { get; set; } = 15;

        public int MaxLines { get; set; } = 500;

        public int CancelMinutes { get; set; } = 5;

        public int LiveDelaySeconds { get; set; } = 4;

        public decimal CashOutMargin { get; set; } = 4;
    }
}
