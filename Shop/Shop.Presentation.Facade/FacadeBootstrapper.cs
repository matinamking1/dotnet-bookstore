using Microsoft.Extensions.DependencyInjection;
namespace Shop.Presentation.Facade
{
    public static class FacadeBootstrapper
    {
        public static void Init(IServiceCollection services)
        {
            services.AddScoped<Identity.Authentication.IAuthenticationFacade, Identity.Authentication.AuthenticationFacade>();
            services.AddScoped<Shop.Presentation.Facade.Catalog.Authors.IAuthorFacade, Shop.Presentation.Facade.Catalog.Authors.AuthorFacade>();
            services.AddScoped<Shop.Presentation.Facade.Catalog.Books.IBookFacade, Shop.Presentation.Facade.Catalog.Books.BookFacade>();
            services.AddScoped<Shop.Presentation.Facade.Catalog.Categories.ICategoryFacade, Shop.Presentation.Facade.Catalog.Categories.CategoryFacade>();
            services.AddScoped<Shop.Presentation.Facade.Catalog.Editions.IBookEditionFacade, Shop.Presentation.Facade.Catalog.Editions.BookEditionFacade>();
            services.AddScoped<Shop.Presentation.Facade.Catalog.Reviews.IReviewFacade, Shop.Presentation.Facade.Catalog.Reviews.ReviewFacade>();
            services.AddScoped<Shop.Presentation.Facade.Content.Banners.IBannerFacade, Shop.Presentation.Facade.Content.Banners.BannerFacade>();
            services.AddScoped<Shop.Presentation.Facade.Content.Sliders.ISliderFacade, Shop.Presentation.Facade.Content.Sliders.SliderFacade>();
            services.AddScoped<Shop.Presentation.Facade.Customers.Users.IUserFacade, Shop.Presentation.Facade.Customers.Users.UserFacade>();
            services.AddScoped<Shop.Presentation.Facade.Customers.Wallets.IWalletFacade, Shop.Presentation.Facade.Customers.Wallets.WalletFacade>();
            services.AddScoped<Shop.Presentation.Facade.Customers.Wishlists.IWishlistFacade, Shop.Presentation.Facade.Customers.Wishlists.WishlistFacade>();
            services.AddScoped<Shop.Presentation.Facade.Geography.Cities.ICityFacade, Shop.Presentation.Facade.Geography.Cities.CityFacade>();
            services.AddScoped<Shop.Presentation.Facade.Geography.States.IStateFacade, Shop.Presentation.Facade.Geography.States.StateFacade>();
            services.AddScoped<Shop.Presentation.Facade.Identity.Roles.IRoleFacade, Shop.Presentation.Facade.Identity.Roles.RoleFacade>();
            services.AddScoped<Shop.Presentation.Facade.Marketplace.Listings.IListingFacade, Shop.Presentation.Facade.Marketplace.Listings.ListingFacade>();
            services.AddScoped<Shop.Presentation.Facade.Marketplace.Sellers.ISellerFacade, Shop.Presentation.Facade.Marketplace.Sellers.SellerFacade>();
            services.AddScoped<Shop.Presentation.Facade.Sales.Orders.IOrderFacade, Shop.Presentation.Facade.Sales.Orders.OrderFacade>();
        }
    }
}
