namespace CompeTournament.Shared.Bets
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class BuilderRequest
    {
        [MinLength(2, ErrorMessage = "Elige al menos dos jugadas del mismo partido.")]
        [MaxLength(6, ErrorMessage = "Puedes unir hasta seis jugadas del mismo partido.")]
        public List<int> SelectionIds { get; set; } = new List<int>();
    }

    public class BuilderQuoteDto
    {
        public int SelectionId { get; set; }

        public string Name { get; set; }

        public decimal Odds { get; set; }

        public decimal MultipliedOdds { get; set; }

        public decimal WinChance { get; set; }
    }
}
