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

        public EntrantStatus Status { get; set; }

        public int? Position { get; set; }

        public DateTime? ScratchedAt { get; set; }

        public int Deduction { get; set; }
    }
}
