namespace CompeTournament.Backend.Betting.Catalog
{
    using CompeTournament.Backend.Data;
    using CompeTournament.Backend.Data.Entities;
    using CompeTournament.Shared.Bets;
    using CompeTournament.Shared.Sportsbook;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    public interface IEventInsightsService
    {
        Task<EventInsightsDto> GetAsync(int eventId);
    }

    public class EventInsightsService : IEventInsightsService
    {
        private const int FormSize = 5;
        private const int MinPlayers = 5;

        private static readonly MarketType[] TrendTypes =
        {
            MarketType.Winner, MarketType.MatchResult, MarketType.Handicap, MarketType.Total, MarketType.RaceWinner
        };

        private readonly ApplicationDbContext _context;

        public EventInsightsService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<EventInsightsDto> GetAsync(int eventId)
        {
            var current = await _context.SportEvents.AsNoTracking()
                .Include(e => e.Entrants)
                .FirstAsync(e => e.Id == eventId);
            var insights = new EventInsightsDto { Trends = await TrendsAsync(eventId) };

            if (current.Format == EventFormat.Field)
            {
                insights.Runners = await RunnersAsync(current);
                return insights;
            }

            insights.HomeForm = await FormAsync(current, current.HomeId);
            insights.AwayForm = await FormAsync(current, current.AwayId);
            insights.HeadToHead = await PastAsync(Finished(current)
                .Where(e => (e.HomeId == current.HomeId && e.AwayId == current.AwayId) || (e.HomeId == current.AwayId && e.AwayId == current.HomeId)), current.HomeId);
            return insights;
        }

        private IQueryable<SportEvent> Finished(SportEvent current) =>
            _context.SportEvents.AsNoTracking()
                .Where(e => e.Status == EventStatus.Finished && e.StartsAt < current.StartsAt && e.GroupId == current.GroupId);

        private Task<List<PastEventDto>> FormAsync(SportEvent current, int? competitorId) =>
            PastAsync(Finished(current).Where(e => e.HomeId == competitorId || e.AwayId == competitorId), competitorId);

        private static async Task<List<PastEventDto>> PastAsync(IQueryable<SportEvent> events, int? competitorId)
        {
            var rows = await events
                .Where(e => e.HomeScore != null && e.AwayScore != null)
                .OrderByDescending(e => e.StartsAt)
                .Take(FormSize)
                .Select(e => new { e.Id, e.StartsAt, e.HomeId, Home = e.Home.Name, Away = e.Away.Name, e.HomeScore, e.AwayScore })
                .ToListAsync();

            return rows.Select(e =>
            {
                var atHome = e.HomeId == competitorId;
                var score = (atHome ? e.HomeScore : e.AwayScore).Value;
                var other = (atHome ? e.AwayScore : e.HomeScore).Value;
                return new PastEventDto
                {
                    EventId = e.Id,
                    StartsAt = e.StartsAt,
                    Opponent = atHome ? e.Away : e.Home,
                    AtHome = atHome,
                    Score = score,
                    OpponentScore = other,
                    Result = score > other ? PastResult.Won : score < other ? PastResult.Lost : PastResult.Drawn
                };
            }).ToList();
        }

        private async Task<List<RunnerFormDto>> RunnersAsync(SportEvent current)
        {
            var competitors = current.Entrants.Select(e => e.CompetitorId).ToList();
            var starts = await _context.EventEntrants.AsNoTracking()
                .Where(e => competitors.Contains(e.CompetitorId)
                    && e.SportEvent.Status == EventStatus.Finished
                    && e.SportEvent.StartsAt < current.StartsAt
                    && e.Status != EntrantStatus.Scratched)
                .OrderByDescending(e => e.SportEvent.StartsAt)
                .Select(e => new { e.CompetitorId, e.Position })
                .ToListAsync();

            return current.Entrants.Select(entrant =>
            {
                var own = starts.Where(s => s.CompetitorId == entrant.CompetitorId).ToList();
                return new RunnerFormDto
                {
                    EntrantId = entrant.Id,
                    Starts = own.Count,
                    Wins = own.Count(s => s.Position == 1),
                    LastPositions = own.Take(FormSize).Select(s => s.Position).ToList()
                };
            }).ToList();
        }

        private async Task<List<MarketTrendDto>> TrendsAsync(int eventId)
        {
            var picks = await _context.BetLegs.AsNoTracking()
                .Where(l => l.SportEventId == eventId
                    && l.Bet.Status != BetStatus.Cancelled
                    && l.Selection.Market.IsMain
                    && TrendTypes.Contains(l.Selection.Market.Type))
                .Select(l => new { l.Selection.MarketId, Market = l.Selection.Market.Name, l.Selection.Market.Order, l.SelectionId, l.Selection.Name, Position = l.Selection.Order, l.Bet.ApplicationUserId })
                .Distinct()
                .ToListAsync();

            return picks.GroupBy(p => new { p.MarketId, p.Market, p.Order })
                .Select(market => new { market.Key, Picks = market.ToList(), Players = market.Select(p => p.ApplicationUserId).Distinct().Count() })
                .Where(market => market.Players >= MinPlayers)
                .OrderBy(market => market.Key.Order)
                .Select(market =>
                {
                    var selections = market.Picks.GroupBy(p => new { p.SelectionId, p.Name, p.Position }).OrderBy(g => g.Key.Position).ToList();
                    var shares = Percentages(selections.Select(g => g.Count()).ToList());
                    return new MarketTrendDto
                    {
                        MarketId = market.Key.MarketId,
                        Name = market.Key.Market,
                        Players = market.Players,
                        Selections = selections.Select((selection, index) => new SelectionTrendDto
                        {
                            SelectionId = selection.Key.SelectionId,
                            Name = selection.Key.Name,
                            Share = shares[index]
                        }).ToList()
                    };
                })
                .ToList();
        }

        private static decimal[] Percentages(List<int> counts)
        {
            var total = counts.Sum();
            var exact = counts.Select(c => 100m * c / total).ToList();
            var whole = exact.Select(Math.Floor).ToArray();
            var missing = (int)(100 - whole.Sum());
            foreach (var index in Enumerable.Range(0, counts.Count).OrderByDescending(i => exact[i] - whole[i]).Take(missing))
            {
                whole[index]++;
            }

            return whole.Select(w => w / 100m).ToArray();
        }
    }
}
