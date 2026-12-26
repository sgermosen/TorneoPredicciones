using System;
using Microsoft.Data.SqlClient;

namespace CompeTournament.Tests
{
    public class SqlServerTestDatabase : TestDatabase
    {
        private readonly string _server;
        private readonly string _name = $"ct_test_{Guid.NewGuid():N}";
        private readonly Lazy<string> _backup;

        public SqlServerTestDatabase(string server)
        {
            _server = server;
            _backup = new Lazy<string>(CreateBackup);
        }

        public override string Provider => "SqlServer";
        public override string ConnectionString =>
            new SqlConnectionStringBuilder(_server) { InitialCatalog = _name, MultipleActiveResultSets = true }.ConnectionString;

        public override TestDatabase Copy()
        {
            var copy = new SqlServerTestDatabase(_server);
            Run($@"
                DECLARE @folder nvarchar(400) = CAST(SERVERPROPERTY('InstanceDefaultDataPath') AS nvarchar(400));
                DECLARE @data nvarchar(500) = @folder + N'{copy._name}.mdf';
                DECLARE @log nvarchar(500) = @folder + N'{copy._name}.ldf';
                RESTORE DATABASE [{copy._name}] FROM DISK = N'{_backup.Value}'
                    WITH MOVE N'{_name}' TO @data, MOVE N'{_name}_log' TO @log;");
            return copy;
        }

        public override void Delete()
        {
            SqlConnection.ClearAllPools();
            Run($@"
                IF DB_ID(N'{_name}') IS NOT NULL
                BEGIN
                    ALTER DATABASE [{_name}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
                    DROP DATABASE [{_name}];
                END");
            if (_backup.IsValueCreated)
            {
                Run($@"
                    DECLARE @file nvarchar(500) = CAST(SERVERPROPERTY('InstanceDefaultBackupPath') AS nvarchar(400)) + N'/{_backup.Value}';
                    EXEC master.sys.xp_delete_files @file;");
            }
        }

        private string CreateBackup()
        {
            Run($"BACKUP DATABASE [{_name}] TO DISK = N'{_name}.bak' WITH INIT;");
            return $"{_name}.bak";
        }

        private void Run(string sql)
        {
            using var connection = new SqlConnection(_server);
            connection.Open();
            using var command = new SqlCommand(sql, connection) { CommandTimeout = 120 };
            command.ExecuteNonQuery();
        }
    }
}
