namespace CompeTournament.Backend.Data.Entities
{
    using CompeTournament.Shared.Sportsbook;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    public class SportEvent
    {
        public int Id { get; set; }

        public int CompetitionId { get; set; }

        [ForeignKey("CompetitionId")]
        public Competition Competition { get; set; }

        public int? GroupId { get; set; }

        [ForeignKey("GroupId")]
        public Group Group { get; set; }

        [Required]
        [StringLength(200)]
        public string Name { get; set; }

        [StringLength(1000)]
        public string SearchText { get; set; }

        public EventFormat Format { get; set; }

        public EventStatus Status { get; set; }

        public DateTime StartsAt { get; set; }

        public DateTime? StartedAt { get; set; }

        [StringLength(100)]
        public string Venue { get; set; }

        [StringLength(60)]
        public string Round { get; set; }

        public int? Distance { get; set; }

        [StringLength(20)]
        public string Surface { get; set; }

        [StringLength(200)]
        public string Conditions { get; set; }

        public int? HomeId { get; set; }

        [ForeignKey("HomeId")]
        public Competitor Home { get; set; }

        public int? AwayId { get; set; }

        [ForeignKey("AwayId")]
        public Competitor Away { get; set; }

        public int? HomeScore { get; set; }

        public int? AwayScore { get; set; }

        public int? HalfHomeScore { get; set; }

        public int? HalfAwayScore { get; set; }

        public int? FirstHomeScore { get; set; }

        public int? FirstAwayScore { get; set; }

        public int? PeriodsPlayed { get; set; }

        [StringLength(60)]
        public string HomeStarter { get; set; }

        [StringLength(60)]
        public string AwayStarter { get; set; }

        [StringLength(30)]
        public string Clock { get; set; }

        public double Progress { get; set; }

        public bool Suspended { get; set; }

        [StringLength(100)]
        public string SuspendReason { get; set; }

        [StringLength(20)]
        public string Provider { get; set; }

        [StringLength(60)]
        public string ExternalId { get; set; }

        public DateTime? SettledAt { get; set; }

        [ConcurrencyCheck]
        public int Version { get; set; }

        [StringLength(450)]
        public string CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; }

        public ICollection<EventEntrant> Entrants { get; set; }

        public ICollection<Market> Markets { get; set; }
    }
}
