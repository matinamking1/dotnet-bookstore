using Shop.Domain.Catalog.Books.Services;
using Shop.Domain.Catalog.Categories.Services;
using Shop.Domain.Geography.Cities.Services;
using Shop.Domain.Identity.Roles.Services;
using Shop.Domain.Customers.Users.Services;
using Shop.Domain.Marketplace.Sellers.Services;
using Shop.Domain.Marketplace.Listings;
using Shop.Domain.Customers.Wallets;
using Shop.Domain.Customers.Wishlists;
using Shop.Domain.Sales.Orders;
using Shop.Infrastructure.Persistent.Ef.Catalog;
using Shop.Infrastructure.Persistent.Ef.Marketplace;
using Shop.Infrastructure.Persistent.Ef.Customers;
using Shop.Infrastructure.DomainServices;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Shop.Domain.Catalog.Categories.Repository;
using Shop.Domain.Geography.Cities.Repository;
using Shop.Domain.Catalog.Reviews.Repository;
using Shop.Domain.Sales.Orders.Repository;
using Shop.Domain.Catalog.Books.Repository;
using Shop.Domain.Identity.Roles.Repository;
using Shop.Domain.Marketplace.Sellers.Repository;
using Shop.Domain.Content.Repository;
using Shop.Domain.Geography.States.Repository;
using Shop.Domain.Customers.Users.Repository;
using Shop.Infrastructure.Persistent.Dapper;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Infrastructure.Persistent.Ef.CategoryAgg;
using Shop.Infrastructure.Persistent.Ef.CityAgg;
using Shop.Infrastructure.Persistent.Ef.CommentAgg;
using Shop.Infrastructure.Persistent.Ef.OrderAgg;
using Shop.Infrastructure.Persistent.Ef.ProductAgg;
using Shop.Infrastructure.Persistent.Ef.RoleAgg;
using Shop.Infrastructure.Persistent.Ef.SellerAgg;
using Shop.Infrastructure.Persistent.Ef.SiteEntity.Repositories;
using Shop.Infrastructure.Persistent.Ef.StateAgg;
using Shop.Infrastructure.Persistent.Ef.UserAgg;
using Shop.Domain.Catalog.Editions.Repository;

namespace Shop.Infrastructure
{
    public class InfrastructureBootstrapper
    {
        public static void Init(IServiceCollection services, string connectionString, CheckoutPolicy checkoutPolicy)
        {
            services.AddSingleton(TimeProvider.System);
            services.AddScoped<Common.Application.Files.IFileStorage>(_ => new Files.LocalFileStorage(
                Directory.GetCurrentDirectory(), new Dictionary<string, string>
                {
                    ["book-covers"] = "wwwroot/images/products",
                    ["book-gallery"] = "wwwroot/images/products/gallery",
                    ["banners"] = "wwwroot/images/banners",
                    ["sliders"] = "wwwroot/images/sliders",
                    ["avatars"] = "wwwroot/images/users"
                }));
            services.AddSingleton<Common.Application.Files.IFileContentValidator, Files.ImageContentValidator>();
            services.AddSingleton<Common.Application.Security.IPasswordHasher, Security.Pbkdf2PasswordHasher>();
            services.AddSingleton(checkoutPolicy);
            services.AddScoped<IBookEditionRepository, BookEditionRepository>();
            services.AddScoped<IListingRepository, ListingRepository>();
            services.AddScoped<IWalletAccountRepository, WalletRepository>();
            services.AddScoped<IWishlistRepository, WishlistRepository>();
            services.AddScoped<IBookDomainService, ShopDomainServices>();
            services.AddScoped<ICategoryDomainService, ShopDomainServices>();
            services.AddScoped<ICityDomainService, ShopDomainServices>();
            services.AddScoped<IRoleDomainService, ShopDomainServices>();
            services.AddScoped<IUserDomainService, ShopDomainServices>();
            services.AddScoped<ISellerDomainService, ShopDomainServices>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<IBookRepository, ProductRepository>();
            services.AddScoped<IRoleRepository, RoleRepository>();
            services.AddScoped<ISellerRepository, SellerRepository>();
            services.AddScoped<IBannerRepository, BannerRepository>();
            services.AddScoped<ISliderRepository, SliderRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<ICommentRepository, CommentRepository>();
            services.AddScoped<IStateRepository, StateRepository>();
            services.AddScoped<ICityRepository, CityRepository>();

            services.AddTransient(_ => new DapperContext(connectionString));
            services.AddDbContext<ShopContext>(option => { option.UseSqlServer(connectionString); });
        }
    }
}
