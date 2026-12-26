namespace CompeTournament.Shared.Bets
{
    using System;

    public class VoucherDto
    {
        public int Id { get; set; }

        public VoucherKind Kind { get; set; }

        public string Name { get; set; }

        public decimal Value { get; set; }

        public decimal MinOdds { get; set; }

        public int MinLegs { get; set; }

        public long MaxStake { get; set; }

        public DateTime ExpiresAt { get; set; }
    }
}
