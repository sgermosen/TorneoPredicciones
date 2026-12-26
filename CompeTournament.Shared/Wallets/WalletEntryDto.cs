namespace CompeTournament.Shared.Wallets
{
    using System;

    public class WalletEntryDto
    {
        public long Id { get; set; }

        public long Amount { get; set; }

        public long BalanceAfter { get; set; }

        public string Reason { get; set; }

        public string Description { get; set; }

        public string Reference { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
