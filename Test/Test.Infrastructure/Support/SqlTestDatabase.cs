using Shop.Application;
using Shop.Domain.Sales.Orders.Policies;
using Shop.Domain.Shared.ValueObject;
using Shop.Domain.Catalog.Authors;
using Shop.Domain.Catalog.Authors.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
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
using Shop.Domain.Sales.Orders.ValueObject;
using Shop.Infrastructure;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Domain.Marketplace.Listings.Enums;

namespace Test.Infrastructure.Support
{
    public sealed class SqlTestDatabase : IAsyncLifetime
    {
        private readonly string _databaseName = "KetabKhone_Test_" + Guid.NewGuid().ToString("N");
        private ServiceProvider? _provider;
        public long UserId { get; private set; }
        public long SellerId { get; private set; }
        public long StateId { get; private set; }
        public long CityId { get; private set; }
        public long CategoryId { get; private set; }
        public long ChildId { get; private set; }
        public long LeafId { get; private set; }
        public long AuthorId { get; private set; }
        public long BookId { get; private set; }
        public long EditionId { get; private set; }
        public long ListingId { get; private set; }
        public static DateTime Now => new(2026, 10, 16, 12, 0, 0, DateTimeKind.Utc);

        public IServiceScope CreateScope() => (_provider ?? throw new InvalidOperationException("Database not initialized")).CreateScope();

        public async Task InitializeAsync()
        {
            if (Environment.GetEnvironmentVariable("KETABKHONE_TEST_LOCALDB") != "1") return;
            var services = new ServiceCollection();
            using var signingKey = System.Security.Cryptography.RSA.Create(2048);
            services.AddSingleton(new Shop.Infrastructure.Security.Tokens.JwtAccessTokenOptions(
                "https://issuer.example.test", "shop-test", signingKey.ExportRSAPrivateKeyPem()));
            ApplicationBootstrapper.InitDomainServices(services);
            InfrastructureBootstrapper.Init(services,
                $"Server=(localdb)\\MSSQLLocalDB;Database={_databaseName};Integrated Security=true;TrustServerCertificate=true;Pooling=false",
                new CheckoutPolicy(new ShippingMethod("Post", 100), TimeSpan.FromMinutes(15)));
            _provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });
            try
            {
                using var scope = CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<ShopContext>();
                await context.Database.MigrateAsync();
                var user = User.Register("seed@example.com", "test-hash", scope.ServiceProvider.GetRequiredService<IUserDomainService>());
                var state = new State("Seed state");
                var categoryService = scope.ServiceProvider.GetRequiredService<ICategoryDomainService>();
                var category = new Category("Root", new Slug("seed-root"), new SeoData("Title", "Description", "Keywords", true, "https://example.test", "{}"), categoryService);
                context.AddRange(user, state, category);
                await context.SaveChangesAsync();
                category.AddChild("Child", new Slug("seed-child"), new SeoData("Title", "Description", "Keywords", true, "https://example.test", "{}"), categoryService);
                var city = new City("Seed city", state.Id, scope.ServiceProvider.GetRequiredService<ICityDomainService>());
                context.Add(city);
                await context.SaveChangesAsync();
                var child = Assert.Single(category.Childes);
                child.AddChild("Leaf", new Slug("seed-leaf"), new SeoData("Title", "Description", "Keywords", true, "https://example.test", "{}"), categoryService);
                var seller = new Seller("1234567891", user.Id, "Seed shop", scope.ServiceProvider.GetRequiredService<ISellerDomainService>());
                seller.ChangeStatus(SellerStatus.Accepted);
                context.Add(seller);
                await context.SaveChangesAsync();
                var leaf = Assert.Single(child.Childes);
                var book = new Book(scope.ServiceProvider.GetRequiredService<IBookDomainService>(), "Seed book", "cover.jpg",
                    "Description", category.Id, child.Id, leaf.Id, new Slug("seed-book"), new SeoData("Title", "Description", "Keywords", true, "https://example.test", "{}"));
                var author = new Author(scope.ServiceProvider.GetRequiredService<IAuthorDomainService>(), "Author", new Slug("seed-author"), "Author biography");
                context.Add(author);
                await context.SaveChangesAsync();
                AuthorId = author.Id;
                book.SetAuthors(new[] { author.Id });
                context.Add(book);
                await context.SaveChangesAsync();
                var edition = new BookEdition(book.Id, "9780306406157", "Publisher", "Translator", "fa", 1400, 1, 100, BookFormat.Paperback);
                context.Add(edition);
                await context.SaveChangesAsync();
                var listing = new Listing(seller.Id, edition.Id, 3, 12345.67m, null, BookCondition.Good, "Used", "actual.jpg");
                listing.Activate(true);
                context.Add(listing);
                await context.SaveChangesAsync();
                UserId = user.Id; SellerId = seller.Id; StateId = state.Id; CityId = city.Id;
                CategoryId = category.Id; ChildId = child.Id; LeafId = leaf.Id;
                BookId = book.Id; EditionId = edition.Id; ListingId = listing.Id;
            }
            catch
            {
                await DisposeAsync();
                throw;
            }
        }

        public async Task<SqlTestSession> OpenSession()
        {
            var scope = CreateScope();
            try
            {
                var context = scope.ServiceProvider.GetRequiredService<ShopContext>();
                return new SqlTestSession(scope, context, await context.Database.BeginTransactionAsync());
            }
            catch { scope.Dispose(); throw; }
        }

        public async Task DisposeAsync()
        {
            if (_provider == null) return;
            try
            {
                if (!_databaseName.StartsWith("KetabKhone_Test_", StringComparison.Ordinal) ||
                    !Guid.TryParseExact(_databaseName["KetabKhone_Test_".Length..], "N", out _))
                    throw new InvalidOperationException("Refusing to delete a non-test database");
                using var scope = CreateScope();
                await scope.ServiceProvider.GetRequiredService<ShopContext>().Database.EnsureDeletedAsync();
            }
            finally { await _provider.DisposeAsync(); _provider = null; }
        }
    }

    public sealed class SqlTestSession : IAsyncDisposable
    {
        private readonly IServiceScope _scope;
        private readonly IDbContextTransaction _transaction;
        public ShopContext Context { get; }
        public T Get<T>() where T : notnull => _scope.ServiceProvider.GetRequiredService<T>();
        public Task CommitAsync() => _transaction.CommitAsync();

        public SqlTestSession(IServiceScope scope, ShopContext context, IDbContextTransaction transaction)
        { _scope = scope; Context = context; _transaction = transaction; }

        public async ValueTask DisposeAsync()
        {
            try { await _transaction.DisposeAsync(); } // Uncommitted changes are rolled back for every test.
            finally { _scope.Dispose(); }
        }
    }
}
