namespace CompeTournament.Shared.Sportsbook
{
    using System;

    public class EventQuery
    {
        public string Sport { get; set; }

        public int? CompetitionId { get; set; }

        public int? GroupId { get; set; }

        public EventFormat? Format { get; set; }

        public bool Live { get; set; }

        public bool Finished { get; set; }

        public DateTime? From { get; set; }

        public DateTime? To { get; set; }

        public string Search { get; set; }

        public int Page { get; set; } = 1;

        public int PageSize { get; set; } = 20;
    }
}
