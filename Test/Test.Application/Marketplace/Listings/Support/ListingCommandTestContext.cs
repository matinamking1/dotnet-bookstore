using Common.Domain;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Shop.Application;
using Shop.Application.Marketplace.Listings.Create;
using Shop.Application.Marketplace.Listings.Edit;
using Shop.Domain.Catalog.Editions;
using Shop.Domain.Catalog.Editions.Enums;
using Shop.Domain.Catalog.Editions.Repository;
using Shop.Domain.Marketplace.Listings;
using Shop.Domain.Marketplace.Listings.Enums;
using Shop.Domain.Marketplace.Listings.Repository;
using Shop.Domain.Marketplace.Sellers;
using Shop.Domain.Marketplace.Sellers.Enums;
using Shop.Domain.Marketplace.Sellers.Repository;
using Shop.Domain.Marketplace.Sellers.Services;

namespace Test.Application.Marketplace.Listings.Support
{
    internal sealed class ListingCommandTestContext
    {
        public IListingRepository Listings { get; } = Substitute.For<IListingRepository>();
        public ISellerRepository Sellers { get; } = Substitute.For<ISellerRepository>();
        public IBookEditionRepository Editions { get; } = Substitute.For<IBookEditionRepository>();
        public TimeProvider Time { get; } = Substitute.For<TimeProvider>();
        public DateTime Now { get; } = new(2026, 10, 1, 12, 0, 0, DateTimeKind.Utc);
        public Seller Seller { get; }

        public ListingCommandTestContext()
        {
            var service = Substitute.For<ISellerDomainService>();
            service.CheckSellerInfo(Arg.Any<Seller>()).Returns(true);
            Seller = new Seller("1234567891", 7, "Bookshop", service);
            SetId(Seller, 42);
            Seller.ChangeStatus(SellerStatus.Accepted);
            Sellers.GetTracking(42, Arg.Any<CancellationToken>()).Returns(Seller);
            var edition = new BookEdition(10, null, "Publisher", null, "fa", 1400, 1, 100, BookFormat.Paperback);
            Editions.GetAsync(20, Arg.Any<CancellationToken>()).Returns(edition);
            Time.GetUtcNow().Returns(new DateTimeOffset(Now));
        }

        public Listing ExistingListing(bool active = true)
        {
            var listing = new Listing(42, 20, 5, 20000m, 10, BookCondition.New, "Original description", "original.jpg");
            SetId(listing, 84);
            if (active) listing.Activate(true);
            Listings.GetTracking(84, Arg.Any<CancellationToken>()).Returns(listing);
            return listing;
        }

        public static void SetId(BaseEntity entity, long id)
        {
            var property = typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id))
                           ?? throw new InvalidOperationException("Identity is missing.");
            property.SetValue(entity, id);
        }

        public CreateListingCommandHandler CreateHandler() => new(Sellers, Listings, Editions);
        public EditListingCommandHandler EditHandler() => new(Listings, Time);

        public ServiceProvider Provider()
        {
            var services = new ServiceCollection();
            services.AddSingleton(Listings);
            services.AddSingleton(Sellers);
            services.AddSingleton(Editions);
            services.AddSingleton(Time);
            services.AddSingleton<ILoggerFactory>(NullLoggerFactory.Instance);
            ApplicationBootstrapper.Init(services);
            return services.BuildServiceProvider();
        }
    }
}