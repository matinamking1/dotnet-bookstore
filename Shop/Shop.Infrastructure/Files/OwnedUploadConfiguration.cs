using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shop.Domain.Customers.Users;
using Shop.Infrastructure.Persistence;
namespace Shop.Infrastructure.Files
{
    internal sealed class OwnedUploadConfiguration : IEntityTypeConfiguration<OwnedUpload>
    {
        public void Configure(EntityTypeBuilder<OwnedUpload> builder)
        {
            builder.ToTable(DatabaseTables.OwnedUploads.Name, DatabaseTables.OwnedUploads.Schema);
            builder.HasKey(x => new { x.Area, x.FileName });
            builder.Property(x => x.Area).HasMaxLength(50);
            builder.Property(x => x.FileName).HasMaxLength(120);
            builder.HasIndex(x => x.UserId);
            builder.HasOne<User>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
