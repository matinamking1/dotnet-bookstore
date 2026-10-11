using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shop.Domain.CityAgg;
using Shop.Domain.OrderAgg;
using Shop.Domain.UserAgg;

namespace Shop.Infrastructure.Persistent.Ef.OrderAgg
{
    internal class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.ToTable("Orders", "order");

            builder.HasKey(x => x.Id);

            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .IsRequired();

            builder.HasIndex(b => b.UserId);

            builder.Property(x => x.Status)
                .IsRequired();

            builder.OwnsOne(x => x.Address, option =>
            {
                option.ToTable("OrderAddress", "order");

                option.HasKey(x => x.Id);

                option.HasOne<City>()
                    .WithMany()
                    .HasForeignKey(x => x.CityId)
                    .OnDelete(DeleteBehavior.NoAction);

                option.Property(x => x.PostalCode)
                    .IsRequired()
                    .HasMaxLength(40);

                option.Property(x => x.PostalAddress)
                    .IsRequired()
                    .HasMaxLength(500);

                option.Property(x => x.PhoneNumber)
                    .IsRequired()
                    .HasMaxLength(15);

                option.Property(x => x.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                option.Property(x => x.Family)
                    .IsRequired()
                    .HasMaxLength(100);

                option.Property(x => x.NationalCode)
                    .IsRequired()
                    .HasMaxLength(11);
            });

            builder.OwnsMany(x => x.OrderItems, option =>
            {
                option.ToTable("OrderItems", "order");

                option.HasKey(x => x.Id);

                option.HasIndex(b => b.InventoryId);

                option.HasIndex(b => b.OrderId);

                option.Ignore(x => x.TotalPrice);
            });

            builder.OwnsOne(x => x.Discount, option =>
            {
                option.Property(x => x.DiscountTitle)
                    .IsRequired()
                    .HasMaxLength(100);
            });

            builder.OwnsOne(x => x.ShippingMethod, option =>
            {
                option.Property(x => x.ShipingType)
                    .IsRequired(false)
                    .HasMaxLength(100);
            });

            builder.Ignore(x => x.TotalPrice);

            builder.Ignore(x => x.ItemCount);

            builder.Property(x => x.CreatedAt);
        }
    }
}