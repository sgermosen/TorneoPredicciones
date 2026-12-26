namespace CompeTournament.Backend.Home
{
    using CompeTournament.Backend.Betting.Catalog;
    using CompeTournament.Backend.Data;
    using CompeTournament.Backend.Helpers;
    using CompeTournament.Backend.Models;
    using CompeTournament.Backend.Wallets;
    using CompeTournament.Shared.Sportsbook;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Caching.Memory;
    using Microsoft.Extensions.Options;
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    public class LandingService : ILandingService
    {
        private const string CacheKey = "portada";
        private const int LiveSize = 2;
        private const int BoardSize = 5;

        private static readonly TimeSpan Lifetime = TimeSpan.FromSeconds(30);
        private static readonly string[] GenericSports = { "other", "contest" };

        private readonly ApplicationDbContext _context;
        private readonly ISportsbookReader _reader;
        private readonly WalletOptions _wallet;
        private readonly IMemoryCache _cache;
        private readonly TimeZoneInfo _timeZone;
        private readonly TimeProvider _clock;

        public LandingService(
            ApplicationDbContext context,
            ISportsbookReader reader,
            IOptions<WalletOptions> wallet,
            IMemoryCache cache,
            TimeZoneInfo timeZone,
            TimeProvider clock)
        {
            _context = context;
            _reader = reader;
            _wallet = wallet.Value;
            _cache = cache;
            _timeZone = timeZone;
            _clock = clock;
        }

        public Task<LandingViewModel> GetAsync()
        {
            return _cache.GetOrCreateAsync(CacheKey, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = Lifetime;
                return BuildAsync();
            });
        }

        private async Task<LandingViewModel> BuildAsync()
        {
            var today = _clock.GetUtcNow().UtcDateTime.ToTournamentTime(_timeZone);
            var games = _reader.OpenTo(null).Where(e => e.Format == EventFormat.HeadToHead);
            var live = await _reader.SummariesAsync(games.Where(e => e.Status == EventStatus.Live).OrderBy(e => e.Competition.Order).ThenBy(e => e.Id).Take(LiveSize));
            var next = await _reader.SummariesAsync(games.Where(e => e.Status == EventStatus.Scheduled).OrderBy(e => e.StartsAt).ThenBy(e => e.Id).Take(BoardSize - live.Count));

            return new LandingViewModel
            {
                Today = SpanishDates.Day(today),
                WelcomeGrant = _wallet.WelcomeGrant,
                Board = live.Concat(next).Select(e => BoardWriter.Write(e, today, _timeZone)).ToList(),
                Sports = await _context.Sports.Where(s => s.Active && !GenericSports.Contains(s.Code)).OrderBy(s => s.Order).Select(s => s.Name).ToListAsync()
            };
        }
    }
}
