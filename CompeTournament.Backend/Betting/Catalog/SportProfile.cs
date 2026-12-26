namespace CompeTournament.Backend.Betting.Catalog
{
    using CompeTournament.Backend.Betting.Pricing;
    using CompeTournament.Shared.Sportsbook;

    public enum SportFamily
    {
        Goals,
        Runs,
        Points,
        Sets,
        Fight,
        Race
    }

    public class SportProfile
    {
        public string Code { get; set; }

        public string Name { get; set; }

        public SportFamily Family { get; set; }

        public EventFormat Format => Family == SportFamily.Race ? EventFormat.Field : EventFormat.HeadToHead;

        public ScoreDistribution Distribution { get; set; }

        public double Mean { get; set; }

        public double Dispersion { get; set; }

        public double HomeAdvantage { get; set; }

        public double RatingEffect { get; set; }

        public int BestOf { get; set; }

        public int SetsToWin => BestOf / 2 + 1;

        public double HalfShare { get; set; }

        public double PeriodShare { get; set; }

        public string Unit { get; set; }

        public string WinnerName { get; set; } = "Ganador";

        public string HandicapName { get; set; } = "Hándicap";

        public string TotalName { get; set; } = "Más/Menos";

        public string HalfName { get; set; } = "Primera mitad";

        public string PeriodName { get; set; } = "Primer cuarto";

        public int[] Places { get; set; } = System.Array.Empty<int>();

        public decimal Margin { get; set; } = 0.045m;

        public int DurationMinutes { get; set; } = 120;

        public int LiveDelaySeconds { get; set; } = 5;

        public bool AllowsDraw => Family == SportFamily.Goals;

        public bool HomeFirst => Family != SportFamily.Runs && Family != SportFamily.Points;

        public bool ResultOnly { get; set; }

        public int Periods { get; set; }

        public int OfficialPeriods { get; set; }

        public string PeriodUnit { get; set; }

        public int EarlyPayoutLead { get; set; }

        public string ResultRule { get; set; }
    }
}
