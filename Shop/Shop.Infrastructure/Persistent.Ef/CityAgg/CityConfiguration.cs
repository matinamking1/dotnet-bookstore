using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shop.Domain.CityAgg;
using Shop.Domain.StateAgg;

namespace Shop.Infrastructure.Persistent.Ef.CityAgg
{
    internal class CityConfiguration : IEntityTypeConfiguration<City>
    {
        public void Configure(EntityTypeBuilder<City> builder)
        {
            builder.ToTable("Cities", "address");

            builder.HasKey(x => x.Id);

            builder.HasOne<State>()
                .WithMany()
                .HasForeignKey(x => x.StateId);
        }
    }
}