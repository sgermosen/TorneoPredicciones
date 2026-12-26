namespace CompeTournament.Backend.Models
{
    using System.Collections.Generic;

    public class TicketViewModel
    {
        public string Code { get; set; }

        public string Kind { get; set; }

        public TicketMark Mark { get; set; }

        public string Progress { get; set; }

        public string PlacedAt { get; set; }

        public string Odds { get; set; }

        public bool Open { get; set; }

        public long PayoutPerHundred { get; set; }

        public bool CanRepeat { get; set; }

        public List<TicketLeg> Legs { get; set; } = new List<TicketLeg>();
    }
}
