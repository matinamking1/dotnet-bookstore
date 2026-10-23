using Shop.Domain.Shared;
using Shop.Domain.Shared.ValueObject;
using Common.Domain;
using Common.Domain.Repository;
using Microsoft.EntityFrameworkCore;
using Shop.Domain.Catalog.Books;
using Shop.Domain.Catalog.Books.Repository;
using Shop.Domain.Catalog.Books.Services;
using Shop.Domain.Catalog.Categories;
using Shop.Domain.Catalog.Categories.Repository;
using Shop.Domain.Catalog.Categories.Services;
using Shop.Domain.Catalog.Editions;
using Shop.Domain.Catalog.Editions.Enums;
using Shop.Domain.Catalog.Editions.Repository;
using Shop.Domain.Catalog.Reviews;
using Shop.Domain.Catalog.Reviews.Repository;
using Shop.Domain.Catalog.Shared;
using Shop.Domain.Catalog.Shared.ValueObject;
using Shop.Domain.Content;
using Shop.Domain.Content.Enums;
using Shop.Domain.Content.Repository;
using Shop.Domain.Customers.Users;
using Shop.Domain.Customers.Users.Repository;
using Shop.Domain.Customers.Users.Services;
using Shop.Domain.Customers.Wallets;
using Shop.Domain.Customers.Wishlists;
using Shop.Domain.Geography.Cities;
using Shop.Domain.Geography.Cities.Repository;
using Shop.Domain.Geography.Cities.Services;
using Shop.Domain.Geography.States;
using Shop.Domain.Geography.States.Repository;
using Shop.Domain.Identity.Roles;
using Shop.Domain.Identity.Roles.Enums;
using Shop.Domain.Identity.Roles.Repository;
using Shop.Domain.Identity.Roles.Services;
using Shop.Domain.Marketplace.Listings;
using Shop.Domain.Marketplace.Sellers;
using Shop.Domain.Marketplace.Sellers.Enums;
using Shop.Domain.Marketplace.Sellers.Repository;
using Shop.Domain.Marketplace.Sellers.Services;
using Shop.Domain.Sales.Orders;
using Shop.Domain.Sales.Orders.Repository;
using Test.Infrastructure.Support;
using Shop.Domain.Customers.Wallets.Repository;
using Shop.Domain.Customers.Wishlists.Repository;
using Shop.Domain.Marketplace.Listings.Repository;
using Shop.Domain.Marketplace.Listings.Enums;
using Shop.Domain.Sales.Orders.ValueObject;

namespace Test.Infrastructure.Persistence
{
    public class RepositoryTests : IClassFixture<SqlTestDatabase>
    {
        private readonly SqlTestDatabase _database;
        public RepositoryTests(SqlTestDatabase database) => _database = database;

        [SqlServerTheory]
        [InlineData("Book")]
        [InlineData("Edition")]
        [InlineData("Category")]
        [InlineData("Review")]
        [InlineData("Listing")]
        [InlineData("Seller")]
        [InlineData("Order")]
        [InlineData("User")]
        [InlineData("Wallet")]
        [InlineData("Wishlist")]
        [InlineData("Role")]
        [InlineData("City")]
        [InlineData("State")]
        [InlineData("Banner")]
        [InlineData("Slider")]
        public async Task Every_repository_round_trips_its_root_and_persists_only_tracked_changes(string kind)
        {
            //Arrange
            await using var session = await _database.OpenSession();

            //Acct
            //Assert
            // Check verifies persistence after each aggregate-specific change.
            switch (kind)
            {
                case "Book":
                    var book = new Book(session.Get<IBookDomainService>(), "Round trip", "cover.jpg", "Description",
                        _database.CategoryId, _database.ChildId, _database.LeafId, new Slug("round-trip"), SeoData.CreateEmpty());
                    book.SetAuthors(new[] { _database.AuthorId });
                    book.AddImage(new BookImage("gallery.jpg", 1));
                    book.SetSpecification(new() { new BookSpecification("Language", "Persian") });
                    await Check(session, session.Get<IBookRepository>(), book, x => x.SetBookImage("updated.jpg"), x =>
                    {
                        Assert.Equal("updated.jpg", x.ImageName);
                        Assert.Equal(_database.AuthorId, Assert.Single(x.Authors).AuthorId);
                        Assert.Equal("gallery.jpg", Assert.Single(x.Images).ImageName);
                        Assert.Equal("Persian", Assert.Single(x.Specifications).Value);
                    });
                    break;
                case "Edition":
                    await Check(session, session.Get<IBookEditionRepository>(),
                        new BookEdition(_database.BookId, null, "Publisher", null, "fa", 1400, 1, 100, BookFormat.Paperback),
                        x => x.Edit(null, "Updated publisher", "Translator", "en", 1401, 2, 200, BookFormat.Hardcover),
                        x => { Assert.Equal("Updated publisher", x.Publisher); Assert.Equal(200, x.PageCount); Assert.Null(x.Isbn); });
                    break;
                case "Category":
                    var categorySeo = new SeoData("Title", "Description", "Keywords", true, "https://example.test/category", "{}");
                    var category = new Category("Round trip", new Slug("round-trip-category"), categorySeo, session.Get<ICategoryDomainService>());
                    category.AddChild("Nested", new Slug("nested"), categorySeo with { }, session.Get<ICategoryDomainService>());
                    await Check(session, session.Get<ICategoryRepository>(), category,
                        x => x.Edit("Updated category", x.Slug, categorySeo with { }, session.Get<ICategoryDomainService>()),
                        x => Assert.Equal("Updated category", x.Title));
                    var hierarchy = await session.Get<ICategoryRepository>().GetTracking(category.Id);
                    Assert.NotNull(hierarchy);
                    Assert.Equal("Nested", Assert.Single(hierarchy.Childes).Title);
                    break;
                case "Review":
                    await Check(session, session.Get<ICommentRepository>(), new Comment(_database.UserId, _database.BookId, "Review"),
                        x => x.Edit("Updated review"), x => Assert.Equal("Updated review", x.Text));
                    break;
                case "Listing":
                    await Check(session, session.Get<IListingRepository>(),
                        new Listing(_database.SellerId, _database.EditionId, 2, 12.34m, null, BookCondition.New, "New", null),
                        x => x.Edit(4, 56.78m, 10, BookCondition.Good, "Used", "used.jpg", SqlTestDatabase.Now),
                        x => { Assert.Equal(56.78m, x.Price); Assert.Equal(4, x.Count); Assert.Equal("used.jpg", x.ActualImageName); });
                    break;
                case "Seller":
                    var sellerUser = await NewUser(session);
                    await Check(session, session.Get<ISellerRepository>(),
                        new Seller("9876543210", sellerUser.Id, "Shop", session.Get<ISellerDomainService>()),
                        x => x.ChangeStatus(SellerStatus.Accepted), x => Assert.Equal(SellerStatus.Accepted, x.SellerStatus));
                    break;
                case "Order":
                    var order = new Order((await NewUser(session)).Id);
                    order.AddItem(_database.ListingId, 12.34m, 2, Snapshot());
                    await Check(session, session.Get<IOrderRepository>(), order, x => x.Cancel(), x =>
                    {
                        Assert.Equal(Shop.Domain.Sales.Orders.Enums.OrderStatus.Rejected, x.Status);
                        Assert.Equal(24.68m, x.TotalPrice);
                        Assert.Equal("Historical title", Assert.Single(x.OrderItems).Book.Title);
                    });
                    break;
                case "User":
                    var user = User.Register("roundtrip@example.com", "test-hash", session.Get<IUserDomainService>());
                    user.AddAddress(new AddressDetails(_database.CityId, "1234567890", "Address", "09123456789", "Name", "Family", "1234567891"));
                    await Check(session, session.Get<IUserRepository>(), user, x => x.SetAvatar("updated.png"), x =>
                    {
                        Assert.Equal("updated.png", x.AvatarName);
                        Assert.Equal("Address", Assert.Single(x.Addresses).PostalAddress);
                    });
                    break;
                case "Wallet":
                    var wallet = new WalletAccount((await NewUser(session)).Id);
                    var deposit = wallet.RequestDeposit(10000.12m, "Deposit");
                    await Check(session, session.Get<IWalletAccountRepository>(), wallet,
                        x => x.ConfirmDeposit(deposit, "wallet-round-trip", SqlTestDatabase.Now), x =>
                        { Assert.Equal(10000.12m, x.Balance); Assert.True(Assert.Single(x.Entries).IsFinally); });
                    break;
                case "Wishlist":
                    var wishlist = new Wishlist((await NewUser(session)).Id);
                    wishlist.Add(_database.BookId, null, 123.45m, BookCondition.Good);
                    await Check(session, session.Get<IWishlistRepository>(), wishlist,
                        x => x.Remove(x.Items.Single().Id), x => Assert.Empty(x.Items));
                    break;
                case "Role":
                    await Check(session, session.Get<IRoleRepository>(), new Role("Round trip role",
                            new() { new RolePermission(Permission.ManageCatalog) }, session.Get<IRoleDomainService>()),
                        x => x.AddPermission(new RolePermission(Permission.ManageOrders)),
                        x => Assert.Equal(2, x.RolePermissions.Count));
                    break;
                case "City":
                    await Check(session, session.Get<ICityRepository>(), new City("Round trip city", _database.StateId, session.Get<ICityDomainService>()),
                        x => x.Edit("Updated city", _database.StateId, session.Get<ICityDomainService>()), x => Assert.Equal("Updated city", x.Name));
                    break;
                case "State":
                    await Check(session, session.Get<IStateRepository>(), new State("Round trip state"),
                        x => x.Edit("Updated state"), x => Assert.Equal("Updated state", x.Name));
                    break;
                case "Banner":
                    await Check(session, session.Get<IBannerRepository>(), new Banner("/books", "banner.jpg", (BannerPosition)0),
                        x => x.Edit("/updated", "updated.jpg", (BannerPosition)1), x => Assert.Equal("/updated", x.Link));
                    break;
                case "Slider":
                    await Check(session, session.Get<ISliderRepository>(), new Slider("Slider", "/books", "slider.jpg"),
                        x => x.Edit("Updated slider", "/updated", "updated.jpg"), x => Assert.Equal("Updated slider", x.Title));
                    break;
                default: throw new ArgumentOutOfRangeException(nameof(kind));
            }
        }

        private static async Task Check<T>(SqlTestSession session, IBaseRepository<T> repository, T entity,
            Action<T> change, Action<T> verify) where T : AggregateRoot
        {
            await repository.AddAsync(entity);
            Assert.True(await repository.Save() > 0);
            Assert.True(entity.Id > 0);
            session.Context.ChangeTracker.Clear();
            var read = await repository.GetAsync(entity.Id);
            Assert.NotNull(read);
            Assert.NotSame(entity, read);
            Assert.Equal(entity.CreatedAt.Ticks, read.CreatedAt.Ticks);
            Assert.Empty(session.Context.ChangeTracker.Entries());
            change(read);
            Assert.Equal(0, await repository.Save()); // Detached changes must not leak into a later save.
            Assert.NotNull(repository.Get(entity.Id));
            Assert.True(repository.Exists(x => x.Id == entity.Id));
            Assert.True(await repository.ExistsAsync(x => x.Id == entity.Id));
            Assert.False(repository.Exists(x => x.Id == long.MaxValue));
            Assert.False(await repository.ExistsAsync(x => x.Id == long.MaxValue));
            Assert.Null(repository.Get(long.MaxValue));
            Assert.Null(await repository.GetAsync(long.MaxValue));
            Assert.Null(await repository.GetTracking(long.MaxValue));
            var tracked = await repository.GetTracking(entity.Id);
            Assert.NotNull(tracked);
            Assert.Equal(EntityState.Unchanged, session.Context.Entry(tracked).State);
            change(tracked);
            Assert.True(await repository.Save() > 0);
            session.Context.ChangeTracker.Clear();
            var persisted = await repository.GetAsync(entity.Id);
            Assert.NotNull(persisted);
            verify(persisted);
        }

        [SqlServerFact]
        public async Task Add_AddRange_and_detached_Update_remain_staged_until_Save()
        {
            await using var session = await _database.OpenSession();
            var repository = session.Get<IStateRepository>();
            var first = new State("Explicit Add");
            repository.Add(first);
            var second = new State("Bulk one");
            var third = new State("Bulk two");
            await repository.AddRange(new List<State> { second, third });
            Assert.False(await repository.ExistsAsync(x => x.Name == "Explicit Add"));
            Assert.Equal(3, await repository.Save());
            session.Context.ChangeTracker.Clear();
            var detached = await repository.GetAsync(first.Id);
            Assert.NotNull(detached);
            detached.Edit("Detached update");
            repository.Update(detached);
            Assert.Equal(EntityState.Modified, session.Context.Entry(detached).State);
            await repository.Save();
            session.Context.ChangeTracker.Clear();
            Assert.Equal("Detached update", (await repository.GetAsync(first.Id))?.Name);
            Assert.True(await repository.ExistsAsync(x => x.Id == second.Id));
            Assert.True(await repository.ExistsAsync(x => x.Id == third.Id));
        }

        [SqlServerFact]
        public async Task Specialized_lookups_return_only_the_requested_owner_and_pending_cart_with_tracking()
        {
            await using var session = await _database.OpenSession();
            var user = await NewUser(session);
            var wallet = new WalletAccount(user.Id);
            wallet.RequestDeposit(10000, "Requested");
            var wishlist = new Wishlist(user.Id);
            wishlist.Add(_database.BookId, _database.EditionId, 12345.67m, BookCondition.Good);
            var closed = new Order(user.Id); closed.Cancel();
            var current = new Order(user.Id);
            session.Context.AddRange(wallet, wishlist, closed, current);
            await session.Context.SaveChangesAsync();
            session.Context.ChangeTracker.Clear();
            var foundWallet = await session.Get<IWalletAccountRepository>().GetByUser(user.Id);
            var foundWishlist = await session.Get<IWishlistRepository>().GetByUser(user.Id);
            var foundOrder = await session.Get<IOrderRepository>().CurrentOrderBy(user.Id);
            Assert.NotNull(foundWallet); Assert.NotNull(foundWishlist); Assert.NotNull(foundOrder);
            Assert.Equal(wallet.Id, foundWallet.Id);
            Assert.False(Assert.Single(foundWallet.Entries).IsFinally);
            Assert.Equal(12345.67m, Assert.Single(foundWishlist.Items).MaximumPrice);
            Assert.Equal(current.Id, foundOrder.Id);
            Assert.Equal(EntityState.Unchanged, session.Context.Entry(foundWallet).State);
            Assert.Equal(EntityState.Unchanged, session.Context.Entry(foundWishlist).State);
            Assert.Equal(EntityState.Unchanged, session.Context.Entry(foundOrder).State);
            Assert.Null(await session.Get<IWalletAccountRepository>().GetByUser(_database.UserId));
            Assert.Null(await session.Get<IWishlistRepository>().GetByUser(_database.UserId));
            Assert.Null(await session.Get<IOrderRepository>().CurrentOrderBy(_database.UserId));
        }

        private static async Task<User> NewUser(SqlTestSession session)
        {
            var user = User.Register(Guid.NewGuid().ToString("N") + "@example.com", "test-hash", session.Get<IUserDomainService>());
            session.Context.Add(user);
            await session.Context.SaveChangesAsync();
            return user;
        }

        private PurchasedBook Snapshot() => new(_database.BookId, _database.EditionId, _database.SellerId,
            "Historical title", "9780306406157", "Publisher", "Translator", "Shop", new Slug("seed-book"), "actual.jpg", BookCondition.Good, "Used");
    }
}
