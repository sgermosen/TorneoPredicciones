namespace CompeTournament.Shared.Sportsbook
{
    using System.ComponentModel.DataAnnotations;

    public class CalibrationQuery
    {
        [StringLength(40)]
        public string Sport { get; set; }

        [Range(1, 365, ErrorMessage = "Elige de 1 a 365 días.")]
        public int Days { get; set; } = 90;

        public bool Simulated { get; set; }
    }
}
