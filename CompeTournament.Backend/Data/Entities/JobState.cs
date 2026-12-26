namespace CompeTournament.Backend.Data.Entities
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class JobState
    {
        [Key]
        [StringLength(60)]
        public string Name { get; set; }

        [StringLength(100)]
        public string Owner { get; set; }

        public DateTime LeasedUntil { get; set; }

        public DateTime? StartedAt { get; set; }

        public DateTime? FinishedAt { get; set; }

        [StringLength(500)]
        public string LastError { get; set; }

        public long Runs { get; set; }

        public long Failures { get; set; }
    }
}
