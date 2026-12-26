namespace CompeTournament.Backend.Data.Configurations
{
    using CompeTournament.Backend.Data.Entities;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class BetConfig : IEntityTypeConfiguration<Bet>
    {
        public void Configure(EntityTypeBuilder<Bet> builder)
        {
            builder.HasIndex(x => x.Code).IsUnique();
            builder.HasIndex(x => new { x.ApplicationUserId, x.RequestId }).IsUnique();
            builder.HasIndex(x => new { x.ApplicationUserId, x.Status, x.PlacedAt });
            builder.HasIndex(x => new { x.GroupId, x.PlacedAt });
            builder.HasIndex(x => x.ContestEntryId);
        }
    }

    public class BetLegConfig : IEntityTypeConfiguration<BetLeg>
    {
        public void Configure(EntityTypeBuilder<BetLeg> builder)
        {
            builder.HasIndex(x => new { x.SportEventId, x.Status });
        }
    }

    public class VoucherConfig : IEntityTypeConfiguration<Voucher>
    {
        public void Configure(EntityTypeBuilder<Voucher> builder)
        {
            builder.HasIndex(x => x.IdempotencyKey).IsUnique();
            builder.HasIndex(x => new { x.ApplicationUserId, x.UsedAt, x.ExpiresAt });
        }
    }
}
