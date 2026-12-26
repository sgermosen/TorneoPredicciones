namespace CompeTournament.Backend.Data.Configurations
{
    using CompeTournament.Backend.Data.Entities;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class WalletConfig : IEntityTypeConfiguration<Wallet>
    {
        public void Configure(EntityTypeBuilder<Wallet> builder)
        {
            builder.HasIndex(x => new { x.ApplicationUserId, x.Kind, x.ScopeId }).IsUnique();
            builder.HasIndex(x => new { x.Kind, x.ScopeId });
        }
    }

    public class WalletEntryConfig : IEntityTypeConfiguration<WalletEntry>
    {
        public void Configure(EntityTypeBuilder<WalletEntry> builder)
        {
            builder.HasIndex(x => x.IdempotencyKey).IsUnique();
            builder.HasIndex(x => new { x.WalletId, x.CreatedAt });
            builder.HasIndex(x => x.Reference);
        }
    }
}
