namespace CompeTournament.Backend.Data.Entities
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    public class Competitor
    {
        public int Id { get; set; }

        public int CompetitionId { get; set; }

        [ForeignKey("CompetitionId")]
        public Competition Competition { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(6)]
        public string ShortName { get; set; }

        [StringLength(100)]
        public string Detail { get; set; }

        [StringLength(9)]
        public string Color { get; set; }

        public double Rating { get; set; }

        [StringLength(60)]
        public string ExternalId { get; set; }

        public bool Active { get; set; }
    }
}
