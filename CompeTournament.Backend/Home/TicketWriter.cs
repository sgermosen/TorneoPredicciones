namespace CompeTournament.Backend.Home
{
    using CompeTournament.Backend.Helpers;
    using CompeTournament.Backend.Models;
    using CompeTournament.Shared.Bets;
    using CompeTournament.Shared.Betting;
    using CompeTournament.Shared.Sportsbook;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public static class TicketWriter
    {
        private const int Sample = 100;

        private static readonly TicketMark Won = new TicketMark("Acertó", "win", "circle-check");
        private static readonly TicketMark Lost = new TicketMark("No acertó", "loss", "circle-x");

        public static TicketViewModel Write(BetDto bet, DateTime now, TimeZoneInfo zone)
        {
            var open = bet.Status == BetStatus.Open;
            return new TicketViewModel
            {
                Code = bet.Code,
                Kind = bet.KindName,
                Mark = Mark(bet.Status),
                Progress = open ? Progress(bet.Legs) : null,
                PlacedAt = SpanishDates.Full(bet.PlacedAt.ToTournamentTime(zone)),
                Odds = Price(bet.Odds),
                Open = open,
                PayoutPerHundred = (long)Math.Floor((open ? bet.PotentialPayout : bet.Payout) * (decimal)Sample / bet.Stake),
                CanRepeat = bet.Legs.Any(l => l.EventStatus == EventStatus.Live || (l.EventStatus == EventStatus.Scheduled && l.StartsAt > now)),
                Legs = bet.Legs.Select(l => Write(l, now.ToTournamentTime(zone), zone)).ToList()
            };
        }

        private static TicketLeg Write(BetLegDto leg, DateTime now, TimeZoneInfo zone)
        {
            var live = leg.EventStatus == EventStatus.Live;
            var played = live || leg.EventStatus == EventStatus.Finished;
            return new TicketLeg
            {
                Selection = leg.SelectionName,
                Market = leg.MarketName,
                Event = leg.EventName,
                When = live ? leg.Clock ?? "En vivo" : SpanishDates.When(leg.StartsAt.ToTournamentTime(zone), now),
                Score = played && leg.HomeScore != null ? Score(leg) : null,
                Odds = Price(leg.Odds),
                Note = leg.Note,
                Mark = Mark(leg.Status, live)
            };
        }

        private static string Score(BetLegDto leg) =>
            leg.HomeFirst ? $"{leg.HomeScore}–{leg.AwayScore}" : $"{leg.AwayScore}–{leg.HomeScore}";

        private static string Progress(List<BetLegDto> legs)
        {
            var parts = new[]
            {
                (Count: legs.Count(l => l.Status == LegStatus.Won || l.Status == LegStatus.HalfWon), Text: "ya acertó", Plural: "ya acertaron"),
                (Count: legs.Count(l => l.Status == LegStatus.Lost || l.Status == LegStatus.HalfLost), Text: "no acertó", Plural: "no acertaron"),
                (Count: legs.Count(l => l.Status == LegStatus.Open), Text: "por decidir", Plural: "por decidir")
            };
            return string.Join(", ", parts.Where(p => p.Count > 0).Select(p => $"{p.Count} {(p.Count == 1 ? p.Text : p.Plural)}"));
        }

        private static TicketMark Mark(BetStatus status)
        {
            return status switch
            {
                BetStatus.Won => new TicketMark("Acertado", "win", "circle-check"),
                BetStatus.Lost => new TicketMark("No acertado", "loss", "circle-x"),
                BetStatus.Void => new TicketMark("Devuelto", "draw", "minus"),
                BetStatus.Partial => new TicketMark("Acierto parcial", "draw", "circle-check"),
                BetStatus.CashedOut => new TicketMark("Cobrado antes", "info", "coins"),
                BetStatus.Cancelled => new TicketMark("Cancelado", "draw", "minus"),
                _ => new TicketMark("Abierto", "info", "clock")
            };
        }

        private static TicketMark Mark(LegStatus status, bool live)
        {
            return status switch
            {
                LegStatus.Won => Won,
                LegStatus.HalfWon => new TicketMark("Acertó a medias", Won.Tone, Won.Icon),
                LegStatus.Lost => Lost,
                LegStatus.HalfLost => new TicketMark("Falló a medias", Lost.Tone, Lost.Icon),
                LegStatus.Void => new TicketMark("Anulada", "draw", "minus"),
                LegStatus.DeadHeat => new TicketMark("Empate", "draw", "circle-check"),
                _ => live ? new TicketMark("En juego", "live", "broadcast") : new TicketMark("Por jugar", "muted", "clock")
            };
        }

        private static string Price(decimal odds) => OddsConverter.Format(odds, OddsFormat.American).Replace('-', '−');
    }
}
