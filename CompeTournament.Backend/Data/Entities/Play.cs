namespace CompeTournament.Backend.Data.Entities
{
    using CompeTournament.Shared.Plays;
    using CompeTournament.Shared.Wallets;
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    public class Play
    {
        public long Id { get; set; }

        [Required]
        [StringLength(450)]
        public string ApplicationUserId { get; set; }

        [ForeignKey("ApplicationUserId")]
        public ApplicationUser ApplicationUser { get; set; }

        public PlayProduct Product { get; set; }

        [Required]
        [StringLength(60)]
        public string Reference { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        public WalletKind Wallet { get; set; } = WalletKind.Personal;

        public int ScopeId { get; set; }

        public int? GroupId { get; set; }

        [ForeignKey("GroupId")]
        public Group Group { get; set; }

        public int? SportEventId { get; set; }

        [ForeignKey("SportEventId")]
        public SportEvent SportEvent { get; set; }

        [StringLength(30)]
        public string SportCode { get; set; }

        public long Staked { get; set; }

        public long Returned { get; set; }

        [Column(TypeName = "decimal(18,6)")]
        public decimal Odds { get; set; }

        public int Legs { get; set; } = 1;

        public bool IsLive { get; set; }

        public bool IsVirtual { get; set; }

        public PlayOutcome Outcome { get; set; }

        public DateTime PlacedAt { get; set; }

        public DateTime? ClosedAt { get; set; }

        public int Revision { get; set; }
    }
}
