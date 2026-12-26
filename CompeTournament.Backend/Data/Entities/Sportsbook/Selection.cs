namespace CompeTournament.Backend.Data.Entities
{
    using CompeTournament.Shared.Betting;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    public class Selection
    {
        public int Id { get; set; }

        public int MarketId { get; set; }

        [ForeignKey("MarketId")]
        public Market Market { get; set; }

        [Required]
        [StringLength(100)]
        public string Code { get; set; }

        [Required]
        [StringLength(300)]
        public string Name { get; set; }

        public int? EntrantId { get; set; }

        [ForeignKey("EntrantId")]
        public EventEntrant Entrant { get; set; }

        [Column(TypeName = "decimal(8,2)")]
        public decimal? Line { get; set; }

        [Column(TypeName = "decimal(12,6)")]
        public decimal Odds { get; set; }

        [Column(TypeName = "decimal(12,6)")]
        public decimal OpeningOdds { get; set; }

        [Column(TypeName = "decimal(12,6)")]
        public decimal? PreviousOdds { get; set; }

        [Column(TypeName = "decimal(9,8)")]
        public decimal Probability { get; set; }

        public bool Active { get; set; }

        public LegStatus Result { get; set; }

        [Column(TypeName = "decimal(9,6)")]
        public decimal ResultShare { get; set; }

        public int Order { get; set; }

        public ICollection<OddsChange> History { get; set; }
    }
}
