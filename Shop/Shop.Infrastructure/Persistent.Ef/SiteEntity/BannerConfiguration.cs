using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shop.Domain.SiteEntity;

namespace Shop.Infrastructure.Persistent.Ef.SiteEntity
{
    internal class BannerConfiguration : IEntityTypeConfiguration<Banner>
    {
        public void Configure(EntityTypeBuilder<Banner> builder)
        {
            builder.Property(b => b.ImageName)
                .HasMaxLength(120).IsRequired();

            builder.Property(b => b.Link)
                .HasMaxLength(500).IsRequired();
        }
    }
}