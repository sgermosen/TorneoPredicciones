namespace CompeTournament.Shared.Sportsbook
{
    public class CompetitionDto
    {
        public int Id { get; set; }

        public string SportCode { get; set; }

        public string Name { get; set; }

        public string Country { get; set; }

        public bool IsVirtual { get; set; }

        public int Events { get; set; }
    }
}
