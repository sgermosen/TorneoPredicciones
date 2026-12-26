namespace CompeTournament.Shared.Sportsbook
{
    using CompeTournament.Shared.Betting;

    public class SelectionDto
    {
        public int Id { get; set; }

        public string Code { get; set; }

        public string Name { get; set; }

        public decimal? Line { get; set; }

        public decimal Odds { get; set; }

        public decimal? PreviousOdds { get; set; }

        public decimal Probability { get; set; }

        public bool Active { get; set; }

        public LegStatus Result { get; set; }

        public int? EntrantId { get; set; }
    }
}
