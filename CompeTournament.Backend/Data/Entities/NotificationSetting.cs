namespace CompeTournament.Backend.Data.Entities
{
    using CompeTournament.Shared.Notifications;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    public class NotificationSetting
    {
        [Required]
        [StringLength(450)]
        public string ApplicationUserId { get; set; }

        [ForeignKey("ApplicationUserId")]
        public ApplicationUser ApplicationUser { get; set; }

        public NotificationCategory Category { get; set; }

        public bool Push { get; set; }
    }
}
