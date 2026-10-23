using Shop.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shop.Domain.Catalog.Editions;
using Shop.Domain.Marketplace.Listings;
using Shop.Domain.Marketplace.Sellers;
using Shop.Domain.Sales.Orders;

namespace Shop.Infrastructure.Persistent.Ef.Marketplace.Listings
{
    internal class ListingConfiguration : IEntityTypeConfiguration<Listing>
    {
        public void Configure(EntityTypeBuilder<Listing> builder)
        {
            builder.ToTable(DatabaseTables.Listings.Name, DatabaseTables.Listings.Schema, table =>
            {
                table.HasCheckConstraint("CK_Listings_StockPrice", "[Count] >= 0 AND [Price] > 0");
                table.HasCheckConstraint("CK_Listings_Discount", "[DiscountPercentage] IS NULL OR [DiscountPercentage] BETWEEN 0 AND 99");
                table.HasCheckConstraint("CK_Listings_Condition", "[Condition] BETWEEN 0 AND 4 AND ([Condition] = 0 OR [ActualImageName] IS NOT NULL)");
            });
            builder.HasOne<Seller>().WithMany().HasForeignKey(x => x.SellerId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<BookEdition>().WithMany().HasForeignKey(x => x.BookEditionId).OnDelete(DeleteBehavior.Restrict);
            builder.HasIndex(x => new { x.BookEditionId, x.IsActive });
            builder.Property(x => x.Price).HasPrecision(18, 2);
            builder.Property(x => x.Version).IsConcurrencyToken();
            builder.Property(x => x.ConditionDescription).IsRequired().HasMaxLength(2000);
            builder.Property(x => x.ActualImageName).HasMaxLength(120);
            builder.Ignore(x => x.SalePrice);
            builder.OwnsMany(x => x.Reservations, reservation =>
            {
                reservation.ToTable(DatabaseTables.StockReservations.Name, DatabaseTables.StockReservations.Schema, table =>
                    table.HasCheckConstraint("CK_StockReservations_Quantity", "[Quantity] > 0"));
                reservation.WithOwner().HasForeignKey("ListingId");
                reservation.HasKey("ListingId", nameof(StockReservation.OrderId));
                reservation.HasOne<Order>().WithMany().HasForeignKey(x => x.OrderId).OnDelete(DeleteBehavior.Restrict);
                reservation.HasIndex(x => x.ExpiresAt);
            });
        }
    }
}
