namespace CompeTournament.Backend.Data.Entities
{
    using CompeTournament.Shared.Sportsbook;
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    public class EventEntrant
    {
        public int Id { get; set; }

        public int SportEventId { get; set; }

        [ForeignKey("SportEventId")]
        public SportEvent SportEvent { get; set; }

        public int CompetitorId { get; set; }

        [ForeignKey("CompetitorId")]
        public Competitor Competitor { get; set; }

        public int Number { get; set; }

        [StringLength(100)]
        public string Detail { get; set; }

        [StringLength(60)]
        public string Jockey { get; set; }

        [StringLength(60)]
        public string Trainer { get; set; }

        [Column(TypeName = "decimal(6,2)")]
        public decimal? Weight { get; set; }

        public int? Gate { get; set; }

        [StringLength(40)]
        public string Equipment { get; set; }

        [StringLength(4)]
        public string Interest { get; set; }

        public bool Excluded { get; set; }

        public EntrantStatus Status { get; set; }

        public int? Position { get; set; }

        public DateTime? ScratchedAt { get; set; }

        public int Deduction { get; set; }
    }
}
