namespace CompeTournament.Backend.Data.Entities
{
    using CompeTournament.Shared.Sportsbook;
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    public class Favorite
    {
        public int Id { get; set; }

        [Required]
        public string ApplicationUserId { get; set; }

        [ForeignKey("ApplicationUserId")]
        public ApplicationUser ApplicationUser { get; set; }

        public FavoriteKind Kind { get; set; }

        [Required]
        [StringLength(30)]
        public string Key { get; set; }

        [Required]
        [StringLength(120)]
        public string Name { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
