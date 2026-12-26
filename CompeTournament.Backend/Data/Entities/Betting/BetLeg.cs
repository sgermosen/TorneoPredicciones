namespace CompeTournament.Backend.Data.Entities
{
    using CompeTournament.Shared.Betting;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    public class BetLeg
    {
        public int Id { get; set; }

        public int BetId { get; set; }

        [ForeignKey("BetId")]
        public Bet Bet { get; set; }

        public int Order { get; set; }

        public int SelectionId { get; set; }

        [ForeignKey("SelectionId")]
        public Selection Selection { get; set; }

        public int SportEventId { get; set; }

        [ForeignKey("SportEventId")]
        public SportEvent SportEvent { get; set; }

        [Column(TypeName = "decimal(12,6)")]
        public decimal Odds { get; set; }

        [Column(TypeName = "decimal(8,2)")]
        public decimal? Line { get; set; }

        public bool IsBanker { get; set; }

        public bool IsLive { get; set; }

        public LegStatus Status { get; set; }

        [Column(TypeName = "decimal(9,6)")]
        public decimal Share { get; set; } = 1m;

        public int Deduction { get; set; }

        public bool EarlyPaid { get; set; }

        [StringLength(130)]
        public string ListedStarters { get; set; }

        [Required]
        [StringLength(200)]
        public string EventName { get; set; }

        [Required]
        [StringLength(200)]
        public string MarketName { get; set; }

        [Required]
        [StringLength(300)]
        public string SelectionName { get; set; }
    }
}
