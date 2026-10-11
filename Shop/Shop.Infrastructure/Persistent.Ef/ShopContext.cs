using Microsoft.EntityFrameworkCore;
using Shop.Domain.CategoryAgg;
using Shop.Domain.CityAgg;
using Shop.Domain.CommentAgg;
using Shop.Domain.OrderAgg;
using Shop.Domain.ProductAgg;
using Shop.Domain.RoleAgg;
using Shop.Domain.SellerAgg;
using Shop.Domain.SiteEntity;
using Shop.Domain.StateAgg;
using Shop.Domain.UserAgg;

namespace Shop.Infrastructure.Persistent.Ef
{
    public class ShopContext : DbContext
    {
        public DbSet<Category> Categories;
        public DbSet<City> Cities;
        public DbSet<Comment> Comments;
        public DbSet<Order> Orders;
        public DbSet<Product> Products;
        public DbSet<Role> Roles;
        public DbSet<Seller> Sellers;
        public DbSet<Banner> Banners;
        public DbSet<Slider> Sliders;
        public DbSet<State> States;
        public DbSet<User> Users;

        protected ShopContext(DbContextOptions<ShopContext> options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ShopContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }
    }
}