namespace CompeTournament.Backend.Data
{
    using CompeTournament.Backend.Extensions;
    using Microsoft.EntityFrameworkCore;

    public class SqlServerDbContext : ApplicationDbContext
    {
        public SqlServerDbContext(DbContextOptions<SqlServerDbContext> options, ICurrentUserFactory currentUser = null)
            : base(options, currentUser)
        {
        }
    }
}
