using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shop.Infrastructure.Persistence;

namespace Shop.Infrastructure.Security.Sessions
{
    internal sealed class UsedRefreshTokenConfiguration : IEntityTypeConfiguration<UsedRefreshToken>
    {
        public void Configure(EntityTypeBuilder<UsedRefreshToken> builder)
        {
            builder.ToTable(DatabaseTables.UsedRefreshTokens.Name, DatabaseTables.UsedRefreshTokens.Schema);
            builder.HasKey(x => x.Hash);
            builder.Property(x => x.Hash).HasMaxLength(64);
            builder.HasOne<AccessSession>().WithMany().HasForeignKey(x => x.SessionId).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
