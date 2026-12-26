namespace CompeTournament.Backend.Betting.Catalog
{
    using CompeTournament.Backend.Data;
    using CompeTournament.Backend.Data.Entities;
    using Microsoft.EntityFrameworkCore;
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

            await _context.SaveChangesAsync();
        }
    }
}
