using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CompeTournament.Backend.Data;
using CompeTournament.Backend.Data.Entities;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Logging.Abstractions;

namespace CompeTournament.Tests
{
    public class MigrationsTests : IDisposable
    {
        private readonly string _dbPath = Path.Combine(Path.GetTempPath(), $"ct-mig-{Guid.NewGuid():N}.db");

        [Fact]
        public void Sqlite_model_matches_the_last_migration()
        {
            using var context = new SqliteDesignTimeFactory().CreateDbContext(Array.Empty<string>());

            Assert.False(context.Database.HasPendingModelChanges());
        }

        [Fact]
        public void SqlServer_model_matches_the_last_migration()
        {
            using var context = new SqlServerDesignTimeFactory().CreateDbContext(Array.Empty<string>());

            Assert.False(context.Database.HasPendingModelChanges());
        }

        [Fact]
        public async Task Migrate_creates_an_empty_database()
        {
            using var context = CreateContext();

            await Migrate(context);

            Assert.Empty(await context.Database.GetPendingMigrationsAsync());
            Assert.Empty(context.Groups);
        }

        [Fact]
        public async Task Migrate_keeps_data_of_databases_created_without_history()
        {
            using (var context = CreateContext())
            {
                var initial = context.Database.GetMigrations().First();
                await context.GetService<IMigrator>().MigrateAsync(initial);
                await context.Database.ExecuteSqlRawAsync("INSERT INTO Statuses (Name, Active) VALUES ('Pendiente de iniciar', 1)");
                await context.Database.ExecuteSqlRawAsync("DROP TABLE __EFMigrationsHistory");
            }

            using (var context = CreateContext())
            {
                await Migrate(context);

                Assert.Empty(await context.Database.GetPendingMigrationsAsync());
                Assert.Equal("Pendiente de iniciar", (await context.Statuses.SingleAsync()).Name);
            }
        }

        [Fact]
        public async Task Dates_are_read_back_as_utc()
        {
            var kickoff = new DateTime(2026, 12, 26, 18, 0, 0, DateTimeKind.Utc);

            using (var context = CreateContext())
            {
                await Migrate(context);
                context.RefreshTokens.Add(new RefreshToken
                {
                    Token = "prueba",
                    ApplicationUserId = "usuario",
                    CreatedAt = kickoff.ToLocalTime(),
                    ExpiresAt = kickoff
                });
                await context.SaveChangesAsync();
            }

            using (var context = CreateContext())
            {
                var token = await context.RefreshTokens.SingleAsync();

                Assert.Equal(DateTimeKind.Utc, token.ExpiresAt.Kind);
                Assert.Equal(kickoff, token.CreatedAt);
            }
        }

        public void Dispose()
        {
            SqliteConnection.ClearAllPools();
            if (File.Exists(_dbPath))
            {
                File.Delete(_dbPath);
            }
        }

        private static Task Migrate(ApplicationDbContext context) =>
            new DatabaseMigrator(context, NullLogger<DatabaseMigrator>.Instance).MigrateAsync();

        private SqliteDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<SqliteDbContext>()
                .UseSqlite($"Data Source={_dbPath}")
                .Options;
            return new SqliteDbContext(options);
        }
    }
}
