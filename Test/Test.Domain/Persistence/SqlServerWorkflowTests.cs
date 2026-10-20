using Shop.Domain.Shared;
using Shop.Domain.Shared.ValueObject;
using Shop.Domain.Catalog.Authors;
using Shop.Domain.Catalog.Authors.Services;
using Common.Application;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;
using Shop.Application;
using Shop.Application.Customers.Wishlists;
using Shop.Application.Sales.Orders.AddItem;
using Shop.Application.Sales.Orders.Cancel;
using Shop.Application.Sales.Orders.Checkout;
using Shop.Application.Sales.Orders.Payments;
using Shop.Domain.Catalog.Books;
using Shop.Domain.Catalog.Books.Services;
using Shop.Domain.Catalog.Categories;
using Shop.Domain.Catalog.Categories.Services;
using Shop.Domain.Catalog.Editions;
using Shop.Domain.Catalog.Editions.Enums;
using Shop.Domain.Catalog.Shared;
using Shop.Domain.Catalog.Shared.ValueObject;
using Shop.Domain.Customers.Users;
using Shop.Domain.Customers.Users.Services;
using Shop.Domain.Geography.Cities;
using Shop.Domain.Geography.Cities.Services;
using Shop.Domain.Geography.States;
using Shop.Domain.Marketplace.Listings;
using Shop.Domain.Marketplace.Sellers;
using Shop.Domain.Marketplace.Sellers.Enums;
using Shop.Domain.Marketplace.Sellers.Services;
using Shop.Domain.Sales.Orders;
using Shop.Domain.Sales.Orders.Enums;
using Shop.Domain.Sales.Orders.ValueObject;
using Shop.Infrastructure;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Query;
using Shop.Query.Catalog;
using Shop.Query.Customers;
using Shop.Query.Orders.DTOs.Filter;
using Shop.Query.Orders.GetByFilter;
using Shop.Domain.Marketplace.Listings.Enums;

namespace Test.Domain.Persistence
{
    public sealed class SqlServerFactAttribute : FactAttribute
    {
        public SqlServerFactAttribute()
        {
            if (Environment.GetEnvironmentVariable("KETABKHONE_TEST_LOCALDB") != "1")
                Skip = "Opt in with KETABKHONE_TEST_LOCALDB=1; creates and deletes only a uniquely named temporary LocalDB database.";
        }
    }

    [CollectionDefinition("LocalDB", DisableParallelization = true)]
    public class LocalDbCollection { }

    [Collection("LocalDB")]
    [Trait("Category", "SqlServer")]
    public class SqlServerWorkflowTests : IAsyncLifetime
    {
        private readonly string _database = "KetabKhone_Test_" + Guid.NewGuid().ToString("N");
        private ServiceProvider? _provider;
        private ServiceProvider Provider => _provider ?? throw new InvalidOperationException("Fixture not initialized");
        private long _userId, _secondUserId, _listingId, _sellerId, _bookId, _cityId;
        private static readonly DateTime Now = new(2026, 10, 16, 12, 0, 0, DateTimeKind.Utc);

        public async Task InitializeAsync()
        {
            var services = new ServiceCollection();
            services.AddLogging();
            InfrastructureBootstrapper.Init(services,
                $"Server=(localdb)\\MSSQLLocalDB;Database={_database};Integrated Security=true;TrustServerCertificate=true;Pooling=false",
                new CheckoutPolicy(new ShippingMethod("Post", 100), TimeSpan.FromMinutes(15)));
            services.AddSingleton<TimeProvider>(new FixedTime());
            services.AddSingleton<IOrderPaymentVerifier, TestGateway>();
            ApplicationBootstrapper.Init(services);
            services.AddSingleton<Shop.Query.Security.IQueryIdentity>(new QueryAdministrator());
            QueryBootstrapper.Init(services);
            _provider = services.BuildServiceProvider();
            using var scope = Provider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ShopContext>();
            await context.Database.MigrateAsync();
            var userService = scope.ServiceProvider.GetRequiredService<IUserDomainService>();
            var user = User.Register("one@example.com", "test-hash", userService);
            var secondUser = User.Register("two@example.com", "test-hash", userService);
            var state = new State("Test State");
            var categories = scope.ServiceProvider.GetRequiredService<ICategoryDomainService>();
            var category = new Category("Root", new Slug("root"), new SeoData("Title", "Description", "Keywords", true, "https://example.test", "{}"), categories);
            context.AddRange(user, secondUser, state, category);
            await context.SaveChangesAsync();
            category.AddChild("Child", new Slug("child"), new SeoData("Title", "Description", "Keywords", true, "https://example.test", "{}"), categories);
            var city = new City("Test City", state.Id, scope.ServiceProvider.GetRequiredService<ICityDomainService>());
            context.Add(city);
            await context.SaveChangesAsync();
            var child = category.Childes[0];
            child.AddChild("Leaf", new Slug("leaf"), new SeoData("Title", "Description", "Keywords", true, "https://example.test", "{}"), categories);
            var seller = new Seller("1234567891", user.Id, "Test Shop", scope.ServiceProvider.GetRequiredService<ISellerDomainService>());
            seller.ChangeStatus(SellerStatus.Accepted);
            context.Add(seller);
            await context.SaveChangesAsync();
            var book = new Book(scope.ServiceProvider.GetRequiredService<IBookDomainService>(), "Test Book", "cover.jpg",
                "Description", category.Id, child.Id, child.Childes[0].Id, new Slug("test-book"), new SeoData("Title", "Description", "Keywords", true, "https://example.test", "{}"));
            var author = new Author(scope.ServiceProvider.GetRequiredService<IAuthorDomainService>(), "Test Author", new Slug("test-author"));
            context.Add(author);
            await context.SaveChangesAsync();
            book.SetAuthors(new[] { author.Id });
            context.Add(book);
            await context.SaveChangesAsync();
            var edition = new BookEdition(book.Id, "9780306406157", "Test Publisher", "Test Translator",
                "fa", 1400, 1, 100, BookFormat.Paperback);
            context.Add(edition);
            await context.SaveChangesAsync();
            var listing = new Listing(seller.Id, edition.Id, 1, 1000, 10, BookCondition.Good, "Notes inside", "actual.jpg");
            listing.Activate(true);
            context.Add(listing);
            await context.SaveChangesAsync();
            _userId = user.Id; _secondUserId = secondUser.Id; _bookId = book.Id;
            _listingId = listing.Id; _sellerId = seller.Id; _cityId = city.Id;
        }

        public async Task DisposeAsync()
        {
            if (_provider == null) return;
            try
            {
                if (!_database.StartsWith("KetabKhone_Test_", StringComparison.Ordinal) ||
                    !Guid.TryParseExact(_database["KetabKhone_Test_".Length..], "N", out _))
                    throw new InvalidOperationException("Refusing to delete a non-test database");
                using var scope = _provider.CreateScope();
                await scope.ServiceProvider.GetRequiredService<ShopContext>().Database.EnsureDeletedAsync();
            }
            finally { await _provider.DisposeAsync(); }
        }

        private async Task<long> CreateCart(long? userId = null)
        {
            using var scope = Provider.CreateScope();
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>()
                .Send(new AddItemOrderCommand(userId ?? _userId, _listingId, 1));
            Assert.Equal(OperationResultStatus.Success, result.Status);
            var context = scope.ServiceProvider.GetRequiredService<ShopContext>();
            return await context.Orders.Where(x => x.UserId == (userId ?? _userId) && x.Status == OrderStatus.Pending)
                .Select(x => x.Id).SingleAsync();
        }

        private CheckoutOrderCommand Checkout(long orderId) => new(_userId, orderId, _cityId, "1234567890",
            "Test Address", "09123456789", "Name", "Family", "1234567891");

        [SqlServerFact]
        public async Task Migration_and_snapshot_match_and_search_and_wishlist_queries_execute_in_sql()
        {
            using var scope = Provider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ShopContext>();
            Assert.False(context.Database.HasPendingModelChanges());
            Assert.Equal(context.Database.GetMigrations().ToArray(), (await context.Database.GetAppliedMigrationsAsync()).ToArray());
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
            var search = await mediator.Send(new SearchBooksQuery(Author: "Author", Publisher: "Publisher",
                Translator: "Translator", Isbn: "9780306406157", Condition: BookCondition.Good, MaximumPrice: 900));
            Assert.Equal(1, search.TotalCount);
            Assert.Equal(900m, Assert.Single(search.Items).Price);
            var added = await mediator.Send(new AddWishlistItemCommand(_userId, _bookId, null, 900, BookCondition.Good));
            Assert.Equal(OperationResultStatus.Success, added.Status);
            var matches = await mediator.Send(new GetWishlistMatchesQuery(_userId));
            Assert.Equal(1, matches.TotalCount);
            Assert.Equal(_listingId, Assert.Single(matches.Items).ListingId);
            var categories = await mediator.Send(new Shop.Query.Categories.GetList.GetListCategoryQuery());
            var category = Assert.Single(categories);
            Assert.Single(Assert.Single(category.ChildCategory).SecondaryChildCategory);
            var found = await mediator.Send(new Shop.Query.Categories.GetById.GetByIdCategoryQuery { CategoryId = category.Id });
            Assert.Equal(category.Title, found.Title);
            var children = await mediator.Send(new Shop.Query.Categories.GetByParentId.GetByParentIdCategoryQuery { ParentId = category.Id });
            Assert.Single(children);
            var comment = new Shop.Domain.Catalog.Reviews.Comment(_userId, _bookId, "Comment text");
            context.Add(comment);
            await context.SaveChangesAsync();
            var commentDto = await mediator.Send(new Shop.Query.Comment.GetById.GetByIdCommentQuery { CommentId = comment.Id });
            Assert.Equal(comment.Text, commentDto.Text);
        }

        [SqlServerFact]
        public async Task Generated_sql_can_be_replayed_without_changing_existing_data()
        {
            using var scope = Provider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ShopContext>();
            var sql = context.GetService<IMigrator>().GenerateScript(options: MigrationsSqlGenerationOptions.Idempotent);
            await context.Database.OpenConnectionAsync();
            try
            {
                var batches = System.Text.RegularExpressions.Regex.Split(sql, @"^GO\s*$",
                    System.Text.RegularExpressions.RegexOptions.Multiline | System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                for (var replay = 0; replay < 2; replay++)
                    foreach (var batch in batches.Where(x => !string.IsNullOrWhiteSpace(x)))
                        await context.Database.ExecuteSqlRawAsync(batch);
            }
            finally { await context.Database.CloseConnectionAsync(); }
            Assert.Equal(1, await context.Books.CountAsync());
            Assert.Equal(1, await context.Listings.CountAsync());
            Assert.Equal(context.Database.GetMigrations().ToArray(), (await context.Database.GetAppliedMigrationsAsync()).ToArray());
        }

        [SqlServerFact]
        public async Task Initial_migration_refuses_untracked_existing_schema_without_removing_data()
        {
            using var scope = Provider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ShopContext>();
            // Only this test's uniquely named disposable database is modified.
            await context.Database.ExecuteSqlRawAsync("DELETE FROM [__EFMigrationsHistory]");
            var error = await Assert.ThrowsAsync<Microsoft.Data.SqlClient.SqlException>(() => context.Database.MigrateAsync());
            Assert.Equal(51000, error.Number);
            Assert.Equal(1, await context.Books.CountAsync());
            Assert.Equal(2, await context.Users.CountAsync());
        }

        [SqlServerFact]
        public async Task Unverified_payment_does_not_confirm_order_or_consume_reserved_stock()
        {
            var orderId = await CreateCart();
            using (var scope = Provider.CreateScope())
            {
                var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                await mediator.Send(Checkout(orderId));
                var result = await mediator.Send(new ConfirmOrderPaymentCommand(orderId, "unverified"));
                Assert.Equal(OperationResultStatus.Error, result.Status);
            }
            using var verifyScope = Provider.CreateScope();
            var context = verifyScope.ServiceProvider.GetRequiredService<ShopContext>();
            var order = await context.Orders.SingleAsync(x => x.Id == orderId);
            var listing = await context.Listings.SingleAsync();
            Assert.Equal(OrderStatus.AwaitingPayment, order.Status);
            Assert.Equal(1, listing.Count);
            Assert.Single(listing.Reservations);
        }

        [SqlServerFact]
        public async Task Checkout_and_verified_payment_replay_deduct_stock_only_once()
        {
            var orderId = await CreateCart();
            using (var scope = Provider.CreateScope())
            {
                var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                Assert.Equal(OperationResultStatus.Success, (await mediator.Send(Checkout(orderId))).Status);
            }
            using (var scope = Provider.CreateScope())
            {
                var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                var command = new ConfirmOrderPaymentCommand(orderId, "verified-" + orderId);
                Assert.Equal(OperationResultStatus.Success, (await mediator.Send(command)).Status);
                Assert.Equal(OperationResultStatus.Success, (await mediator.Send(command)).Status);
            }
            using (var scope = Provider.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<ShopContext>();
                var listing = await context.Listings.SingleAsync();
                var order = await context.Orders.SingleAsync(x => x.Id == orderId);
                Assert.Equal(0, listing.Count);
                Assert.Empty(listing.Reservations);
                Assert.Equal(OrderStatus.Finally, order.Status);
                Assert.Equal(1000m, order.TotalPrice);
                Assert.Equal("Test Book", Assert.Single(order.OrderItems).Book.Title);
                Assert.Equal("actual.jpg", order.OrderItems[0].Book.ImageName);
                var filters = await scope.ServiceProvider.GetRequiredService<IMediator>()
                    .Send(new GetOrderByFilterQuery(new OrderFilterParam { PageId = 1, Take = 20 }));
                Assert.Equal(1000m, Assert.Single(filters.Data).TotalPrice);
            }
        }

        [SqlServerFact]
        public async Task Two_contexts_cannot_reserve_the_same_last_copy()
        {
            var firstOrder = await CreateCart();
            var secondOrder = await CreateCart(_secondUserId);
            using var firstScope = Provider.CreateScope();
            using var secondScope = Provider.CreateScope();
            var firstContext = firstScope.ServiceProvider.GetRequiredService<ShopContext>();
            var secondContext = secondScope.ServiceProvider.GetRequiredService<ShopContext>();
            var first = await firstContext.Listings.AsTracking().SingleAsync();
            var second = await secondContext.Listings.AsTracking().SingleAsync();
            first.Reserve(firstOrder, 1, Now, Now.AddMinutes(15));
            second.Reserve(secondOrder, 1, Now, Now.AddMinutes(15));
            await firstContext.SaveChangesAsync();
            await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => secondContext.SaveChangesAsync());
            using var verifyScope = Provider.CreateScope();
            var persisted = await verifyScope.ServiceProvider.GetRequiredService<ShopContext>().Listings.SingleAsync();
            Assert.Single(persisted.Reservations);
            Assert.Equal(firstOrder, persisted.Reservations[0].OrderId);
        }

        [SqlServerFact]
        public async Task Failed_checkout_save_rolls_back_order_and_reservation_together()
        {
            var orderId = await CreateCart();
            using var firstScope = Provider.CreateScope();
            var context = firstScope.ServiceProvider.GetRequiredService<ShopContext>();
            var order = await context.Orders.AsTracking().SingleAsync(x => x.Id == orderId);
            var listing = await context.Listings.AsTracking().SingleAsync();
            using (var competingScope = Provider.CreateScope())
            {
                var competing = competingScope.ServiceProvider.GetRequiredService<ShopContext>();
                var updated = await competing.Listings.AsTracking().SingleAsync();
                updated.Deactivate();
                await competing.SaveChangesAsync();
            }
            order.Checkout(new OrderAddress(new AddressDetails(_cityId, "1234567890", "Test Address", "09123456789",
                "Name", "Family", "1234567891")), new ShippingMethod("Post", 100), Now, Now.AddMinutes(15));
            listing.Reserve(order.Id, 1, Now, Now.AddMinutes(15));
            await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => context.SaveChangesAsync());
            using var verifyScope = Provider.CreateScope();
            var verify = verifyScope.ServiceProvider.GetRequiredService<ShopContext>();
            Assert.Equal(OrderStatus.Pending, (await verify.Orders.SingleAsync(x => x.Id == orderId)).Status);
            Assert.Empty((await verify.Listings.SingleAsync()).Reservations);
        }

        [SqlServerFact]
        public async Task Cancellation_releases_stock_and_wrong_customer_cannot_checkout()
        {
            var orderId = await CreateCart();
            using (var scope = Provider.CreateScope())
            {
                var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                Assert.Equal(OperationResultStatus.NotFound,
                    (await mediator.Send(Checkout(orderId) with { UserId = _secondUserId })).Status);
                Assert.Equal(OperationResultStatus.Success, (await mediator.Send(Checkout(orderId))).Status);
            }
            using (var scope = Provider.CreateScope())
            {
                var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                Assert.Equal(OperationResultStatus.Success, (await mediator.Send(new CancelOrderCommand(_userId, orderId))).Status);
                Assert.Equal(OperationResultStatus.Success, (await mediator.Send(new CancelOrderCommand(_userId, orderId))).Status);
            }
            using var verifyScope = Provider.CreateScope();
            var listing = await verifyScope.ServiceProvider.GetRequiredService<ShopContext>().Listings.SingleAsync();
            Assert.Equal(1, listing.AvailableCount(Now));
            Assert.Empty(listing.Reservations);
        }

        private sealed class QueryAdministrator : Shop.Query.Security.IQueryIdentity
        {
            public long? UserId => null;
            public long? SellerId => null;
            public bool IsAdministrator => true;
        }
        private sealed class FixedTime : TimeProvider
        {
            public override DateTimeOffset GetUtcNow() => new(Now);
        }
        private sealed class TestGateway : IOrderPaymentVerifier
        {
            public Task<VerifiedOrderPayment?> Verify(long orderId, string reference, CancellationToken cancellationToken) =>
                Task.FromResult<VerifiedOrderPayment?>(reference == "verified-" + orderId
                    ? new VerifiedOrderPayment(orderId, reference, 1000, "IRR") : null);
        }
    }
}
