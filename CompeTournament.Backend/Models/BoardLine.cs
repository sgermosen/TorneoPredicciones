namespace CompeTournament.Backend.Models
{
    public class BoardLine
    {
        public string Code { get; set; }

        public string Team { get; set; }

        public string Initials { get; set; }

        public string Color { get; set; }

        public string Ink { get; set; }

        public int? Score { get; set; }

        public string Winner { get; set; }

        public BoardPrice Handicap { get; set; }

        public BoardPrice Total { get; set; }
    }
}
