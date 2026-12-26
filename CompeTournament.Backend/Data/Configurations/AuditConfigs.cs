namespace CompeTournament.Backend.Data.Configurations
{
    using CompeTournament.Backend.Data.Entities;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class AuditEventConfig : IEntityTypeConfiguration<AuditEvent>
    {
        public void Configure(EntityTypeBuilder<AuditEvent> builder)
        {
            builder.HasIndex(x => x.PreviousHash).IsUnique();
            builder.HasIndex(x => new { x.Entity, x.EntityId });
            builder.HasIndex(x => new { x.ApplicationUserId, x.OccurredAt });
        }
    }
}
