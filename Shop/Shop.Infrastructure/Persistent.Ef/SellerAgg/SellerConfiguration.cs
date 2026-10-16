using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shop.Domain.Customers.Users;
using Shop.Domain.Marketplace.Sellers;

namespace Shop.Infrastructure.Persistent.Ef.SellerAgg
{
    internal class SellerConfiguration : IEntityTypeConfiguration<Seller>
    {
        public void Configure(EntityTypeBuilder<Seller> builder)
        {
            builder.ToTable("Sellers", "seller");
            builder.HasIndex(x => x.NationalCode).IsUnique();
            builder.HasIndex(x => x.UserId).IsUnique();
            builder.HasOne<User>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
            builder.Property(x => x.NationalCode).IsRequired().HasMaxLength(10).IsUnicode(false);
            builder.Property(x => x.ShopName).IsRequired().HasMaxLength(200);
            builder.Property(x => x.Version).IsConcurrencyToken();
        }
    }
}
