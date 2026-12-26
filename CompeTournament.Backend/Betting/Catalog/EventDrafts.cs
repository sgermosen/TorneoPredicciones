namespace CompeTournament.Backend.Betting.Catalog
{
    using CompeTournament.Backend.Data.Entities;
    using System;
    using System.Collections.Generic;

    public abstract class EventDraft
    {
        public Competition Competition { get; set; }

        public DateTime StartsAt { get; set; }

        public string Name { get; set; }

        public string Venue { get; set; }

        public string Round { get; set; }

        public string Provider { get; set; }

        public string ExternalId { get; set; }

        public string CreatedBy { get; set; }
    }

    public class MatchDraft : EventDraft
    {
        public Competitor Home { get; set; }

        public Competitor Away { get; set; }
    }

    public class RaceDraft : EventDraft
    {
        public List<RunnerDraft> Runners { get; set; } = new List<RunnerDraft>();
    }

    public class RunnerDraft
    {
        public Competitor Competitor { get; set; }

        public int Number { get; set; }

        public string Detail { get; set; }
    }
}
