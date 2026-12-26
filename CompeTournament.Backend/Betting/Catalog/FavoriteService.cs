namespace CompeTournament.Backend.Betting.Catalog
{
    using CompeTournament.Backend.Data;
    using CompeTournament.Backend.Data.Entities;
    using CompeTournament.Backend.Helpers;
    using CompeTournament.Shared.Sportsbook;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    public interface IFavoriteService
    {
        Task<List<FavoriteDto>> GetAsync(string userId);

        Task<ServiceResult> AddAsync(string userId, FavoriteKind kind, string key);

        Task RemoveAsync(string userId, FavoriteKind kind, string key);
    }

    public class FavoriteService : IFavoriteService
    {
        private const int MaxFavorites = 100;

        private readonly ApplicationDbContext _context;
        private readonly ITransactionRunner _transactions;
        private readonly TimeProvider _clock;

        public FavoriteService(ApplicationDbContext context, ITransactionRunner transactions, TimeProvider clock)
        {
            _context = context;
            _transactions = transactions;
            _clock = clock;
        }

        public Task<List<FavoriteDto>> GetAsync(string userId)
        {
            return _context.Favorites.AsNoTracking()
                .Where(f => f.ApplicationUserId == userId)
                .OrderBy(f => f.Kind)
                .ThenBy(f => f.Name)
                .Select(f => new FavoriteDto { Kind = f.Kind, Key = f.Key, Name = f.Name })
                .ToListAsync();
        }

        public Task<ServiceResult> AddAsync(string userId, FavoriteKind kind, string key)
        {
            return _transactions.RunAsync(async () =>
            {
                var mine = _context.Favorites.Where(f => f.ApplicationUserId == userId);
                if (await mine.AnyAsync(f => f.Kind == kind && f.Key == key))
                {
                    return ServiceResult.Ok();
                }

                var name = await FindNameAsync(userId, kind, key);
                if (name == null)
                {
                    return ServiceResult.Fail(ServiceError.NotFound, "Eso ya no está disponible.");
                }

                if (await mine.CountAsync() >= MaxFavorites)
                {
                    return ServiceResult.Fail(ServiceError.Invalid, $"Puedes tener hasta {MaxFavorites} favoritos.");
                }

                _context.Favorites.Add(new Favorite
                {
                    ApplicationUserId = userId,
                    Kind = kind,
                    Key = key,
                    Name = name,
                    CreatedAt = _clock.GetUtcNow().UtcDateTime
                });
                await _context.SaveChangesAsync();
                return ServiceResult.Ok();
            });
        }

        public Task RemoveAsync(string userId, FavoriteKind kind, string key)
        {
            return _context.Favorites
                .Where(f => f.ApplicationUserId == userId && f.Kind == kind && f.Key == key)
                .ExecuteDeleteAsync();
        }

        private async Task<string> FindNameAsync(string userId, FavoriteKind kind, string key)
        {
            if (kind == FavoriteKind.Sport)
            {
                return await _context.Sports.Where(s => s.Code == key && s.Active).Select(s => s.Name).FirstOrDefaultAsync();
            }

            if (!int.TryParse(key, out var id))
            {
                return null;
            }

            var competitions = _context.Competitions
                .Where(c => c.GroupId == null || c.Group.GroupUsers.Any(gu => gu.ApplicationUserId == userId && gu.IsAccepted && !gu.IsBlocked));
            return kind == FavoriteKind.Competition
                ? await competitions.Where(c => c.Id == id).Select(c => c.Name).FirstOrDefaultAsync()
                : await competitions.SelectMany(c => c.Competitors).Where(c => c.Id == id).Select(c => c.Name).FirstOrDefaultAsync();
        }
    }
}
