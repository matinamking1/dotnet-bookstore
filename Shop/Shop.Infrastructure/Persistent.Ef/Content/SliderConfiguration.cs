using Shop.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shop.Domain.Content;

namespace Shop.Infrastructure.Persistent.Ef.Content
{
    internal class SliderConfiguration : IEntityTypeConfiguration<Slider>
    {
        public void Configure(EntityTypeBuilder<Slider> builder)
        {
            builder.ToTable(DatabaseTables.Sliders.Name, DatabaseTables.Sliders.Schema);
            builder.Property(b => b.ImageName)
                .HasMaxLength(120).IsRequired();

            builder.Property(b => b.Title)
                .HasMaxLength(120);

            builder.Property(b => b.Link)
                .HasMaxLength(500);
        }
    }
}