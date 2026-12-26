namespace CompeTournament.Shared.Sportsbook
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class LiveScoreRequest
    {
        [Range(0, 999)]
        public int HomeScore { get; set; }

        [Range(0, 999)]
        public int AwayScore { get; set; }

        [StringLength(30)]
        public string Clock { get; set; }

        public DateTime? StartedAt { get; set; }

        [Range(0, 1)]
        public double Progress { get; set; }

        [Range(0, 999)]
        public int? HalfHomeScore { get; set; }

        [Range(0, 999)]
        public int? HalfAwayScore { get; set; }

        [Range(0, 999)]
        public int? FirstHomeScore { get; set; }

        [Range(0, 999)]
        public int? FirstAwayScore { get; set; }
    }
}
