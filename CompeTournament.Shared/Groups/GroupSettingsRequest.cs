namespace CompeTournament.Shared.Groups
{
    using System.ComponentModel.DataAnnotations;

    public class GroupSettingsRequest
    {
        [Required(ErrorMessage = "Escribe el nombre del grupo.")]
        [StringLength(100, ErrorMessage = "El nombre admite hasta 100 caracteres.")]
        public string Name { get; set; }

        [StringLength(1000, ErrorMessage = "La descripción admite hasta 1000 caracteres.")]
        public string Requirements { get; set; }

        public bool IsPublic { get; set; }

        public GroupJoinMode JoinMode { get; set; }

        [Range(0, 1440, ErrorMessage = "El cierre va de 0 a 1440 minutos antes del partido.")]
        public int PredictionCutoffMinutes { get; set; }
    }
}
