namespace CompeTournament.Backend.Data
{
    using CompeTournament.Backend.Extensions;
    using Microsoft.EntityFrameworkCore;

    public class SqliteDbContext : ApplicationDbContext
    {
        public SqliteDbContext(DbContextOptions<SqliteDbContext> options, ICurrentUserFactory currentUser = null)
            : base(options, currentUser)
        {
        }
    }
}
