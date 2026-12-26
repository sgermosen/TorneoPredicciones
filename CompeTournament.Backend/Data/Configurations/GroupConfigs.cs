namespace CompeTournament.Backend.Data.Configurations
{
    using CompeTournament.Backend.Data.Entities;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class GroupLogEntryConfig : IEntityTypeConfiguration<GroupLogEntry>
    {
        public void Configure(EntityTypeBuilder<GroupLogEntry> builder)
        {
            builder.HasIndex(x => new { x.GroupId, x.Id });
        }
    }
}
