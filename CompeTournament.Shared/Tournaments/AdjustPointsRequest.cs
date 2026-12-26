namespace CompeTournament.Shared.Tournaments
{
    using System.ComponentModel.DataAnnotations;

    public class AdjustPointsRequest
    {
        [Range(-10000, 10000, ErrorMessage = "El ajuste va de -10,000 a 10,000 puntos.")]
        public int Amount { get; set; }

        [Required(ErrorMessage = "Escribe el motivo del ajuste.")]
        [StringLength(120, ErrorMessage = "El motivo admite hasta 120 caracteres.")]
        public string Reason { get; set; }
    }
}
