using System;
using CompeTournament.Backend;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace CompeTournament.Tests
{
    public class ApiFactory : WebApplicationFactory<Program>
    {
        private static readonly Lazy<TestDatabase> SeededDatabase = new(CreateSeededDatabase);

        private readonly TestDatabase _database;
        private readonly bool _keepDatabase;

        public ApiFactory()
        {
            _database = SeededDatabase.Value.Copy();
        }

        private ApiFactory(TestDatabase database)
        {
            _database = database;
            _keepDatabase = true;
        }

        public ApiFactory Restarted() => new(_database);

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development");
            builder.UseSetting("Database:Provider", _database.Provider);
            builder.UseSetting($"ConnectionStrings:{_database.Provider}Cnn", _database.ConnectionString);
            builder.UseSetting("Tokens:Key", "integration-test-signing-key-should-be-long-enough-0123456789");
            builder.UseSetting("Seed:DefaultPassword", "Torneo2026");
            builder.UseSetting("Scheduler:Enabled", "false");
            builder.UseSetting("Betting:LiveDelaySeconds", "0");
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            if (disposing && !_keepDatabase)
            {
                _database.Delete();
            }
        }

        private static TestDatabase CreateSeededDatabase()
        {
            var database = TestDatabase.New();
            using (var factory = new ApiFactory(database))
            {
                factory.CreateClient().Dispose();
            }

            AppDomain.CurrentDomain.ProcessExit += (_, _) => database.Delete();
            return database;
        }
    }
}
