using System;

namespace CompeTournament.Tests
{
    public abstract class TestDatabase
    {
        public abstract string Provider { get; }
        public abstract string ConnectionString { get; }

        public abstract TestDatabase Copy();
        public abstract void Delete();

        public static TestDatabase New()
        {
            var server = Environment.GetEnvironmentVariable("TEST_SQLSERVER");
            return string.IsNullOrEmpty(server) ? new SqliteTestDatabase() : new SqlServerTestDatabase(server);
        }
    }
}
