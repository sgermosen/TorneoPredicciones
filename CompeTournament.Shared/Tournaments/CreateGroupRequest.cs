namespace CompeTournament.Shared.Tournaments
{
    using CompeTournament.Shared.Groups;
    using System.ComponentModel.DataAnnotations;

    public class CreateGroupRequest
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(500)]
        public string Requirements { get; set; }

        public int TournamentTypeId { get; set; }

        public bool? IsPublic { get; set; }

        public GroupJoinMode JoinMode { get; set; }

        public bool? CreditsEnabled { get; set; }

        public int? InitialCredits { get; set; }

        public int? PredictionCost { get; set; }

        [Range(0, 1440)]
        public int? PredictionCutoffMinutes { get; set; }
    }
}
