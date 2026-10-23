using Shop.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shop.Domain.Catalog.Books;
using Shop.Domain.Catalog.Editions;
using Shop.Domain.Customers.Users;
using Shop.Domain.Customers.Wishlists;

namespace Shop.Infrastructure.Persistent.Ef.Customers.Wishlists
{
    internal class WishlistConfiguration : IEntityTypeConfiguration<Wishlist>
    {
        public void Configure(EntityTypeBuilder<Wishlist> builder)
        {
            builder.ToTable(DatabaseTables.Wishlists.Name, DatabaseTables.Wishlists.Schema);
            builder.HasIndex(x => x.UserId).IsUnique();
            builder.HasOne<User>().WithOne().HasForeignKey<Wishlist>(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
            builder.Property(x => x.Version).IsConcurrencyToken();
            builder.OwnsMany(x => x.Items, item =>
            {
                item.ToTable(DatabaseTables.WishlistItems.Name, DatabaseTables.WishlistItems.Schema);
                item.WithOwner().HasForeignKey("WishlistId");
                item.HasKey(x => x.Id);
                item.Property(x => x.Id).UseIdentityColumn();
                item.Property(x => x.MaximumPrice).HasPrecision(18, 2);
                item.HasOne<Book>().WithMany().HasForeignKey(x => x.BookId).OnDelete(DeleteBehavior.Restrict);
                item.HasOne<BookEdition>().WithMany().HasForeignKey(x => x.BookEditionId).OnDelete(DeleteBehavior.Restrict);
                item.HasIndex("WishlistId", nameof(WishlistItem.BookId), nameof(WishlistItem.BookEditionId))
                    .IsUnique().HasFilter(null);
            });
        }
    }
}
