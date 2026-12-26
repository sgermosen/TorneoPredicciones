using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CompeTournament.Backend.Data;
using CompeTournament.Backend.Data.Entities;
using CompeTournament.Shared.Groups;
using CompeTournament.Shared.Wallets;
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
        public async Task Migrate_merges_duplicated_memberships_and_predictions()
        {
            using (var context = CreateContext())
            {
                await context.GetService<IMigrator>().MigrateAsync("Initial");
                foreach (var sql in new[]
                {
                    "INSERT INTO Users (Id, Name, Lastname, EmailConfirmed, PhoneNumberConfirmed, TwoFactorEnabled, LockoutEnabled, AccessFailedCount) VALUES ('u1', 'Ana', 'Pérez', 1, 0, 0, 0, 0)",
                    "INSERT INTO TournamentTypes (Id, Name, Active) VALUES (1, 'Por marcador', 1)",
                    "INSERT INTO Statuses (Id, Name, Active) VALUES (1, 'Pendiente de iniciar', 1)",
                    "INSERT INTO Groups (Id, Name, Active, Deleted, IsPublic, CreditsEnabled, InitialCredits, PredictionCost, InviteCode, TournamentTypeId) VALUES (1, 'Uno', 1, 0, 1, 1, 0, 0, 'CODIGO', 1), (2, 'Dos', 1, 0, 1, 1, 0, 0, 'CODIGO', 1)",
                    "INSERT INTO GroupUsers (Id, Active, Deleted, GroupId, ApplicationUserId, IsAccepted, IsBlocked, Points, Credits) VALUES (1, 1, 0, 1, 'u1', 1, 0, 3, 12), (2, 1, 0, 1, 'u1', 1, 0, 0, 0)",
                    "INSERT INTO CreditTransactions (Id, Active, Deleted, GroupUserId, Amount, BalanceAfter) VALUES (1, 1, 0, 1, 5, 5), (2, 1, 0, 2, 5, 5)",
                    "INSERT INTO Leagues (Id, Name, Active, Deleted, GroupId) VALUES (1, 'Liga', 1, 0, 1)",
                    "INSERT INTO Teams (Id, Name, Active, Deleted, LeagueId) VALUES (1, 'A', 1, 0, 1), (2, 'B', 1, 0, 1)",
                    "INSERT INTO Matches (Id, Active, Deleted, DateTime, LocalId, VisitorId, StatusId, GroupId) VALUES (1, 1, 0, '2026-12-26 00:00:00', 1, 2, 1, 1)",
                    "INSERT INTO Predictions (Id, Active, Deleted, CreatedBy, MatchId, LocalPoints, VisitorPoints, IsBanker, AdquiredPoints) VALUES (1, 1, 0, 'u1', 1, 0, 0, 0, 0), (2, 1, 0, 'u1', 1, 2, 1, 0, 0)"
                })
                {
                    await context.Database.ExecuteSqlRawAsync(sql);
                }
            }

            using (var context = CreateContext())
            {
                await Migrate(context);

                var member = await context.GroupUsers.SingleAsync();
                Assert.Equal(1, member.Id);
                Assert.Equal(GroupRole.Owner, member.Role);
                Assert.Equal(2, (await context.Predictions.SingleAsync()).LocalPoints);
                Assert.Equal("CODIGO", (await context.Groups.FirstAsync(g => g.Id == 1)).InviteCode);
                Assert.Null((await context.Groups.FirstAsync(g => g.Id == 2)).InviteCode);
            }
        }

        [Fact]
        public async Task Migrate_moves_group_credits_to_the_wallet_ledger()
        {
            using (var context = CreateContext())
            {
                await context.GetService<IMigrator>().MigrateAsync("GroupRules");
                foreach (var sql in new[]
                {
                    "INSERT INTO Users (Id, Name, Lastname, EmailConfirmed, PhoneNumberConfirmed, TwoFactorEnabled, LockoutEnabled, AccessFailedCount) VALUES ('u1', 'Ana', 'Pérez', 1, 0, 0, 0, 0), ('u2', 'Luis', 'Gómez', 1, 0, 0, 0, 0)",
                    "INSERT INTO TournamentTypes (Id, Name, Active) VALUES (1, 'Por posiciones (ciclismo, natación, lotería)', 1)",
                    "INSERT INTO Groups (Id, Name, Active, Deleted, IsPublic, CreditsEnabled, InitialCredits, PredictionCost, PredictionCutoffMinutes, InviteCode, TournamentTypeId) VALUES (7, 'Peña', 1, 0, 1, 1, 0, 0, 0, 'CODIGO', 1)",
                    "INSERT INTO GroupUsers (Id, Active, Deleted, GroupId, ApplicationUserId, IsAccepted, IsBlocked, Points, Credits) VALUES (1, 1, 0, 7, 'u1', 1, 0, 3, 12), (2, 1, 0, 7, 'u2', 1, 0, 0, 0)",
                    "INSERT INTO CreditTransactions (Id, Active, Deleted, GroupUserId, Amount, BalanceAfter, Reason, CreatedAt) VALUES (1, 1, 0, 1, 15, 15, 'InitialGrant', '2026-12-20 10:00:00'), (2, 1, 0, 1, -5, 10, 'Spent', '2026-12-21 10:00:00'), (3, 1, 0, 1, -2, 8, 'Redeemed', '2026-12-22 10:00:00')"
                })
                {
                    await context.Database.ExecuteSqlRawAsync(sql);
                }
            }

            using (var context = CreateContext())
            {
                await Migrate(context);

                var points = await context.Wallets.Include(w => w.Entries).SingleAsync(w => w.Kind == WalletKind.GroupPoints);
                Assert.Equal("u1", points.ApplicationUserId);
                Assert.Equal(1, points.Balance);
                Assert.Equal(1, points.Entries.Sum(e => e.Amount));

                var wallet = await context.Wallets.Include(w => w.Entries).SingleAsync(w => w.Kind == WalletKind.Group);
                Assert.Equal("u1", wallet.ApplicationUserId);
                Assert.Equal(WalletKind.Group, wallet.Kind);
                Assert.Equal(7, wallet.ScopeId);
                Assert.Equal(12, wallet.Balance);
                Assert.Equal(12, wallet.Entries.Sum(e => e.Amount));
                Assert.Equal(new[] { "InitialGrant", "Spent", "Redeemed", "AdminAdjustment" }, wallet.Entries.OrderBy(e => e.Id).Select(e => e.Reason));
                Assert.DoesNotContain("loter", (await context.TournamentTypes.SingleAsync()).Name);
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
