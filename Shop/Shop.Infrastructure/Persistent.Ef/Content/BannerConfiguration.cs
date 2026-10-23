using Shop.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shop.Domain.Content;

namespace Shop.Infrastructure.Persistent.Ef.Content
{
    internal class BannerConfiguration : IEntityTypeConfiguration<Banner>
    {
        public void Configure(EntityTypeBuilder<Banner> builder)
        {
            builder.ToTable(DatabaseTables.Banners.Name, DatabaseTables.Banners.Schema);
            builder.Property(b => b.ImageName)
                .HasMaxLength(120).IsRequired();

            builder.Property(b => b.Link)
                .HasMaxLength(500).IsRequired();
        }
    }
}