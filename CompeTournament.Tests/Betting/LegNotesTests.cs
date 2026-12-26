using System;
using CompeTournament.Backend.Betting.Bets;
using CompeTournament.Backend.Betting.Catalog;
using CompeTournament.Backend.Data.Entities;
using CompeTournament.Shared.Betting;
using CompeTournament.Shared.Sportsbook;
using Xunit;

namespace CompeTournament.Tests.Betting
{
    public class LegNotesTests
    {
        private static readonly DateTime Start = new DateTime(2026, 10, 24, 23, 0, 0, DateTimeKind.Utc);

        [Fact]
        public void Voided_market_tells_the_reason_of_the_house()
        {
            var leg = Leg(SportProfiles.Baseball, MarketType.Winner);
            leg.Selection.Market.Status = MarketStatus.Void;
            leg.Selection.Market.SuspendReason = "Evento cancelado";
            Assert.Equal("Devuelta: evento cancelado", Note(leg));
        }

        [Fact]
        public void Late_bet_and_other_starter_are_told_apart()
        {
            var late = Leg(SportProfiles.Baseball, MarketType.Winner);
            late.SportEvent.StartedAt = Start.AddHours(-2);
            Assert.Equal("Devuelta: entró con el evento ya empezado", Note(late));

            var starter = Leg(SportProfiles.Baseball, MarketType.Winner);
            starter.ListedStarters = "Pérez|Marte";
            starter.SportEvent.HomeStarter = "Pérez";
            starter.SportEvent.AwayStarter = "Rosario";
            Assert.Equal("Devuelta: cambió un abridor anunciado", Note(starter));
        }

        [Theory]
        [InlineData("tennis", MarketType.Winner, null, 1, 0, 1, "no se completó el tiempo reglamentario")]
        [InlineData(SportProfiles.Baseball, MarketType.Total, 9.0, 6, 3, 6, "no se completó el tiempo reglamentario")]
        [InlineData(SportProfiles.Baseball, MarketType.Total, 9.0, 6, 3, 9, "cayó justo en la línea")]
        [InlineData(SportProfiles.Soccer, MarketType.DrawNoBet, null, 1, 1, 2, "quedaron empatados")]
        public void Returned_game_tells_why(string sport, MarketType type, double? line, int home, int away, int periods, string reason)
        {
            var leg = Leg(sport, type, (decimal?)line);
            leg.SportEvent.HomeScore = home;
            leg.SportEvent.AwayScore = away;
            leg.SportEvent.PeriodsPlayed = periods;
            Assert.Equal($"Devuelta: {reason}", Note(leg));
        }

        [Fact]
        public void Returned_part_of_the_game_tells_if_it_was_played()
        {
            var leg = Leg(SportProfiles.Baseball, MarketType.Winner);
            leg.Selection.Market.Period = MarketPeriod.FirstHalf;
            Assert.Equal("Devuelta: no se completó el tiempo reglamentario", Note(leg));

            leg.SportEvent.HalfHomeScore = 2;
            leg.SportEvent.HalfAwayScore = 2;
            Assert.Equal("Devuelta: quedaron empatados", Note(leg));
        }

        [Fact]
        public void Race_notes_explain_scratches_and_dead_heats()
        {
            var leg = Leg(SportProfiles.HorseRacing, MarketType.RaceWinner);
            leg.SportEvent.Format = EventFormat.Field;
            Assert.Equal("Devuelta: se retiró antes de empezar", Note(leg));

            leg.Status = LegStatus.DeadHeat;
            leg.Share = 0.5m;
            Assert.Equal("Empate en la llegada: cuenta el 50 % de lo jugado", Note(leg));

            leg.Status = LegStatus.Won;
            leg.Deduction = 20;
            Assert.Equal("Descuento de 20 % en la ganancia por retiros", Note(leg));

            leg.Status = LegStatus.Lost;
            Assert.Null(Note(leg));
        }

        private static string? Note(BetLeg leg) => LegNotes.For(new Bet { PlacedAt = Start.AddHours(-1) }, leg);

        private static BetLeg Leg(string sport, MarketType type, decimal? line = null)
        {
            var sportEvent = new SportEvent { StartsAt = Start, Competition = new Competition { Sport = new Sport { Code = sport } } };
            var market = new Market { Type = type, Line = line, Status = MarketStatus.Settled, SportEvent = sportEvent };
            return new BetLeg { SportEvent = sportEvent, Status = LegStatus.Void, Line = line, Selection = new Selection { Market = market, Line = line } };
        }
    }
}
