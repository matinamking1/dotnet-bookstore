using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shop.Domain.Catalog.Books;
using Shop.Domain.Catalog.Editions;
using Shop.Domain.Customers.Users;
using Shop.Domain.Customers.Wishlists;
using Shop.Infrastructure._Utilities;

namespace Shop.Infrastructure.Persistent.Ef.Customers
{
    internal class WishlistConfiguration : IEntityTypeConfiguration<Wishlist>
    {
        public void Configure(EntityTypeBuilder<Wishlist> builder)
        {
            builder.ToTable("Wishlists", "user");
            builder.HasIndex(x => x.UserId).IsUnique();
            builder.HasOne<User>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
            builder.Property(x => x.Version).IsConcurrencyToken();
            builder.OwnsMany(x => x.Items, item =>
            {
                item.ToTable("WishlistItems", "user");
                item.WithOwner().HasForeignKey("WishlistId");
                item.HasKey(x => x.Id);
                item.Property(x => x.Id).ValueGeneratedNever();
                item.Property(x => x.MaximumPrice).HasPrecision(18, 2);
                item.HasOne<Book>().WithMany().HasForeignKey(x => x.BookId).OnDelete(DeleteBehavior.Restrict);
                item.HasOne<BookEdition>().WithMany().HasForeignKey(x => x.BookEditionId).OnDelete(DeleteBehavior.Restrict);
                item.HasIndex("WishlistId", nameof(WishlistItem.BookId), nameof(WishlistItem.BookEditionId))
                    .IsUnique().HasFilter(null);
            });
        }
    }

    internal class WishlistRepository : BaseRepository<Wishlist>, IWishlistRepository
    {
        public WishlistRepository(ShopContext context) : base(context) { }
        public Task<Wishlist?> GetByUser(long userId) =>
            Context.Wishlists.AsTracking().FirstOrDefaultAsync(x => x.UserId == userId);
    }
}
