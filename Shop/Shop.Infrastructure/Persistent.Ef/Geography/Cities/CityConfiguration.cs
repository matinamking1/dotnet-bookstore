using Shop.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shop.Domain.Geography.Cities;
using Shop.Domain.Geography.States;

namespace Shop.Infrastructure.Persistent.Ef.Geography.Cities
{
    internal class CityConfiguration : IEntityTypeConfiguration<City>
    {
        public void Configure(EntityTypeBuilder<City> builder)
        {
            builder.ToTable(DatabaseTables.Cities.Name, DatabaseTables.Cities.Schema);

            builder.HasKey(x => x.Id);
            builder.HasIndex(x => new { x.StateId, x.Name }).IsUnique();

            builder.HasOne<State>()
                .WithMany()
                .HasForeignKey(x => x.StateId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
