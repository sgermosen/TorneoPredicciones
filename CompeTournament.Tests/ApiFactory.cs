using System;
using System.IO;
using CompeTournament.Backend;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;

namespace CompeTournament.Tests
{
    public class ApiFactory : WebApplicationFactory<Program>
    {
        private static readonly Lazy<string> SeededDatabase = new(CreateSeededDatabase);

        private readonly string _dbPath;
        private readonly bool _keepDatabase;

        public ApiFactory()
        {
            _dbPath = NewDatabasePath();
            File.Copy(SeededDatabase.Value, _dbPath);
        }

        private ApiFactory(string dbPath)
        {
            _dbPath = dbPath;
            _keepDatabase = true;
        }

        public ApiFactory Restarted() => new(_dbPath);

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development");
            builder.UseSetting("Database:Provider", "Sqlite");
            builder.UseSetting("ConnectionStrings:SqliteCnn", $"Data Source={_dbPath}");
            builder.UseSetting("Tokens:Key", "integration-test-signing-key-should-be-long-enough-0123456789");
            builder.UseSetting("Seed:DefaultPassword", "Torneo2026");
            builder.UseSetting("Scheduler:Enabled", "false");
            builder.UseSetting("Betting:LiveDelaySeconds", "0");
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            SqliteConnection.ClearAllPools();
            if (!_keepDatabase && File.Exists(_dbPath))
            {
                File.Delete(_dbPath);
            }
        }

        private static string CreateSeededDatabase()
        {
            var path = NewDatabasePath();
            using (var factory = new ApiFactory(path))
            {
                factory.CreateClient().Dispose();
            }

            AppDomain.CurrentDomain.ProcessExit += (_, _) => File.Delete(path);
            return path;
        }

        private static string NewDatabasePath() =>
            Path.Combine(Path.GetTempPath(), $"ct-test-{Guid.NewGuid():N}.db");
    }
}
