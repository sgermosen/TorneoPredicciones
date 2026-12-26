namespace CompeTournament.Backend.Models
{
    using System.Collections.Generic;

    public class BoardGame
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Competition { get; set; }

        public string When { get; set; }

        public bool Live { get; set; }

        public List<BoardLine> Lines { get; set; } = new List<BoardLine>();
    }
}
