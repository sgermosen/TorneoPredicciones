namespace CompeTournament.Shared.Groups
{
    using System.ComponentModel.DataAnnotations;

    public class BettingRulesDto
    {
        public bool Enabled { get; set; }

        public bool OfficialEvents { get; set; } = true;

        public bool LiveEnabled { get; set; } = true;

        public bool CashOutEnabled { get; set; } = true;

        public bool EarlyPayoutEnabled { get; set; }

        public bool DominicanParlay { get; set; }

        public bool HideBetsUntilStart { get; set; } = true;

        [Range(1, 100000, ErrorMessage = "La jugada mínima va de 1 a 100,000 fichas.")]
        public long MinStake { get; set; } = 1;

        [Range(1, 1000000, ErrorMessage = "La jugada máxima va de 1 a 1,000,000 de fichas.")]
        public long MaxStake { get; set; } = 5000;

        [Range(1, 100000000, ErrorMessage = "El premio máximo va de 1 a 100,000,000 de fichas.")]
        public long MaxPayout { get; set; } = 500000;

        [Range(0, 100000, ErrorMessage = "La recarga semanal va de 0 a 100,000 fichas.")]
        public int WeeklyRefill { get; set; }
    }
}
