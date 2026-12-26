namespace CompeTournament.Backend.Home
{
    using CompeTournament.Backend.Betting.Catalog;
    using CompeTournament.Backend.Data;
    using CompeTournament.Backend.Data.Entities;
    using CompeTournament.Shared.Bets;
    using CompeTournament.Shared.Home;
    using CompeTournament.Shared.Sportsbook;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    public class HomeService : IHomeService
    {
        private const int LiveSize = 10;
        private const int FavoritesSize = 8;
        private const int RacesSize = 8;
        private const int UpcomingSize = 12;
        private const int PopularSize = 5;
        private const int MinPlayers = 3;

        private readonly ApplicationDbContext _context;
        private readonly ISportsbookReader _reader;
        private readonly IFavoriteService _favorites;
        private readonly TimeProvider _clock;

        public HomeService(ApplicationDbContext context, ISportsbookReader reader, IFavoriteService favorites, TimeProvider clock)
        {
            _context = context;
            _reader = reader;
            _favorites = favorites;
            _clock = clock;
        }

        public async Task<HomeDto> GetAsync(string userId)
        {
            var open = _reader.OpenTo(userId);
            var matches = open.Where(e => e.Format == EventFormat.HeadToHead);
            var followed = Followed(open, await _favorites.GetAsync(userId));
            var featured = await FindFeaturedAsync(matches, followed);
            var home = new HomeDto
            {
                Sports = (await _reader.SportsAsync(userId)).Where(s => s.Live + s.Upcoming > 0).ToList(),
                Live = await _reader.SummariesAsync(Next(open.Where(e => e.Status == EventStatus.Live && e.Id != featured), LiveSize)),
                Races = await _reader.SummariesAsync(Next(open.Where(e => e.Status == EventStatus.Scheduled && e.Format == EventFormat.Field), RacesSize)),
                Popular = await PopularAsync(open)
            };

            if (featured != null)
            {
                home.Featured = (await _reader.SummariesAsync(matches.Where(e => e.Id == featured))).FirstOrDefault();
            }

            if (followed != null)
            {
                home.Favorites = await _reader.SummariesAsync(Next(followed.Where(e => e.Status == EventStatus.Scheduled && e.Id != featured), FavoritesSize));
            }

            var shown = home.Favorites.Select(e => e.Id).ToList();
            home.Upcoming = await _reader.SummariesAsync(Next(matches.Where(e => e.Status == EventStatus.Scheduled && e.Id != featured && !shown.Contains(e.Id)), UpcomingSize));
            return home;
        }

        private static IQueryable<SportEvent> Next(IQueryable<SportEvent> events, int size) =>
            events.OrderBy(e => e.StartsAt).ThenBy(e => e.Id).Take(size);

        private static IQueryable<SportEvent> Followed(IQueryable<SportEvent> events, List<FavoriteDto> favorites)
        {
            var competitions = Ids(favorites, FavoriteKind.Competition);
            var competitors = Ids(favorites, FavoriteKind.Competitor);
            return competitions.Count + competitors.Count == 0 ? null : events.Where(e =>
                competitions.Contains(e.CompetitionId)
                || (e.HomeId != null && competitors.Contains(e.HomeId.Value))
                || (e.AwayId != null && competitors.Contains(e.AwayId.Value))
                || e.Entrants.Any(r => competitors.Contains(r.CompetitorId)));
        }

        private static List<int> Ids(List<FavoriteDto> favorites, FavoriteKind kind) =>
            favorites.Where(f => f.Kind == kind).Select(f => int.Parse(f.Key)).ToList();

        private async Task<int?> FindFeaturedAsync(IQueryable<SportEvent> matches, IQueryable<SportEvent> followed)
        {
            var limit = _clock.GetUtcNow().UtcDateTime.AddHours(48);
            var liked = followed == null ? new List<int>() : await followed.Where(e => e.StartsAt < limit).Select(e => e.Id).ToListAsync();
            var candidates = await matches
                .Where(e => e.GroupId == null && e.StartsAt < limit)
                .Select(e => new
                {
                    e.Id,
                    e.StartsAt,
                    e.Competition.IsVirtual,
                    e.Competition.Order,
                    Plays = _context.BetLegs.Count(l => l.SportEventId == e.Id && l.Bet.Status != BetStatus.Cancelled)
                })
                .ToListAsync();

            return candidates
                .OrderByDescending(e => liked.Contains(e.Id))
                .ThenBy(e => e.IsVirtual)
                .ThenByDescending(e => e.Plays)
                .ThenBy(e => e.Order)
                .ThenBy(e => e.StartsAt)
                .Select(e => (int?)e.Id)
                .FirstOrDefault();
        }

        private async Task<List<PopularPickDto>> PopularAsync(IQueryable<SportEvent> open)
        {
            var since = _clock.GetUtcNow().UtcDateTime.AddHours(-48);
            var publicEvents = open.Where(e => e.GroupId == null).Select(e => e.Id);
            var picks = await _context.BetLegs.AsNoTracking()
                .Where(l => l.Bet.PlacedAt >= since
                    && l.Bet.Status != BetStatus.Cancelled
                    && publicEvents.Contains(l.SportEventId)
                    && l.Selection.Market.Type != MarketType.Builder)
                .Select(l => new { l.SelectionId, l.Selection.MarketId, l.Bet.ApplicationUserId })
                .Distinct()
                .ToListAsync();

            var players = picks.GroupBy(p => p.MarketId).ToDictionary(g => g.Key, g => g.Count());
            var top = picks.GroupBy(p => new { p.SelectionId, p.MarketId })
                .Select(g => new { g.Key.SelectionId, g.Key.MarketId, Players = g.Count() })
                .Where(p => p.Players >= MinPlayers)
                .GroupBy(p => p.MarketId)
                .Select(g => g.MaxBy(p => p.Players))
                .OrderByDescending(p => p.Players)
                .Take(PopularSize)
                .ToList();
            var ids = top.Select(p => p.SelectionId).ToList();
            var selections = await _context.Selections.AsNoTracking()
                .Where(s => ids.Contains(s.Id) && s.Active && s.Market.Status == MarketStatus.Open)
                .Select(s => new PopularPickDto
                {
                    SelectionId = s.Id,
                    SelectionName = s.Name,
                    Odds = s.Odds,
                    MarketId = s.MarketId,
                    MarketName = s.Market.Name,
                    EventId = s.Market.SportEventId,
                    EventName = s.Market.SportEvent.Name,
                    SportCode = s.Market.SportEvent.Competition.Sport.Code
                })
                .ToListAsync();

            foreach (var selection in selections)
            {
                selection.Players = top.First(p => p.SelectionId == selection.SelectionId).Players;
                selection.Share = Math.Round((decimal)selection.Players / players[selection.MarketId], 4);
            }

            return selections.OrderByDescending(s => s.Players).ThenBy(s => s.SelectionId).ToList();
        }
    }
}
