using Common.Domain;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Shop.Application;
using Shop.Application.Customers.Wishlists.AddItem;
using Shop.Application.Customers.Wishlists.RemoveItem;
using Shop.Domain.Catalog.Books;
using Shop.Domain.Catalog.Books.Repository;
using Shop.Domain.Catalog.Books.Services;
using Shop.Domain.Catalog.Editions;
using Shop.Domain.Catalog.Editions.Enums;
using Shop.Domain.Catalog.Editions.Repository;
using Shop.Domain.Catalog.Shared.ValueObject;
using Shop.Domain.Customers.Users;
using Shop.Domain.Customers.Users.Repository;
using Shop.Domain.Customers.Users.Services;
using Shop.Domain.Customers.Wishlists;
using Shop.Domain.Customers.Wishlists.Repository;
using Shop.Domain.Shared.ValueObject;

namespace Test.Application.Customers.Wishlists.Support
{
    internal sealed class WishlistCommandTestContext
    {
        public IWishlistRepository Wishlists { get; } = Substitute.For<IWishlistRepository>();
        public IUserRepository Users { get; } = Substitute.For<IUserRepository>();
        public IBookRepository Books { get; } = Substitute.For<IBookRepository>();
        public IBookEditionRepository Editions { get; } = Substitute.For<IBookEditionRepository>();

        public WishlistCommandTestContext()
        {
            var user = User.Register("wishlist@example.test", "test-hash", Substitute.For<IUserDomainService>());
            Users.GetAsync(42, Arg.Any<CancellationToken>()).Returns(user);
            var service = Substitute.For<IBookDomainService>();
            service.CategoryHierarchyIsValid(1, 2, 3).Returns(true);
            var book = new Book(service, "Book", "book.jpg", "Description", 1, 2, 3,
                new Slug("book"), SeoData.CreateEmpty());
            Books.GetAsync(10, Arg.Any<CancellationToken>()).Returns(book);
            SetEdition(10);
        }

        public void SetEdition(long bookId)
        {
            var edition = new BookEdition(bookId, null, "Publisher", null, "fa", 1400, 1, 100, BookFormat.Paperback);
            Editions.GetAsync(20, Arg.Any<CancellationToken>()).Returns(edition);
        }

        public Wishlist ExistingWishlist()
        {
            var wishlist = new Wishlist(42);
            SetId(wishlist, 84);
            var item = wishlist.Add(11, null, null, null);
            SetId(item, 7);
            Wishlists.GetByUser(42, Arg.Any<CancellationToken>()).Returns(wishlist);
            return wishlist;
        }

        public static void SetId(BaseEntity entity, long id)
        {
            var identity = typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id))
                           ?? throw new InvalidOperationException("Identity is missing.");
            identity.SetValue(entity, id);
        }

        public AddWishlistItemCommandHandler AddHandler() => new(Wishlists, Users, Books, Editions);
        public RemoveWishlistItemCommandHandler RemoveHandler() => new(Wishlists);

        public ServiceProvider Provider()
        {
            var services = new ServiceCollection();
            services.AddSingleton(Wishlists);
            services.AddSingleton(Users);
            services.AddSingleton(Books);
            services.AddSingleton(Editions);
            services.AddSingleton<ILoggerFactory>(NullLoggerFactory.Instance);
            ApplicationBootstrapper.Init(services);
            return services.BuildServiceProvider();
        }
    }
}