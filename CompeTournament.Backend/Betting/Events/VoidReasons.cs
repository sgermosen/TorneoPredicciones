namespace CompeTournament.Backend.Betting.Events
{
    using System.Collections.Generic;

    public static class VoidReasons
    {
        public static readonly IReadOnlyDictionary<string, string> All = new Dictionary<string, string>
        {
            ["cancelled"] = "Evento cancelado",
            ["postponed"] = "Evento aplazado sin nueva fecha",
            ["abandoned"] = "Evento interrumpido antes del mínimo reglamentario",
            ["wrong_odds"] = "Error evidente en la cuota",
            ["wrong_data"] = "Datos del evento incorrectos",
            ["integrity"] = "Sospecha sobre la integridad del evento"
        };
    }
}
