using Shop.Infrastructure.Persistence;
using Shop.Domain.Shared.ValueObject;
using Shop.Infrastructure.Persistent.Ef.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shop.Domain.Customers.Users;
using Shop.Domain.Geography.Cities;
using Shop.Domain.Marketplace.Listings;
using Shop.Domain.Catalog.Books;
using Shop.Domain.Catalog.Editions;
using Shop.Domain.Marketplace.Sellers;
using Shop.Domain.Sales.Orders;

namespace Shop.Infrastructure.Persistent.Ef.Sales.Orders
{
    internal class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.ToTable(DatabaseTables.Orders.Name, DatabaseTables.Orders.Schema);
            builder.HasOne<User>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
            builder.HasIndex(x => x.UserId).IsUnique().HasFilter("[Status] = 0");
            builder.HasIndex(x => x.PaymentReference).IsUnique().HasFilter("[PaymentReference] IS NOT NULL");
            builder.Property(x => x.PaymentReference).HasMaxLength(150);
            builder.Property(x => x.Version).IsConcurrencyToken();
            builder.HasIndex(x => new { x.Status, x.ReservationExpiresAt });
            builder.OwnsOne(x => x.Address, address =>
            {
                address.WithOwner().HasForeignKey("OrderId");
                address.ToTable(DatabaseTables.OrderAddresses.Name, DatabaseTables.OrderAddresses.Schema);
                address.HasOne<City>().WithMany().HasForeignKey(x => x.CityId).OnDelete(DeleteBehavior.Restrict);
                address.Property(x => x.PostalCode).HasMaxLength(10).IsRequired();
                address.Property(x => x.PostalAddress).HasMaxLength(500).IsRequired();
                address.Property(x => x.PhoneNumber).HasMaxLength(11).IsRequired();
                address.Property(x => x.Name).HasMaxLength(50).IsRequired();
                address.Property(x => x.Family).HasMaxLength(50).IsRequired();
                address.Property(x => x.NationalCode).HasMaxLength(10).IsRequired();
            });
            builder.OwnsMany(x => x.OrderItems, item =>
            {
                item.ToTable(DatabaseTables.OrderItems.Name, DatabaseTables.OrderItems.Schema, table =>
                    table.HasCheckConstraint("CK_OrderItems_QuantityPrice", "[Count] > 0 AND [Price] > 0"));
                item.WithOwner().HasForeignKey("OrderId");
                item.HasKey(x => x.Id);
                item.Property(x => x.Id).ValueGeneratedOnAdd();
                item.HasOne<Listing>().WithMany().HasForeignKey(x => x.ListingId).OnDelete(DeleteBehavior.Restrict);
                item.HasIndex(x => new { x.OrderId, x.ListingId }).IsUnique();
                item.Property(x => x.Price).HasPrecision(18, 2);
                item.Ignore(x => x.TotalPrice);
                item.OwnsOne(x => x.Book, snapshot =>
                {
                    snapshot.WithOwner().HasForeignKey("OrderItemId");
                    snapshot.HasOne<Book>().WithMany().HasForeignKey(x => x.BookId).OnDelete(DeleteBehavior.Restrict);
                    snapshot.HasOne<BookEdition>().WithMany().HasForeignKey(x => x.BookEditionId).OnDelete(DeleteBehavior.Restrict);
                    snapshot.HasOne<Seller>().WithMany().HasForeignKey(x => x.SellerId).OnDelete(DeleteBehavior.Restrict);
                    snapshot.Property(x => x.Title).HasMaxLength(200).IsRequired();
                    snapshot.Property(x => x.Isbn).HasMaxLength(13);
                    snapshot.Property(x => x.Publisher).HasMaxLength(200).IsRequired();
                    snapshot.Property(x => x.Translator).HasMaxLength(200);
                    snapshot.Property(x => x.ShopName).HasMaxLength(200).IsRequired();
                    snapshot.Property(x => x.Slug).HasConversion<SlugConverter>().HasMaxLength(Slug.MaximumLength).IsRequired();
                    snapshot.Property(x => x.ImageName).HasMaxLength(120).IsRequired();
                    snapshot.Property(x => x.ConditionDescription).HasMaxLength(2000).IsRequired();
                });
                item.Navigation(x => x.Book).IsRequired();
            });
            builder.OwnsMany(x => x.Shipments, shipment =>
            {
                shipment.ToTable(DatabaseTables.OrderShipments.Name, DatabaseTables.OrderShipments.Schema);
                shipment.WithOwner().HasForeignKey("OrderId");
                shipment.HasKey(x => x.Id);
                shipment.Property(x => x.Id).ValueGeneratedOnAdd();
                shipment.HasIndex("OrderId", nameof(OrderShipment.SellerId)).IsUnique();
                shipment.HasOne<Seller>().WithMany().HasForeignKey(x => x.SellerId).OnDelete(DeleteBehavior.Restrict);
                shipment.Property(x => x.ShippingCost).HasPrecision(18, 2);
                shipment.Property(x => x.TrackingCode).HasMaxLength(100);
            });
            builder.OwnsOne(x => x.Discount, discount =>
            {
                discount.WithOwner().HasForeignKey("OrderId");
                discount.Property(x => x.DiscountTitle).IsRequired().HasMaxLength(100);
                discount.Property(x => x.DiscountAmount).HasPrecision(18, 2);
            });
            builder.OwnsOne(x => x.ShippingMethod, shipping =>
            {
                shipping.WithOwner().HasForeignKey("OrderId");
                shipping.Ignore(x => x.ShippingType);
                shipping.Property(x => x.ShipingType).IsRequired().HasMaxLength(100);
                shipping.Property(x => x.ShippingCost).HasPrecision(18, 2);
            });
            builder.Ignore(x => x.TotalPrice);
            builder.Ignore(x => x.Subtotal);
            builder.Ignore(x => x.ItemCount);
        }
    }
}
