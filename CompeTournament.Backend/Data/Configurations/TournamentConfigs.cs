namespace CompeTournament.Backend.Data.Configurations
{
    using CompeTournament.Backend.Data.Entities;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class GroupConfig : IEntityTypeConfiguration<Group>
    {
        public void Configure(EntityTypeBuilder<Group> builder)
        {
            builder.HasIndex(x => x.InviteCode).IsUnique();
        }
    }

    public class GroupUserConfig : IEntityTypeConfiguration<GroupUser>
    {
        public void Configure(EntityTypeBuilder<GroupUser> builder)
        {
            builder.HasIndex(x => new { x.GroupId, x.ApplicationUserId }).IsUnique();
        }
    }

    public class PredictionConfig : IEntityTypeConfiguration<Prediction>
    {
        public void Configure(EntityTypeBuilder<Prediction> builder)
        {
            builder.HasIndex(x => new { x.MatchId, x.CreatedBy }).IsUnique();
        }
    }
}
