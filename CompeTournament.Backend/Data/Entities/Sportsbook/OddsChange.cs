namespace CompeTournament.Backend.Data.Entities
{
    using System;
    using System.ComponentModel.DataAnnotations.Schema;

    public class OddsChange
    {
        public long Id { get; set; }

        public int SelectionId { get; set; }

        [ForeignKey("SelectionId")]
        public Selection Selection { get; set; }

        [Column(TypeName = "decimal(12,6)")]
        public decimal Odds { get; set; }

        public DateTime ChangedAt { get; set; }
    }
}
