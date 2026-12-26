namespace CompeTournament.Backend.Data.Entities
{
    using CompeTournament.Shared.Sportsbook;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class Sport
    {
        public int Id { get; set; }

        [Required]
        [StringLength(30)]
        public string Code { get; set; }

        [Required]
        [StringLength(60)]
        public string Name { get; set; }

        [StringLength(30)]
        public string Icon { get; set; }

        public EventFormat Format { get; set; }

        public int Order { get; set; }

        public bool Active { get; set; }

        public ICollection<Competition> Competitions { get; set; }
    }
}
