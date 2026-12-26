namespace CompeTournament.Backend.Data.Configurations
{
    using CompeTournament.Backend.Data.Entities;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class PlayConfig : IEntityTypeConfiguration<Play>
    {
        public void Configure(EntityTypeBuilder<Play> builder)
        {
            builder.HasIndex(x => new { x.Reference, x.ApplicationUserId }).IsUnique();
            builder.HasIndex(x => new { x.ApplicationUserId, x.PlacedAt });
            builder.HasIndex(x => new { x.ApplicationUserId, x.ClosedAt });
            builder.HasIndex(x => new { x.GroupId, x.ClosedAt });
            builder.HasIndex(x => new { x.Product, x.PlacedAt });
        }
    }
}
