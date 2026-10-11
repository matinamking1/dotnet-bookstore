using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shop.Domain.StateAgg;

namespace Shop.Infrastructure.Persistent.Ef.StateAgg
{
    internal class StateConfiguration : IEntityTypeConfiguration<State>
    {
        public void Configure(EntityTypeBuilder<State> builder)
        {
            throw new NotImplementedException();
        }
    }
}