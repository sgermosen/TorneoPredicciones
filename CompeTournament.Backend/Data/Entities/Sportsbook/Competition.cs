namespace CompeTournament.Backend.Data.Entities
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    public class Competition
    {
        public int Id { get; set; }

        public int SportId { get; set; }

        [ForeignKey("SportId")]
        public Sport Sport { get; set; }

        public int? GroupId { get; set; }

        [ForeignKey("GroupId")]
        public Group Group { get; set; }

        [Required]
        [StringLength(120)]
        public string Name { get; set; }

        [StringLength(60)]
        public string Country { get; set; }

        [StringLength(20)]
        public string Provider { get; set; }

        [StringLength(60)]
        public string ExternalId { get; set; }

        public bool IsVirtual { get; set; }

        public int Order { get; set; }

        public bool Active { get; set; }

        public ICollection<Competitor> Competitors { get; set; }

        public ICollection<SportEvent> Events { get; set; }
    }
}
