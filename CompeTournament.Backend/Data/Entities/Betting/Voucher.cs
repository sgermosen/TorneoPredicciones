namespace CompeTournament.Backend.Data.Entities
{
    using CompeTournament.Shared.Bets;
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    public class Voucher
    {
        public int Id { get; set; }

        [Required]
        [StringLength(450)]
        public string ApplicationUserId { get; set; }

        [ForeignKey("ApplicationUserId")]
        public ApplicationUser ApplicationUser { get; set; }

        public VoucherKind Kind { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Column(TypeName = "decimal(12,2)")]
        public decimal Value { get; set; }

        [Column(TypeName = "decimal(12,6)")]
        public decimal MinOdds { get; set; }

        public int MinLegs { get; set; }

        public long MaxStake { get; set; }

        [StringLength(100)]
        public string IdempotencyKey { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime ExpiresAt { get; set; }

        public DateTime? UsedAt { get; set; }

        public int? BetId { get; set; }

        [ForeignKey("BetId")]
        public Bet Bet { get; set; }

        [ConcurrencyCheck]
        public int Version { get; set; }
    }
}
