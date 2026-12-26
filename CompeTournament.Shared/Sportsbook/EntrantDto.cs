namespace CompeTournament.Shared.Sportsbook
{
    public class EntrantDto
    {
        public int Id { get; set; }

        public int Number { get; set; }

        public string Name { get; set; }

        public string Detail { get; set; }

        public string Color { get; set; }

        public EntrantStatus Status { get; set; }

        public int? Position { get; set; }
    }
}
