namespace CompeTournament.Shared.Sportsbook
{
    public class SportDto
    {
        public string Code { get; set; }

        public string Name { get; set; }

        public string Icon { get; set; }

        public EventFormat Format { get; set; }

        public int Upcoming { get; set; }

        public int Live { get; set; }
    }
}
