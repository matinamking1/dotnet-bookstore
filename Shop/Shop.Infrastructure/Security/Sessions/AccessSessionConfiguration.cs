using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shop.Domain.Customers.Users;
using Shop.Infrastructure.Persistence;

namespace Shop.Infrastructure.Security.Sessions
{
    internal sealed class AccessSessionConfiguration : IEntityTypeConfiguration<AccessSession>
    {
        public void Configure(EntityTypeBuilder<AccessSession> builder)
        {
            builder.ToTable(DatabaseTables.AccessSessions.Name, DatabaseTables.AccessSessions.Schema);
            builder.HasKey(x => x.Id);
            builder.Property(x => x.AccessHash).HasMaxLength(64).IsRequired();
            builder.Property(x => x.RefreshHash).HasMaxLength(64).IsRequired();
            builder.HasIndex(x => x.AccessHash).IsUnique();
            builder.HasIndex(x => x.UserId);
            builder.HasIndex(x => x.RefreshExpiresAt);
            builder.Property(x => x.Version).IsConcurrencyToken();
            builder.HasOne<User>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
