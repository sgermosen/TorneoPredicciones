namespace CompeTournament.Shared.Sportsbook
{
    public class EntrantDto
    {
        public int Id { get; set; }

        public int Number { get; set; }

        public string Name { get; set; }

        public string Detail { get; set; }

        public string Color { get; set; }

        public string Jockey { get; set; }

        public string Trainer { get; set; }

        public decimal? Weight { get; set; }

        public int? Gate { get; set; }

        public string Equipment { get; set; }

        public string Interest { get; set; }

        public bool Excluded { get; set; }

        public EntrantStatus Status { get; set; }

        public int? Position { get; set; }
    }
}
