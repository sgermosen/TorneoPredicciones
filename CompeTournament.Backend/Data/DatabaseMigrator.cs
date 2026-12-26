namespace CompeTournament.Backend.Data
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Infrastructure;
    using Microsoft.EntityFrameworkCore.Migrations;
    using Microsoft.EntityFrameworkCore.Storage;
    using Microsoft.Extensions.Logging;
    using System.Linq;
    using System.Threading.Tasks;

    public class DatabaseMigrator
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<DatabaseMigrator> _logger;

        public DatabaseMigrator(ApplicationDbContext context, ILogger<DatabaseMigrator> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task MigrateAsync()
        {
            await BaselineExistingDatabaseAsync();
            await _context.Database.MigrateAsync();
        }

        private async Task BaselineExistingDatabaseAsync()
        {
            var creator = _context.GetService<IRelationalDatabaseCreator>();
            var history = _context.GetService<IHistoryRepository>();

            if (!await creator.ExistsAsync() || await history.ExistsAsync() || !await creator.HasTablesAsync())
            {
                return;
            }

            var initial = _context.Database.GetMigrations().First();
            _logger.LogWarning("La base de datos existe sin historial de migraciones; se marca {Migration} como aplicada.", initial);

            await _context.Database.ExecuteSqlRawAsync(history.GetCreateScript());
            await _context.Database.ExecuteSqlRawAsync(history.GetInsertScript(new HistoryRow(initial, ProductInfo.GetVersion())));
        }
    }
}
