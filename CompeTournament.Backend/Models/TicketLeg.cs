namespace CompeTournament.Backend.Models
{
    public class TicketLeg
    {
        public string Selection { get; set; }

        public string Market { get; set; }

        public string Event { get; set; }

        public string When { get; set; }

        public string Score { get; set; }

        public string Odds { get; set; }

        public string Note { get; set; }

        public TicketMark Mark { get; set; }
    }
}
