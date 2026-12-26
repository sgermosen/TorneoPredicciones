namespace CompeTournament.Backend.Data.Entities
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    public class AuditEvent
    {
        public long Id { get; set; }

        public DateTime OccurredAt { get; set; }

        [StringLength(450)]
        public string ApplicationUserId { get; set; }

        [ForeignKey("ApplicationUserId")]
        public ApplicationUser ApplicationUser { get; set; }

        [Required]
        [StringLength(60)]
        public string Action { get; set; }

        [Required]
        [StringLength(60)]
        public string Entity { get; set; }

        [Required]
        [StringLength(60)]
        public string EntityId { get; set; }

        [StringLength(2000)]
        public string Detail { get; set; }

        [StringLength(45)]
        public string IpAddress { get; set; }

        [Required]
        [StringLength(64)]
        public string PreviousHash { get; set; }

        [Required]
        [StringLength(64)]
        public string Hash { get; set; }
    }
}
