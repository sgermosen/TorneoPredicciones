namespace CompeTournament.Backend.Data
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Design;

    public class SqliteDesignTimeFactory : IDesignTimeDbContextFactory<SqliteDbContext>
    {
        public SqliteDbContext CreateDbContext(string[] args)
        {
            var options = new DbContextOptionsBuilder<SqliteDbContext>()
                .UseSqlite("Data Source=design.db")
                .Options;
            return new SqliteDbContext(options);
        }
    }

    public class SqlServerDesignTimeFactory : IDesignTimeDbContextFactory<SqlServerDbContext>
    {
        public SqlServerDbContext CreateDbContext(string[] args)
        {
            var options = new DbContextOptionsBuilder<SqlServerDbContext>()
                .UseSqlServer("Server=localhost;Database=Design;Integrated Security=true")
                .Options;
            return new SqlServerDbContext(options);
        }
    }
}
