namespace CompeTournament.Backend.Data
{
    using CompeTournament.Backend.Data.Configurations;
    using CompeTournament.Backend.Data.Entities;
    using CompeTournament.Backend.Extensions;
    using CompeTournament.Backend.Helpers;
    using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
    using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;

    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>, IDataProtectionKeyContext
    {
        private readonly ICurrentUserFactory _currentUser;
        public ApplicationDbContext(DbContextOptions options, ICurrentUserFactory currentUser = null) : base(options)
        {
            _currentUser = currentUser;
        }

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            var cascadeFKs = modelBuilder.Model.GetEntityTypes()
                .SelectMany(t => t.GetForeignKeys())
                .Where(fk => !fk.IsOwnership && fk.DeleteBehavior == DeleteBehavior.Cascade);

            foreach (var fk in cascadeFKs)
                fk.DeleteBehavior = DeleteBehavior.Restrict;

            base.OnModelCreating(modelBuilder);
            AddMyFilters(ref modelBuilder);
            // modelBuilder.ApplyAllConfigurations();
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
            //registering the configurations for all the classes
            //  new ApplicationUserConfig(modelBuilder.Entity<ApplicationUser>());
            // new OwnerConfig(modelBuilder.Entity<Owner>());
            //new ShopConfig(modelBuilder.Entity<Shop>());

            //if I want to remove the AspNet prefix from the identity tables
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                var table = entityType.GetTableName();
                if (table != null && table.StartsWith("AspNet"))
                {
                    entityType.SetTableName(table.Substring(6));
                }
            };


        }

        #region Tables
        public DbSet<UserType> UserTypes { get; set; }
        public DbSet<Status> Statuses { get; set; }
        public DbSet<TournamentType> TournamentTypes { get; set; }
        public DbSet<Tournament> Tournaments { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<League> Leagues { get; set; }
        public DbSet<GroupUser> GroupUsers { get; set; }
        public DbSet<GroupLogEntry> GroupLogEntries { get; set; }
        public DbSet<Play> Plays { get; set; }
        public DbSet<JobState> JobStates { get; set; }
        public DbSet<NotificationSetting> NotificationSettings { get; set; }
        public DbSet<AuditEvent> AuditEvents { get; set; }
        public DbSet<Team> Teams { get; set; }
        public DbSet<Match> Matches { get; set; }
        public DbSet<Wallet> Wallets { get; set; }
        public DbSet<WalletEntry> WalletEntries { get; set; }
        public DbSet<Sport> Sports { get; set; }
        public DbSet<Competition> Competitions { get; set; }
        public DbSet<Competitor> Competitors { get; set; }
        public DbSet<SportEvent> SportEvents { get; set; }
        public DbSet<EventEntrant> EventEntrants { get; set; }
        public DbSet<Market> Markets { get; set; }
        public DbSet<Selection> Selections { get; set; }
        public DbSet<OddsChange> OddsChanges { get; set; }
        public DbSet<Favorite> Favorites { get; set; }
        public DbSet<Bet> Bets { get; set; }
        public DbSet<BetLeg> BetLegs { get; set; }
        public DbSet<Voucher> Vouchers { get; set; }
        public DbSet<GroupBettingRules> GroupBettingRules { get; set; }
        public DbSet<RedemptionItem> RedemptionItems { get; set; }
        public DbSet<Redemption> Redemptions { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Duel> Duels { get; set; }
        public DbSet<Prediction> Predictions { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<MatchComment> MatchComments { get; set; }
        public DbSet<DeviceToken> DeviceTokens { get; set; }
        public DbSet<DataProtectionKey> DataProtectionKeys { get; set; }
        #endregion

        public override int SaveChanges()
        {
            MakeAudit();
            return base.SaveChanges();
        }

        public override async Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default(CancellationToken))
        {
            MakeAudit();
            return await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default(CancellationToken))
        {
            MakeAudit();
            return await base.SaveChangesAsync(cancellationToken);
        }

        private void MakeAudit()
        {
            var modifiedEntries = ChangeTracker.Entries().Where(
                x => x.Entity is AuditEntity
                    && (
                    x.State == EntityState.Added
                    || x.State == EntityState.Modified
                )
            );

            var user = new CurrentUser();

            if (_currentUser != null)
            {
                user = _currentUser.Get;
            }

            foreach (var entry in modifiedEntries)
            {
                var entity = entry.Entity as AuditEntity;

                if (entity != null)
                {
                    var date = DateTime.UtcNow;
                    string userId = user.UserId;

                    if (entry.State == EntityState.Added)
                    {
                        entity.CreatedAt = date;
                        entity.CreatedBy = userId;
                    }
                    else if (entity is ISoftDeleted && ((ISoftDeleted)entity).Deleted)
                    {
                        entity.DeletedAt = date;
                        //  entity.DeletedBy = userId;
                    }

                    Entry(entity).Property(x => x.CreatedAt).IsModified = false;
                    Entry(entity).Property(x => x.CreatedBy).IsModified = false;

                    entity.UpdatedAt = date;
                    // entity.UpdatedBy = userId;
                }
            }
        }

        private void AddMyFilters(ref ModelBuilder modelBuilder)
        {
            var user = new CurrentUser();

            if (_currentUser != null)
            {
                user = _currentUser.Get;
            }

            #region SoftDeleted
            //modelBuilder.Entity<ApplicationUser>().HasQueryFilter(x => x.Owner.Id == user.OwnerId && !x.Deleted);
            //modelBuilder.Entity<Wallet>().HasQueryFilter(x => x.CreatedUser.Owner.Id == user.OwnerId && !x.State);
            // modelBuilder.Entity<ApplicationUser>().HasQueryFilter(x => !x.Deleted);
            //modelBuilder.Entity<Course>().HasQueryFilter(x => !x.Deleted);
            //modelBuilder.Entity<Doctor>().HasQueryFilter(x => !x.Deleted);
            //modelBuilder.Entity<Patient>().HasQueryFilter(x => !x.Deleted);
            //modelBuilder.Entity<Person>().HasQueryFilter(x => !x.Deleted);
            //modelBuilder.Entity<Owner>().HasQueryFilter(x => !x.Deleted);
            //modelBuilder.Entity<Shop>().HasQueryFilter(x => !x.Deleted);

            // modelBuilder.Entity<Wallet>().HasQueryFilter(x => !x.State);
            //modelBuilder.Entity<LikesPerPhoto>().HasQueryFilter(x => !x.Deleted);
            //modelBuilder.Entity<Photo>().HasQueryFilter(x => !x.Deleted);
            #endregion
        }
    }
}
