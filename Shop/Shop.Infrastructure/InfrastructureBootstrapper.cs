using Shop.Domain.Catalog.Authors.Repository;
using Shop.Domain.Catalog.Authors.Services;
using Shop.Infrastructure.DomainServices.Catalog.Authors;
using Shop.Infrastructure.Persistent.Ef.Catalog.Authors;
using Common.Application.Files;
using Common.Application.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Shop.Domain.Catalog.Books.Repository;
using Shop.Domain.Catalog.Books.Services;
using Shop.Domain.Catalog.Categories.Repository;
using Shop.Domain.Catalog.Categories.Services;
using Shop.Domain.Catalog.Editions.Repository;
using Shop.Domain.Catalog.Reviews.Repository;
using Shop.Domain.Content.Repository;
using Shop.Domain.Customers.Users.Repository;
using Shop.Domain.Customers.Users.Services;
using Shop.Domain.Geography.Cities.Repository;
using Shop.Domain.Geography.Cities.Services;
using Shop.Domain.Geography.States.Repository;
using Shop.Domain.Identity.Roles.Repository;
using Shop.Domain.Identity.Roles.Services;
using Shop.Domain.Marketplace.Sellers.Repository;
using Shop.Domain.Marketplace.Sellers.Services;
using Shop.Domain.Sales.Orders.Repository;
using Shop.Infrastructure.DomainServices.Catalog.Books;
using Shop.Infrastructure.DomainServices.Catalog.Categories;
using Shop.Infrastructure.DomainServices.Customers.Users;
using Shop.Infrastructure.DomainServices.Geography.Cities;
using Shop.Infrastructure.DomainServices.Identity.Roles;
using Shop.Infrastructure.DomainServices.Marketplace.Sellers;
using Shop.Infrastructure.Files;
using Shop.Infrastructure.Persistent.Dapper;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Infrastructure.Persistent.Ef.Catalog.Books;
using Shop.Infrastructure.Persistent.Ef.Catalog.Categories;
using Shop.Infrastructure.Persistent.Ef.Catalog.Editions;
using Shop.Infrastructure.Persistent.Ef.Catalog.Reviews;
using Shop.Infrastructure.Persistent.Ef.Content;
using Shop.Infrastructure.Persistent.Ef.Customers.Users;
using Shop.Infrastructure.Persistent.Ef.Customers.Wallets;
using Shop.Infrastructure.Persistent.Ef.Customers.Wishlists;
using Shop.Infrastructure.Persistent.Ef.Geography.Cities;
using Shop.Infrastructure.Persistent.Ef.Geography.States;
using Shop.Infrastructure.Persistent.Ef.Identity.Roles;
using Shop.Infrastructure.Persistent.Ef.Marketplace.Listings;
using Shop.Infrastructure.Persistent.Ef.Marketplace.Sellers;
using Shop.Infrastructure.Persistent.Ef.Sales.Orders;
using Shop.Infrastructure.Security;
using Shop.Domain.Customers.Wallets.Repository;
using Shop.Domain.Customers.Wishlists.Repository;
using Shop.Domain.Marketplace.Listings.Repository;
using Shop.Domain.Sales.Orders.Policies;

namespace Shop.Infrastructure
{
    public static class InfrastructureBootstrapper
    {
        public static void Init(IServiceCollection services, string connectionString, CheckoutPolicy checkoutPolicy) =>
            Init(services, connectionString, checkoutPolicy,
                LocalFileStorageOptions.ForWebRoot(Directory.GetCurrentDirectory()));

        public static void Init(IServiceCollection services, string connectionString, CheckoutPolicy checkoutPolicy,
            LocalFileStorageOptions fileStorageOptions)
        {
            ArgumentNullException.ThrowIfNull(services);
            ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
            ArgumentNullException.ThrowIfNull(checkoutPolicy);
            ArgumentNullException.ThrowIfNull(fileStorageOptions);

            services.TryAddSingleton<TimeProvider>(TimeProvider.System);
            services.AddSingleton(fileStorageOptions);
            services.AddScoped<IFileStorage, LocalFileStorage>();
            services.AddSingleton<IFileContentValidator, ImageContentValidator>();
            services.AddSingleton<IPasswordHasher, Pbkdf2PasswordHasher>();
            services.AddSingleton(checkoutPolicy);

            services.AddDbContext<ShopContext>(options => options.UseSqlServer(connectionString));
            services.AddTransient(_ => new DapperContext(connectionString));

            services.AddScoped<IBookDomainService, BookDomainService>();
            services.AddScoped<ICategoryDomainService, CategoryDomainService>();
            services.AddScoped<IUserDomainService, UserDomainService>();
            services.AddScoped<ICityDomainService, CityDomainService>();
            services.AddScoped<IRoleDomainService, RoleDomainService>();
            services.AddScoped<ISellerDomainService, SellerDomainService>();

            services.AddScoped<IAuthorRepository, AuthorRepository>();
            services.AddScoped<IAuthorDomainService, AuthorDomainService>();
            services.AddScoped<IBookRepository, BookRepository>();
            services.AddScoped<IBookEditionRepository, BookEditionRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<ICommentRepository, CommentRepository>();
            services.AddScoped<IListingRepository, ListingRepository>();
            services.AddScoped<ISellerRepository, SellerRepository>();
            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IWalletAccountRepository, WalletAccountRepository>();
            services.AddScoped<IWishlistRepository, WishlistRepository>();
            services.AddScoped<IRoleRepository, RoleRepository>();
            services.AddScoped<ICityRepository, CityRepository>();
            services.AddScoped<IStateRepository, StateRepository>();
            services.AddScoped<IBannerRepository, BannerRepository>();
            services.AddScoped<ISliderRepository, SliderRepository>();
        }
    }
}
