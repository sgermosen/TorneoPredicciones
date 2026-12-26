namespace CompeTournament.Shared.Bets
{
    using System.ComponentModel.DataAnnotations;

    public class CashOutQuoteDto
    {
        public bool Available { get; set; }

        public long Value { get; set; }

        public string Reason { get; set; }

        public long PotentialPayout { get; set; }

        public long Stake { get; set; }
    }

    public class CashOutRequest
    {
        [Range(10, 100, ErrorMessage = "Puedes cerrar entre 10 % y 100 % de la jugada.")]
        public int Percent { get; set; } = 100;

        [Range(0, long.MaxValue)]
        public long ExpectedValue { get; set; }
    }

    public class AutoCashOutRequest
    {
        [Range(1, long.MaxValue)]
        public long? Value { get; set; }
    }
}
