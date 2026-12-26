namespace CompeTournament.Shared.Tournaments
{
    using System;

    public class CreditTransactionDto
    {
        public long Id { get; set; }

        public long Amount { get; set; }

        public long BalanceAfter { get; set; }

        public string Reason { get; set; }

        public DateTime? CreatedAt { get; set; }
    }
}
