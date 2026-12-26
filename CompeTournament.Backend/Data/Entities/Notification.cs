using CompeTournament.Backend.Helpers;
using CompeTournament.Shared.Notifications;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CompeTournament.Backend.Data.Entities
{
    public class Notification : AuditEntity
    {
        public string ApplicationUserId { get; set; }

        [ForeignKey("ApplicationUserId")]
        public ApplicationUser ApplicationUser { get; set; }

        public NotificationCategory Category { get; set; }

        [StringLength(300)]
        public string Body { get; set; }

        [StringLength(200)]
        public string Link { get; set; }

        public DateTime? ReadAt { get; set; }
    }
}
