using Common.Domain;
using Shop.Domain.Catalog.Authors;
using Microsoft.EntityFrameworkCore;
using Shop.Domain.Catalog.Books;
using Shop.Domain.Catalog.Categories;
using Shop.Domain.Catalog.Editions;
using Shop.Domain.Catalog.Reviews;
using Shop.Domain.Content;
using Shop.Domain.Customers.Users;
using Shop.Domain.Customers.Wallets;
using Shop.Domain.Customers.Wishlists;
using Shop.Domain.Geography.Cities;
using Shop.Domain.Geography.States;
using Shop.Domain.Identity.Roles;
using Shop.Domain.Marketplace.Listings;
using Shop.Domain.Marketplace.Sellers;
using Shop.Domain.Sales.Orders;

namespace Shop.Infrastructure.Persistent.Ef
{
    public class ShopContext : DbContext
    {
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<City> Cities => Set<City>();
        public DbSet<Comment> Comments => Set<Comment>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<Author> Authors => Set<Author>();
        public DbSet<Book> Books => Set<Book>();
        public DbSet<BookEdition> BookEditions => Set<BookEdition>();
        public DbSet<Listing> Listings => Set<Listing>();
        public DbSet<WalletAccount> WalletAccounts => Set<WalletAccount>();
        public DbSet<Wishlist> Wishlists => Set<Wishlist>();
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<Seller> Sellers => Set<Seller>();
        public DbSet<Banner> Banners => Set<Banner>();
        public DbSet<Slider> Sliders => Set<Slider>();
        public DbSet<State> States => Set<State>();
        public DbSet<User> Users => Set<User>();

        public ShopContext(DbContextOptions<ShopContext> options) : base(options) { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ShopContext).Assembly);
            foreach (var type in modelBuilder.Model.GetEntityTypes()
                         .Where(x => typeof(AggregateRoot).IsAssignableFrom(x.ClrType)).ToList())
            {
                modelBuilder.Entity(type.ClrType).Ignore(nameof(AggregateRoot.DomainEvents));
            }
            base.OnModelCreating(modelBuilder);
        }
    }
}
