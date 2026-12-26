using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace CompeTournament.Tests
{
    public class SqliteTestDatabase : TestDatabase
    {
        private readonly string _path = Path.Combine(Path.GetTempPath(), $"ct-test-{Guid.NewGuid():N}.db");

        public override string Provider => "Sqlite";
        public override string ConnectionString => $"Data Source={_path}";

        public override TestDatabase Copy()
        {
            var copy = new SqliteTestDatabase();
            File.Copy(_path, copy._path);
            return copy;
        }

        public override void Delete()
        {
            SqliteConnection.ClearAllPools();
            File.Delete(_path);
        }
    }
}
