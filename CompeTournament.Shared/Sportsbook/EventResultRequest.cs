namespace CompeTournament.Shared.Sportsbook
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class EventResultRequest
    {
        [Range(0, 999)]
        public int? HomeScore { get; set; }

        [Range(0, 999)]
        public int? AwayScore { get; set; }

        [Range(0, 999)]
        public int? HalfHomeScore { get; set; }

        [Range(0, 999)]
        public int? HalfAwayScore { get; set; }

        [Range(0, 999)]
        public int? FirstHomeScore { get; set; }

        [Range(0, 999)]
        public int? FirstAwayScore { get; set; }

        [Range(1, 30)]
        public int? PeriodsPlayed { get; set; }

        public List<EntrantResultRequest> Entrants { get; set; } = new List<EntrantResultRequest>();
    }

    public class EntrantResultRequest
    {
        public int EntrantId { get; set; }

        [Range(1, 200)]
        public int? Position { get; set; }

        public EntrantStatus Status { get; set; }
    }
}
