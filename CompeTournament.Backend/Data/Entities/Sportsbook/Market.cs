namespace CompeTournament.Backend.Data.Entities
{
    using CompeTournament.Shared.Sportsbook;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    public class Market
    {
        public int Id { get; set; }

        public int SportEventId { get; set; }

        [ForeignKey("SportEventId")]
        public SportEvent SportEvent { get; set; }

        public MarketType Type { get; set; }

        public MarketPeriod Period { get; set; }

        [Required]
        [StringLength(120)]
        public string Name { get; set; }

        [Column(TypeName = "decimal(8,2)")]
        public decimal? Line { get; set; }

        public int Places { get; set; }

        public MarketStatus Status { get; set; }

        [StringLength(100)]
        public string SuspendReason { get; set; }

        public bool IsMain { get; set; }

        public bool ManualOdds { get; set; }

        public int Order { get; set; }

        public DateTime? SettledAt { get; set; }

        public ICollection<Selection> Selections { get; set; }
    }
}
