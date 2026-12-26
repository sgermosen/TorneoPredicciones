namespace CompeTournament.Backend.Models
{
    using System.Collections.Generic;

    public class LandingViewModel
    {
        public string Today { get; set; }

        public long WelcomeGrant { get; set; }

        public List<BoardGame> Board { get; set; } = new List<BoardGame>();

        public List<string> Sports { get; set; } = new List<string>();
    }
}
