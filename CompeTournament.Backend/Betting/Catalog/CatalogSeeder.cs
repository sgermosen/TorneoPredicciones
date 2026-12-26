namespace CompeTournament.Backend.Betting.Catalog
{
    using CompeTournament.Backend.Data;
    using CompeTournament.Backend.Data.Entities;
    using Microsoft.EntityFrameworkCore;
    using System.Linq;
    using System.Threading.Tasks;

    public class CatalogSeeder
    {
        private readonly ApplicationDbContext _context;

        public CatalogSeeder(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task SeedAsync()
        {
            var sports = await _context.Sports.ToDictionaryAsync(s => s.Code);
            var order = 0;

            foreach (var profile in SportProfiles.All)
            {
                order++;
                if (sports.ContainsKey(profile.Code))
                {
                    continue;
                }

                _context.Sports.Add(new Sport
                {
                    Code = profile.Code,
                    Name = profile.Name,
                    Icon = profile.Code,
                    Format = profile.Format,
                    Order = order,
                    Active = true
                });
            }

            await DescribeEventsAsync();
            await _context.SaveChangesAsync();
        }

        private async Task DescribeEventsAsync()
        {
            var events = await _context.SportEvents
                .Include(e => e.Competition).ThenInclude(c => c.Sport)
                .Include(e => e.Home)
                .Include(e => e.Away)
                .Include(e => e.Entrants).ThenInclude(e => e.Competitor)
                .AsSplitQuery()
                .Where(e => e.SearchText == null)
                .ToListAsync();

            foreach (var sportEvent in events)
            {
                sportEvent.SearchText = EventSearch.Describe(sportEvent);
            }
        }
    }
}
