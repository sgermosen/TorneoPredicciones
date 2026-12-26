namespace CompeTournament.Backend.Betting.Bets
{
    using CompeTournament.Backend.Betting.Settlement;
    using CompeTournament.Backend.Data.Entities;
    using CompeTournament.Shared.Betting;
    using CompeTournament.Shared.Sportsbook;

    public static class LegNotes
    {
        public static string For(Bet bet, BetLeg leg)
        {
            if (leg.EarlyPaid)
            {
                return "Pagada antes de tiempo por ventaja";
            }

            switch (leg.Status)
            {
                case LegStatus.Lost:
                    return null;
                case LegStatus.Void:
                    return $"Devuelta: {ReturnReason(bet, leg)}";
                case LegStatus.HalfWon:
                case LegStatus.HalfLost:
                    return "La mitad se devolvió porque cayó justo en la línea";
                case LegStatus.DeadHeat:
                    return $"Empate en la llegada: cuenta el {leg.Share * 100:0} % de lo jugado";
            }

            if (leg.Deduction > 0)
            {
                return $"Descuento de {leg.Deduction} % en la ganancia por retiros";
            }

            return leg.ListedStarters != null && leg.SportEvent.Status == EventStatus.Scheduled ? "Solo si lanzan los abridores anunciados" : null;
        }

        private static string ReturnReason(Bet bet, BetLeg leg)
        {
            var sportEvent = leg.SportEvent;
            var market = leg.Selection.Market;
            if (market.Status == MarketStatus.Void)
            {
                return string.IsNullOrEmpty(market.SuspendReason) ? "se anuló" : char.ToLower(market.SuspendReason[0]) + market.SuspendReason[1..];
            }

            if (LegGrader.IsLate(bet, leg))
            {
                return "entró con el evento ya empezado";
            }

            if (LegGrader.HasOtherStarters(leg))
            {
                return "cambió un abridor anunciado";
            }

            if (market.Type == MarketType.Builder)
            {
                return "una de sus partes se devolvió";
            }

            if (sportEvent.Format == EventFormat.Field)
            {
                return market.Type == MarketType.Matchup ? "uno de los dos no salió o ninguno terminó" : "se retiró antes de empezar";
            }

            if (!MarketGrader.IsOfficial(sportEvent, market))
            {
                return "no se completó el tiempo reglamentario";
            }

            return market.Line != null ? "cayó justo en la línea" : "quedaron empatados";
        }
    }
}
