namespace CompeTournament.Backend.Data.Configurations
{
    using CompeTournament.Backend.Data.Entities;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class SportConfig : IEntityTypeConfiguration<Sport>
    {
        public void Configure(EntityTypeBuilder<Sport> builder)
        {
            builder.HasIndex(x => x.Code).IsUnique();
        }
    }

    public class CompetitionConfig : IEntityTypeConfiguration<Competition>
    {
        public void Configure(EntityTypeBuilder<Competition> builder)
        {
            builder.HasIndex(x => new { x.Provider, x.ExternalId }).IsUnique();
        }
    }

    public class CompetitorConfig : IEntityTypeConfiguration<Competitor>
    {
        public void Configure(EntityTypeBuilder<Competitor> builder)
        {
            builder.HasIndex(x => new { x.CompetitionId, x.ExternalId }).IsUnique();
        }
    }

    public class SportEventConfig : IEntityTypeConfiguration<SportEvent>
    {
        public void Configure(EntityTypeBuilder<SportEvent> builder)
        {
            builder.HasIndex(x => new { x.Provider, x.ExternalId }).IsUnique();
            builder.HasIndex(x => new { x.Status, x.StartsAt });
            builder.HasIndex(x => new { x.CompetitionId, x.StartsAt });
        }
    }

    public class EventEntrantConfig : IEntityTypeConfiguration<EventEntrant>
    {
        public void Configure(EntityTypeBuilder<EventEntrant> builder)
        {
            builder.HasIndex(x => new { x.SportEventId, x.Number }).IsUnique();
        }
    }

    public class SelectionConfig : IEntityTypeConfiguration<Selection>
    {
        public void Configure(EntityTypeBuilder<Selection> builder)
        {
            builder.HasIndex(x => new { x.MarketId, x.Code }).IsUnique();
        }
    }

    public class OddsChangeConfig : IEntityTypeConfiguration<OddsChange>
    {
        public void Configure(EntityTypeBuilder<OddsChange> builder)
        {
            builder.HasIndex(x => new { x.SelectionId, x.ChangedAt });
        }
    }

    public class FavoriteConfig : IEntityTypeConfiguration<Favorite>
    {
        public void Configure(EntityTypeBuilder<Favorite> builder)
        {
            builder.HasIndex(x => new { x.ApplicationUserId, x.Kind, x.Key }).IsUnique();
        }
    }
}
