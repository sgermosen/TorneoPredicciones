using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CompeTournament.Backend.Betting.Catalog;
using CompeTournament.Backend.Betting.Events;
using CompeTournament.Backend.Data;
using CompeTournament.Backend.Data.Entities;
using CompeTournament.Shared.Sportsbook;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CompeTournament.Tests
{
    public static class SportsbookSeed
    {
        public static Task<int> MatchAsync(this WebApplicationFactory<Backend.Program> factory, string sport = SportProfiles.Baseball, int? groupId = null, double startsInHours = 3, double homeRating = 1520, double awayRating = 1490)
        {
            return factory.InScopeAsync(async services =>
            {
                var context = services.GetRequiredService<ApplicationDbContext>();
                var competition = await CompetitionAsync(context, sport, groupId);
                var number = await context.Competitors.CountAsync();
                var sportEvent = services.GetRequiredService<IEventFactory>().CreateMatch(new MatchDraft
                {
                    Competition = competition,
                    Home = new Competitor { Competition = competition, Name = $"Local {number}", ShortName = "LOC", Rating = homeRating, Active = true },
                    Away = new Competitor { Competition = competition, Name = $"Visita {number}", ShortName = "VIS", Rating = awayRating, Active = true },
                    StartsAt = DateTime.UtcNow.AddHours(startsInHours)
                });
                await context.SaveChangesAsync();
                return sportEvent.Id;
            });
        }

        public static Task<int> RaceAsync(this WebApplicationFactory<Backend.Program> factory, int runners = 8, string sport = SportProfiles.HorseRacing, int? groupId = null, double startsInHours = 3)
        {
            return factory.InScopeAsync(async services =>
            {
                var context = services.GetRequiredService<ApplicationDbContext>();
                var competition = await CompetitionAsync(context, sport, groupId);
                var number = await context.SportEvents.CountAsync() + 1;
                var sportEvent = services.GetRequiredService<IEventFactory>().CreateRace(new RaceDraft
                {
                    Competition = competition,
                    Name = $"Carrera {number}",
                    StartsAt = DateTime.UtcNow.AddHours(startsInHours),
                    Runners = Enumerable.Range(1, runners).Select(n => new RunnerDraft
                    {
                        Number = n,
                        Competitor = new Competitor { Competition = competition, Name = $"Ejemplar {number}-{n}", Rating = 1640 - 40 * n, Active = true }
                    }).ToList()
                });
                await context.SaveChangesAsync();
                return sportEvent.Id;
            });
        }

        public static Task<SportEvent> EventAsync(this WebApplicationFactory<Backend.Program> factory, int id) =>
            factory.InScopeAsync(services => services.GetRequiredService<IEventService>().LoadAsync(id));

        public static Task<T> EventsAsync<T>(this WebApplicationFactory<Backend.Program> factory, Func<IEventService, Task<T>> action) =>
            factory.InScopeAsync(services => action(services.GetRequiredService<IEventService>()));

        public static Selection Selection(this SportEvent sportEvent, MarketType type, string code, MarketPeriod period = MarketPeriod.FullTime, decimal? line = null) =>
            sportEvent.Markets
                .Where(m => m.Type == type && m.Period == period && (line == null || m.Line == line))
                .OrderByDescending(m => m.IsMain)
                .SelectMany(m => m.Selections)
                .First(s => s.Code == code);

        public static EventResultRequest Order(this SportEvent sportEvent, params int[] numbers)
        {
            return new EventResultRequest
            {
                Entrants = sportEvent.Entrants.Select(e => new EntrantResultRequest
                {
                    EntrantId = e.Id,
                    Status = e.Status,
                    Position = Array.IndexOf(numbers, e.Number) is var index && index >= 0 ? index + 1 : numbers.Length + e.Number
                }).ToList()
            };
        }

        private static async Task<Competition> CompetitionAsync(ApplicationDbContext context, string sport, int? groupId)
        {
            var competition = new Competition
            {
                Sport = await context.Sports.SingleAsync(s => s.Code == sport),
                GroupId = groupId,
                Name = $"Liga de prueba {await context.Competitions.CountAsync() + 1}",
                Active = true
            };
            context.Competitions.Add(competition);
            return competition;
        }
    }
}
