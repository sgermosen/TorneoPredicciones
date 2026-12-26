namespace CompeTournament.Backend.Data.Entities
{
    using CompeTournament.Shared.Bets;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    public class Bet
    {
        public int Id { get; set; }

        [Required]
        [StringLength(12)]
        public string Code { get; set; }

        [Required]
        [StringLength(450)]
        public string ApplicationUserId { get; set; }

        [ForeignKey("ApplicationUserId")]
        public ApplicationUser ApplicationUser { get; set; }

        [Required]
        [StringLength(64)]
        public string RequestId { get; set; }

        public int WalletId { get; set; }

        [ForeignKey("WalletId")]
        public Wallet Wallet { get; set; }

        public int? GroupId { get; set; }

        [ForeignKey("GroupId")]
        public Group Group { get; set; }

        public int? ContestEntryId { get; set; }

        public BetKind Kind { get; set; }

        [StringLength(60)]
        public string Folds { get; set; }

        public int Lines { get; set; }

        public long StakePerLine { get; set; }

        public long Stake { get; set; }

        [Column(TypeName = "decimal(18,6)")]
        public decimal Odds { get; set; }

        [Column(TypeName = "decimal(6,2)")]
        public decimal BoostPercent { get; set; }

        [Column(TypeName = "decimal(4,1)")]
        public decimal TeaserPoints { get; set; }

        public bool ContinueOnTie { get; set; }

        public long PotentialPayout { get; set; }

        public long MaxPayout { get; set; }

        [Column(TypeName = "decimal(9,6)")]
        public decimal ActiveShare { get; set; } = 1m;

        public long SettledPayout { get; set; }

        public long CashedOut { get; set; }

        public long? AutoCashOutAt { get; set; }

        public BetStatus Status { get; set; }

        public VoucherKind? VoucherKind { get; set; }

        public long VoucherValue { get; set; }

        public bool IsLive { get; set; }

        public bool IsShared { get; set; }

        public int? CopiedFromBetId { get; set; }

        [ForeignKey("CopiedFromBetId")]
        public Bet CopiedFromBet { get; set; }

        public DateTime PlacedAt { get; set; }

        public DateTime? SettledAt { get; set; }

        public int SettlementCount { get; set; }

        [ConcurrencyCheck]
        public int Version { get; set; }

        public ICollection<BetLeg> Legs { get; set; }

        [NotMapped]
        public long Payout => CashedOut + SettledPayout;
    }
}
