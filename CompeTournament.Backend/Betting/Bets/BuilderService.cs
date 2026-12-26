namespace CompeTournament.Backend.Betting.Bets
{
    using CompeTournament.Backend.Betting.Catalog;
    using CompeTournament.Backend.Betting.Events;
    using CompeTournament.Backend.Betting.Pricing;
    using CompeTournament.Backend.Betting.Settlement;
    using CompeTournament.Backend.Data;
    using CompeTournament.Backend.Data.Entities;
    using CompeTournament.Backend.Helpers;
    using CompeTournament.Shared.Betting;
    using CompeTournament.Shared.Bets;
    using CompeTournament.Shared.Sportsbook;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    public class BuilderService : IBuilderService
    {
        private readonly ApplicationDbContext _context;
        private readonly ITransactionRunner _transactions;
        private readonly IEventService _events;
        private readonly BuilderPricer _pricer;
        private readonly TimeProvider _clock;

        public BuilderService(ApplicationDbContext context, ITransactionRunner transactions, IEventService events, BuilderPricer pricer, TimeProvider clock)
        {
            _context = context;
            _transactions = transactions;
            _events = events;
            _pricer = pricer;
            _clock = clock;
        }

        public Task<ServiceResult<BuilderQuoteDto>> CreateAsync(int eventId, BuilderRequest request)
        {
            return _transactions.RunAsync(async () =>
            {
                var sportEvent = await _events.LoadAsync(eventId);
                var error = Validate(sportEvent, request, out var parts);
                if (error != null)
                {
                    return ServiceResult<BuilderQuoteDto>.Fail(ServiceError.Invalid, error);
                }

                var price = _pricer.Price(sportEvent, SportProfiles.Get(sportEvent.Competition.Sport.Code), parts);
                if (price.Error != null)
                {
                    return ServiceResult<BuilderQuoteDto>.Fail(ServiceError.Invalid, price.Error);
                }

                var selection = FindOrAdd(sportEvent, parts);
                selection.Odds = price.Odds;
                selection.Probability = price.Probability;
                await _context.SaveChangesAsync();

                return ServiceResult<BuilderQuoteDto>.Ok(new BuilderQuoteDto
                {
                    SelectionId = selection.Id,
                    Name = selection.Name,
                    Odds = price.Odds,
                    WinChance = price.Probability,
                    MultipliedOdds = Math.Round(parts.Aggregate(1m, (product, part) => product * part.Selection.Odds), 4)
                });
            });
        }

        private string Validate(SportEvent sportEvent, BuilderRequest request, out List<(Market Market, Selection Selection)> parts)
        {
            parts = new List<(Market, Selection)>();
            if (sportEvent == null || sportEvent.Format != EventFormat.HeadToHead)
            {
                return "Ese evento no acepta jugadas unidas.";
            }

            if (sportEvent.Status != EventStatus.Scheduled || sportEvent.StartsAt <= _clock.GetUtcNow().UtcDateTime || sportEvent.Suspended)
            {
                return "Las jugadas unidas solo se arman antes de que empiece el partido.";
            }

            var ids = request.SelectionIds.Distinct().ToList();
            parts = sportEvent.Markets
                .Where(m => m.Status == MarketStatus.Open)
                .SelectMany(m => m.Selections.Where(s => s.Active && ids.Contains(s.Id)).Select(s => (m, s)))
                .ToList();
            if (parts.Count != ids.Count || ids.Count < 2)
            {
                return "Una de las jugadas ya no está disponible.";
            }

            return parts.All(p => BuilderPricer.Accepts(p.Market, p.Selection))
                ? null
                : "Solo se unen jugadas de juego completo: ganador, hándicap, totales, solos y ambos marcan.";
        }

        private static Selection FindOrAdd(SportEvent sportEvent, List<(Market Market, Selection Selection)> parts)
        {
            var code = BuilderCode.Format(parts.Select(p => p.Selection.Id));
            var market = sportEvent.Markets.FirstOrDefault(m => m.Type == MarketType.Builder);
            if (market == null)
            {
                market = new Market { Type = MarketType.Builder, Name = "Jugada del partido", Status = MarketStatus.Open, Order = 1000, Selections = new List<Selection>() };
                sportEvent.Markets.Add(market);
            }

            var selection = market.Selections.FirstOrDefault(s => s.Code == code);
            if (selection == null)
            {
                selection = new Selection
                {
                    Code = code,
                    Name = string.Join(" + ", parts.OrderBy(p => p.Market.Order).Select(p => Describe(p.Market, p.Selection))),
                    Active = true,
                    Result = LegStatus.Open,
                    ResultShare = 1m,
                    Order = market.Selections.Count + 1
                };
                market.Selections.Add(selection);
            }

            return selection;
        }

        private static string Describe(Market market, Selection selection)
        {
            var isClear = market.Type == MarketType.Winner || market.Type == MarketType.MatchResult || market.Type == MarketType.Handicap || market.Type == MarketType.Total;
            var name = isClear ? selection.Name : $"{market.Name}: {selection.Name}";
            return name.Length > 45 ? name[..45] : name;
        }
    }
}
