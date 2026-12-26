namespace CompeTournament.Backend.Betting.Events
{
    using CompeTournament.Backend.Betting.Catalog;
    using CompeTournament.Backend.Betting.Pricing;
    using CompeTournament.Backend.Betting.Settlement;
    using CompeTournament.Backend.Data;
    using CompeTournament.Backend.Data.Entities;
    using CompeTournament.Backend.Helpers;
    using CompeTournament.Shared.Bets;
    using CompeTournament.Shared.Betting;
    using CompeTournament.Shared.Sportsbook;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    public class EventService : IEventService
    {
        private const double LineDrift = 0.12;
        private const int LateBetMinutes = 10;

        private readonly ApplicationDbContext _context;
        private readonly ITransactionRunner _transactions;
        private readonly PricingEngine _pricing;
        private readonly MarketFactory _markets;
        private readonly MarketGrader _grader;
        private readonly ISportsbookNotifier _notifier;
        private readonly IEnumerable<IEventSettlementHandler> _handlers;
        private readonly IEnumerable<IEventLiveHandler> _liveHandlers;
        private readonly TimeProvider _clock;
        private readonly ILogger<EventService> _logger;

        public EventService(
            ApplicationDbContext context,
            ITransactionRunner transactions,
            PricingEngine pricing,
            MarketFactory markets,
            MarketGrader grader,
            ISportsbookNotifier notifier,
            IEnumerable<IEventSettlementHandler> handlers,
            IEnumerable<IEventLiveHandler> liveHandlers,
            TimeProvider clock,
            ILogger<EventService> logger)
        {
            _context = context;
            _transactions = transactions;
            _pricing = pricing;
            _markets = markets;
            _grader = grader;
            _notifier = notifier;
            _handlers = handlers.OrderBy(h => h.Order).ToList();
            _liveHandlers = liveHandlers;
            _clock = clock;
            _logger = logger;
        }

        public Task<SportEvent> LoadAsync(int eventId)
        {
            return _context.SportEvents
                .Include(e => e.Competition).ThenInclude(c => c.Sport)
                .Include(e => e.Home)
                .Include(e => e.Away)
                .Include(e => e.Entrants).ThenInclude(r => r.Competitor)
                .Include(e => e.Markets).ThenInclude(m => m.Selections)
                .AsSplitQuery()
                .FirstOrDefaultAsync(e => e.Id == eventId);
        }

        public async Task<ServiceResult> UpdateLiveAsync(int eventId, LiveScoreRequest update)
        {
            var graded = false;
            var saved = await ChangeAsync(eventId, sportEvent =>
            {
                if (sportEvent.Status == EventStatus.Finished || sportEvent.Status == EventStatus.Cancelled)
                {
                    return ServiceResult.Fail(ServiceError.Conflict, "El evento ya terminó.");
                }

                if (sportEvent.Status != EventStatus.Live)
                {
                    sportEvent.Status = EventStatus.Live;
                    sportEvent.StartedAt = update.StartedAt ?? Now();
                    foreach (var market in sportEvent.Markets.Where(m => m.Period != MarketPeriod.FullTime && m.Status != MarketStatus.Void))
                    {
                        market.Status = MarketStatus.Closed;
                    }
                }

                sportEvent.HomeScore = update.HomeScore;
                sportEvent.AwayScore = update.AwayScore;
                sportEvent.HalfHomeScore = update.HalfHomeScore ?? sportEvent.HalfHomeScore;
                sportEvent.HalfAwayScore = update.HalfAwayScore ?? sportEvent.HalfAwayScore;
                sportEvent.FirstHomeScore = update.FirstHomeScore ?? sportEvent.FirstHomeScore;
                sportEvent.FirstAwayScore = update.FirstAwayScore ?? sportEvent.FirstAwayScore;
                sportEvent.Clock = update.Clock;
                sportEvent.Progress = update.Progress;

                if (sportEvent.Format == EventFormat.HeadToHead)
                {
                    MoveLines(sportEvent);
                    Reprice(sportEvent, null);
                    SuspendDecided(sportEvent);
                }

                graded = _grader.GradePeriods(sportEvent, Now());
                return ServiceResult.Ok();
            });

            if (!saved.Succeeded)
            {
                return saved;
            }

            foreach (var handler in _liveHandlers)
            {
                _context.ChangeTracker.Clear();
                await handler.LiveAsync(eventId);
            }

            return graded ? await SettleAsync(eventId, saved) : saved;
        }

        public async Task<ServiceResult> FinishAsync(int eventId, EventResultRequest result)
        {
            var saved = await ChangeAsync(eventId, sportEvent =>
            {
                if (sportEvent.Status == EventStatus.Cancelled)
                {
                    return ServiceResult.Fail(ServiceError.Conflict, "El evento fue anulado.");
                }

                var applied = sportEvent.Format == EventFormat.Field ? ApplyRace(sportEvent, result) : ApplyScore(sportEvent, result);
                if (!applied.Succeeded)
                {
                    return applied;
                }

                if (sportEvent.Status != EventStatus.Finished)
                {
                    UpdateRatings(sportEvent);
                }

                sportEvent.Status = EventStatus.Finished;
                sportEvent.Progress = 1;
                sportEvent.Clock = "Final";
                sportEvent.SettledAt = null;
                _grader.Grade(sportEvent, Now());
                return ServiceResult.Ok();
            });

            return await SettleAsync(eventId, saved);
        }

        public async Task<ServiceResult> SettleSpecialAsync(int marketId, List<int> winningSelectionIds)
        {
            var eventId = await _context.Markets.Where(m => m.Id == marketId).Select(m => m.SportEventId).FirstOrDefaultAsync();
            var saved = await ChangeAsync(eventId, sportEvent =>
            {
                var market = sportEvent.Markets.First(m => m.Id == marketId);
                if (market.Type != MarketType.Special)
                {
                    return ServiceResult.Fail(ServiceError.Invalid, "Ese mercado se liquida con el resultado del evento.");
                }

                var winners = market.Selections.Where(s => winningSelectionIds.Contains(s.Id)).Select(s => s.Id).ToList();
                if (winners.Count == 0)
                {
                    return ServiceResult.Fail(ServiceError.Invalid, "Indica al menos una opción ganadora.");
                }

                _grader.GradeSpecial(market, winners, Now());
                sportEvent.SettledAt = null;
                return ServiceResult.Ok();
            });

            return await SettleAsync(eventId, saved);
        }

        public async Task<ServiceResult> VoidAsync(int eventId, string reason)
        {
            var saved = await ChangeAsync(eventId, sportEvent =>
            {
                sportEvent.Status = EventStatus.Cancelled;
                sportEvent.Clock = "Anulado";
                sportEvent.SettledAt = null;
                foreach (var market in sportEvent.Markets)
                {
                    _grader.Void(market, Now());
                    market.SuspendReason = ReasonText(reason);
                }

                return ServiceResult.Ok();
            });

            return await SettleAsync(eventId, saved);
        }

        public async Task<ServiceResult> VoidMarketAsync(int marketId, string reason)
        {
            var eventId = await _context.Markets.Where(m => m.Id == marketId).Select(m => m.SportEventId).FirstOrDefaultAsync();
            var saved = await ChangeAsync(eventId, sportEvent =>
            {
                var market = sportEvent.Markets.First(m => m.Id == marketId);
                _grader.Void(market, Now());
                market.SuspendReason = ReasonText(reason);
                sportEvent.SettledAt = null;
                return ServiceResult.Ok();
            });

            return await SettleAsync(eventId, saved);
        }

        public Task<ServiceResult> PostponeAsync(int eventId, DateTime? startsAt)
        {
            return ChangeAsync(eventId, sportEvent =>
            {
                if (sportEvent.Status == EventStatus.Finished || sportEvent.Status == EventStatus.Cancelled)
                {
                    return ServiceResult.Fail(ServiceError.Conflict, "El evento ya terminó.");
                }

                sportEvent.StartsAt = startsAt ?? sportEvent.StartsAt;
                sportEvent.Status = startsAt == null ? EventStatus.Postponed : EventStatus.Scheduled;
                return ServiceResult.Ok();
            });
        }

        public Task<ServiceResult> SuspendAsync(int eventId, int? marketId, bool suspended, string reason)
        {
            return ChangeAsync(eventId, sportEvent =>
            {
                if (marketId == null)
                {
                    sportEvent.Suspended = suspended;
                    sportEvent.SuspendReason = suspended ? reason ?? "Suspendido por el organizador" : null;
                    return ServiceResult.Ok();
                }

                var market = sportEvent.Markets.FirstOrDefault(m => m.Id == marketId);
                if (market == null || (market.Status != MarketStatus.Open && market.Status != MarketStatus.Suspended))
                {
                    return ServiceResult.Fail(ServiceError.Invalid, "Ese mercado ya está cerrado.");
                }

                market.Status = suspended ? MarketStatus.Suspended : MarketStatus.Open;
                market.SuspendReason = suspended ? reason ?? "Suspendido por el organizador" : null;
                return ServiceResult.Ok();
            });
        }

        public async Task<ServiceResult> SetOddsAsync(int selectionId, decimal odds)
        {
            if (odds < OddsConverter.MinOdds || odds > OddsConverter.MaxOdds)
            {
                return ServiceResult.Fail(ServiceError.Invalid, "La cuota está fuera del rango permitido.");
            }

            var eventId = await _context.Selections.Where(s => s.Id == selectionId).Select(s => s.Market.SportEventId).FirstOrDefaultAsync();
            return await ChangeAsync(eventId, sportEvent =>
            {
                var market = sportEvent.Markets.First(m => m.Selections.Any(s => s.Id == selectionId));
                var selection = market.Selections.First(s => s.Id == selectionId);
                market.ManualOdds = true;
                selection.PreviousOdds = selection.Odds;
                selection.Odds = odds;
                selection.Probability = Math.Round(1m / odds, 8);
                Track(selection);
                return ServiceResult.Ok();
            });
        }

        public async Task<ServiceResult> ScratchAsync(int eventId, int entrantId, bool runsAnyway = false)
        {
            return await ChangeAsync(eventId, sportEvent =>
            {
                var entrant = sportEvent.Entrants.FirstOrDefault(e => e.Id == entrantId);
                if (entrant == null)
                {
                    return ServiceResult.Fail(ServiceError.NotFound, "Ese participante no corre en este evento.");
                }

                if (sportEvent.Status != EventStatus.Scheduled)
                {
                    return ServiceResult.Fail(ServiceError.Conflict, "El evento ya empezó.");
                }

                entrant.Excluded = runsAnyway;
                entrant.Status = runsAnyway ? EntrantStatus.Active : EntrantStatus.Scratched;
                entrant.ScratchedAt = Now();
                entrant.Deduction = Scratches.Deduction(sportEvent, entrantId);
                foreach (var selection in sportEvent.Markets.SelectMany(m => m.Selections).Where(s => s.EntrantId == entrantId))
                {
                    selection.Active = false;
                }

                foreach (var market in sportEvent.Markets.Where(m => m.Type == MarketType.Matchup && m.Selections.Any(s => s.EntrantId == entrantId)))
                {
                    market.Status = MarketStatus.Closed;
                }

                Reprice(sportEvent, null);
                return ServiceResult.Ok();
            });
        }

        public Task RepriceAsync(int eventId, IReadOnlyDictionary<int, long> houseResults = null)
        {
            return ChangeAsync(eventId, sportEvent =>
            {
                Reprice(sportEvent, houseResults);
                return ServiceResult.Ok();
            });
        }

        public async Task<int> SettlePendingAsync()
        {
            var recent = Now().AddMinutes(-LateBetMinutes);
            var pending = await _context.SportEvents
                .Where(e => (e.Status == EventStatus.Finished || e.Status == EventStatus.Cancelled)
                    && (e.SettledAt == null
                        || (e.SettledAt > recent && _context.BetLegs.Any(l => l.SportEventId == e.Id && l.Status == LegStatus.Open && l.Bet.Status == BetStatus.Open))))
                .Select(e => e.Id)
                .ToListAsync();

            foreach (var eventId in pending)
            {
                await SettleAsync(eventId, ServiceResult.Ok());
            }

            return pending.Count;
        }

        private async Task<ServiceResult> ChangeAsync(int eventId, Func<SportEvent, ServiceResult> change)
        {
            SportEvent changed = null;
            var result = await _transactions.RunAsync(async () =>
            {
                changed = await LoadAsync(eventId);
                if (changed == null)
                {
                    return ServiceResult.Fail(ServiceError.NotFound, "El evento no existe.");
                }

                changed.Version++;
                return change(changed);
            });

            if (result.Succeeded)
            {
                await _notifier.EventChangedAsync(changed);
            }

            return result;
        }

        private async Task<ServiceResult> SettleAsync(int eventId, ServiceResult saved)
        {
            if (!saved.Succeeded)
            {
                return saved;
            }

            foreach (var handler in _handlers)
            {
                try
                {
                    _context.ChangeTracker.Clear();
                    await handler.SettleAsync(eventId);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "No se pudo liquidar el evento {EventId} en {Handler}; se reintentará.", eventId, handler.GetType().Name);
                    _context.ChangeTracker.Clear();
                    return ServiceResult.Ok();
                }
            }

            _context.ChangeTracker.Clear();
            var settledAt = Now();
            await _context.SportEvents
                .Where(e => e.Id == eventId && (e.Status == EventStatus.Finished || e.Status == EventStatus.Cancelled))
                .ExecuteUpdateAsync(e => e.SetProperty(x => x.SettledAt, settledAt));
            return ServiceResult.Ok();
        }

        private static ServiceResult ApplyScore(SportEvent sportEvent, EventResultRequest result)
        {
            if (result.HomeScore == null || result.AwayScore == null)
            {
                return ServiceResult.Fail(ServiceError.Invalid, "Escribe el marcador de los dos lados.");
            }

            sportEvent.HomeScore = result.HomeScore;
            sportEvent.AwayScore = result.AwayScore;
            sportEvent.PeriodsPlayed = result.PeriodsPlayed;
            sportEvent.HalfHomeScore = result.HalfHomeScore ?? sportEvent.HalfHomeScore;
            sportEvent.HalfAwayScore = result.HalfAwayScore ?? sportEvent.HalfAwayScore;
            sportEvent.FirstHomeScore = result.FirstHomeScore ?? sportEvent.FirstHomeScore;
            sportEvent.FirstAwayScore = result.FirstAwayScore ?? sportEvent.FirstAwayScore;
            return ServiceResult.Ok();
        }

        private static ServiceResult ApplyRace(SportEvent sportEvent, EventResultRequest result)
        {
            foreach (var line in result.Entrants)
            {
                var entrant = sportEvent.Entrants.FirstOrDefault(e => e.Id == line.EntrantId);
                if (entrant == null)
                {
                    return ServiceResult.Fail(ServiceError.Invalid, "Hay un participante que no corre en este evento.");
                }

                entrant.Status = line.Status;
                entrant.Position = line.Status == EntrantStatus.Active ? line.Position : null;
            }

            return sportEvent.Entrants.Any(e => e.Status == EntrantStatus.Active && e.Position == 1)
                ? ServiceResult.Ok()
                : ServiceResult.Fail(ServiceError.Invalid, "Falta indicar quién llegó en primer lugar.");
        }

        private static void UpdateRatings(SportEvent sportEvent)
        {
            if (sportEvent.Format == EventFormat.HeadToHead)
            {
                if (sportEvent.Home != null && sportEvent.Away != null)
                {
                    (sportEvent.Home.Rating, sportEvent.Away.Rating) = EloRating.Update(
                        sportEvent.Home.Rating, sportEvent.Away.Rating, sportEvent.HomeScore ?? 0, sportEvent.AwayScore ?? 0);
                }

                return;
            }

            var runners = sportEvent.Entrants.Where(e => e.Status != EntrantStatus.Scratched && !e.Excluded).ToList();
            var updated = EloRating.UpdateRace(
                runners.Select(r => r.Competitor.Rating).ToList(),
                runners.Select(r => r.Position ?? runners.Count).ToList());
            for (var i = 0; i < runners.Count; i++)
            {
                runners[i].Competitor.Rating = updated[i];
            }
        }

        private void MoveLines(SportEvent sportEvent)
        {
            var profile = SportProfiles.Get(sportEvent.Competition.Sport.Code);
            if (profile.Family != SportFamily.Points && profile.Family != SportFamily.Runs)
            {
                return;
            }

            var grid = EventModel.Build(profile, PricingEngine.StateOf(sportEvent));
            var step = profile.Mean > 50 ? 1m : 0.5m;
            foreach (var type in new[] { MarketType.Handicap, MarketType.Total })
            {
                var main = sportEvent.Markets.FirstOrDefault(m => m.Type == type && m.IsMain && m.Period == MarketPeriod.FullTime);
                if (main?.Line == null)
                {
                    continue;
                }

                var side = type == MarketType.Handicap ? SelectionCodes.Home : SelectionCodes.Over;
                var odds = grid.FairOdds((h, a) => MarketRules.Evaluate(type, side, main.Line, h, a));
                if (Math.Abs((double)(1 / odds) - 0.5) < LineDrift)
                {
                    continue;
                }

                var center = type == MarketType.Total
                    ? (decimal)(sportEvent.HomeScore + sportEvent.AwayScore + (1 - sportEvent.Progress) * profile.Mean * 2)
                    : (decimal)(sportEvent.AwayScore - sportEvent.HomeScore);
                var line = Math.Floor(MarketFactory.BestLine(grid, type, center, step)) + 0.5m;
                main.IsMain = false;

                var next = sportEvent.Markets.FirstOrDefault(m => m.Type == type && m.Period == MarketPeriod.FullTime && m.Line == line);
                if (next == null)
                {
                    next = _markets.CreateLine(sportEvent, profile, type, MarketPeriod.FullTime, line);
                    next.Order = main.Order;
                    sportEvent.Markets.Add(next);
                }

                next.IsMain = true;
            }
        }

        private void Reprice(SportEvent sportEvent, IReadOnlyDictionary<int, long> houseResults)
        {
            var profile = SportProfiles.Get(sportEvent.Competition.Sport.Code);
            foreach (var selection in _pricing.Price(sportEvent, profile, houseResults))
            {
                Track(selection);
            }
        }

        private static void SuspendDecided(SportEvent sportEvent)
        {
            const string reason = "El resultado ya está prácticamente definido";
            foreach (var market in sportEvent.Markets.Where(m => m.Period == MarketPeriod.FullTime))
            {
                var decided = PricingEngine.IsDecided(market);
                if (decided && market.Status == MarketStatus.Open)
                {
                    market.Status = MarketStatus.Suspended;
                    market.SuspendReason = reason;
                }
                else if (!decided && market.Status == MarketStatus.Suspended && market.SuspendReason == reason)
                {
                    market.Status = MarketStatus.Open;
                    market.SuspendReason = null;
                }
            }
        }

        private void Track(Selection selection)
        {
            selection.History ??= new List<OddsChange>();
            selection.History.Add(new OddsChange { Odds = selection.Odds, ChangedAt = Now() });
        }

        private static string ReasonText(string reason) =>
            VoidReasons.All.TryGetValue(reason ?? string.Empty, out var text) ? text : VoidReasons.All["cancelled"];

        private DateTime Now() => _clock.GetUtcNow().UtcDateTime;
    }
}
