namespace CompeTournament.Backend.Betting.Catalog
{
    using CompeTournament.Backend.Betting.Pricing;
    using CompeTournament.Backend.Data;
    using CompeTournament.Backend.Data.Entities;
    using CompeTournament.Shared.Betting;
    using CompeTournament.Shared.Sportsbook;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Caching.Memory;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    public interface ICalibrationReader
    {
        Task<CalibrationDto> GetAsync(CalibrationQuery query);
    }

    public class CalibrationReader : ICalibrationReader
    {
        private const int MaxEvents = 1000;

        private static readonly TimeSpan CacheTime = TimeSpan.FromMinutes(5);

        private static readonly MarketType[] Types =
        {
            MarketType.Winner, MarketType.MatchResult, MarketType.Handicap, MarketType.Total, MarketType.RaceWinner
        };

        private readonly ApplicationDbContext _context;
        private readonly IMemoryCache _cache;
        private readonly TimeProvider _clock;

        public CalibrationReader(ApplicationDbContext context, IMemoryCache cache, TimeProvider clock)
        {
            _context = context;
            _cache = cache;
            _clock = clock;
        }

        public Task<CalibrationDto> GetAsync(CalibrationQuery query)
        {
            return _cache.GetOrCreateAsync($"calibration:{query.Sport}:{query.Days}:{query.Simulated}", entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = CacheTime;
                return MeasureAsync(query);
            });
        }

        private async Task<CalibrationDto> MeasureAsync(CalibrationQuery query)
        {
            var finished = Finished(query);
            var recent = finished
                .Where(e => query.Sport == null || e.Competition.Sport.Code == query.Sport)
                .OrderByDescending(e => e.StartsAt)
                .Take(MaxEvents)
                .Select(e => e.Id);
            var selections = await _context.Selections.AsNoTracking()
                .Where(s => recent.Contains(s.Market.SportEventId))
                .Where(s => Types.Contains(s.Market.Type) && s.Market.Period == MarketPeriod.FullTime)
                .Where(s => s.Market.Status == MarketStatus.Settled && !s.Market.ManualOdds)
                .Select(s => new ClosedSelection
                {
                    EventId = s.Market.SportEventId,
                    MarketId = s.MarketId,
                    Type = s.Market.Type,
                    Result = s.Result,
                    Odds = s.History
                        .Where(h => h.ChangedAt <= (s.Market.SportEvent.StartedAt ?? s.Market.SportEvent.StartsAt))
                        .OrderByDescending(h => h.Id)
                        .Select(h => (decimal?)h.Odds)
                        .FirstOrDefault()
                })
                .ToListAsync();

            var markets = selections
                .GroupBy(s => (s.EventId, s.Type))
                .Select(g => (g.Key.EventId, Market: Close(MainLine(g))))
                .Where(m => m.Market != null)
                .ToList();
            var calibration = ModelCalibration.Measure(markets.Select(m => m.Market).ToList());
            calibration.Events = markets.Select(m => m.EventId).Distinct().Count();
            calibration.Sports = await finished.Select(e => e.Competition.Sport.Code).Distinct().ToListAsync();
            return calibration;
        }

        private IQueryable<SportEvent> Finished(CalibrationQuery query)
        {
            var since = _clock.GetUtcNow().UtcDateTime.AddDays(-query.Days);
            return _context.SportEvents.AsNoTracking()
                .Where(e => e.Status == EventStatus.Finished && e.StartsAt >= since)
                .Where(e => e.GroupId == null && e.Competition.IsVirtual == query.Simulated);
        }

        private static List<ClosedSelection> MainLine(IEnumerable<ClosedSelection> selections)
        {
            return selections
                .GroupBy(s => s.MarketId)
                .Where(m => m.All(s => s.Odds > 1))
                .OrderBy(m => m.Max(s => s.Odds) - m.Min(s => s.Odds))
                .Select(m => m.ToList())
                .FirstOrDefault() ?? new List<ClosedSelection>();
        }

        private static ClosedMarket Close(List<ClosedSelection> line)
        {
            var played = line.Where(s => s.Result != LegStatus.Void).ToList();
            var winner = played.FindIndex(s => s.Result == LegStatus.Won);
            var isClear = played.Count > 1 && winner >= 0 && played.Count(s => s.Result == LegStatus.Lost) == played.Count - 1;
            return isClear ? new ClosedMarket(played.Select(s => s.Odds.Value).ToList(), winner) : null;
        }

        private class ClosedSelection
        {
            public int EventId { get; set; }

            public int MarketId { get; set; }

            public MarketType Type { get; set; }

            public LegStatus Result { get; set; }

            public decimal? Odds { get; set; }
        }
    }
}
