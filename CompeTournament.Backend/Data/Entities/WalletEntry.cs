namespace CompeTournament.Backend.Data.Entities
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    public class WalletEntry
    {
        public long Id { get; set; }

        public int WalletId { get; set; }

        [ForeignKey("WalletId")]
        public Wallet Wallet { get; set; }

        public long Amount { get; set; }

        public long BalanceAfter { get; set; }

        [Required]
        [StringLength(30)]
        public string Reason { get; set; }

        [StringLength(200)]
        public string Description { get; set; }

        [StringLength(60)]
        public string Reference { get; set; }

        [StringLength(100)]
        public string IdempotencyKey { get; set; }

        public DateTime CreatedAt { get; set; }

        [StringLength(450)]
        public string CreatedBy { get; set; }
    }
}
