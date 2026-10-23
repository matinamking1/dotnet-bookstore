using Shop.Application;
using Shop.Domain.Sales.Orders.Policies;
using Shop.Domain.Shared;
using Shop.Domain.Shared.ValueObject;
using Shop.Domain.Catalog.Authors;
using Shop.Domain.Catalog.Authors.Services;
using Shop.Query;
using Shop.Query.Security;
using Shop.Domain.Customers.Wallets;
using Shop.Domain.Customers.Wishlists;
using Shop.Domain.Identity.Roles;
using Shop.Domain.Identity.Roles.Enums;
using Shop.Domain.Identity.Roles.Services;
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

namespace Test.Query.Support
{
    public sealed class SqlTestDatabase : IAsyncLifetime
    {
        private readonly string _databaseName = "KetabKhone_Test_" + Guid.NewGuid().ToString("N");
        private ServiceProvider? _provider;
        public TestIdentity Identity { get; } = new();
        public long SecondUserId { get; private set; }
        public long RoleId { get; private set; }
        public long CommentId { get; private set; }
        public long PendingOrderId { get; private set; }
        public long PaidOrderId { get; private set; }
        public long BannerId { get; private set; }
        public long SliderId { get; private set; }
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
            ApplicationBootstrapper.InitDomainServices(services);
            InfrastructureBootstrapper.Init(services,
                $"Server=(localdb)\\MSSQLLocalDB;Database={_databaseName};Integrated Security=true;TrustServerCertificate=true;Pooling=false",
                new CheckoutPolicy(new ShippingMethod("Post", 100), TimeSpan.FromMinutes(15)));
            services.AddSingleton<IQueryIdentity>(Identity);
            services.AddSingleton<TimeProvider>(new FixedTime());
            QueryBootstrapper.Init(services);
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
                var secondUser = User.Register("second@example.com", "test-hash", scope.ServiceProvider.GetRequiredService<IUserDomainService>());
                var role = new Role("Query admin", new() { new RolePermission(Permission.ManageCatalog) }, scope.ServiceProvider.GetRequiredService<IRoleDomainService>());
                var banner = new Shop.Domain.Content.Banner("/books", "banner.jpg", (Shop.Domain.Content.Enums.BannerPosition)0);
                var slider = new Shop.Domain.Content.Slider("Slider", "/books", "slider.jpg");
                context.AddRange(secondUser,role,banner,slider);
                await context.SaveChangesAsync();
                user.AddAddress(new AddressDetails(city.Id,"1234567890","Address","09123456789","Name","Family","1234567891"));
                user.SetRole(new() { new UserRole(role.Id) });
                book.AddImage(new BookImage("gallery.jpg",1));
                book.SetSpecification(new() { new BookSpecification("Language","Persian") });
                var wallet = new WalletAccount(user.Id);
                var deposit = wallet.RequestDeposit(10000.12m,"Confirmed deposit");
                wallet.ConfirmDeposit(deposit,"verified-wallet",Now);
                wallet.RequestDeposit(20000,"Pending deposit");
                var wishlist = new Wishlist(user.Id);
                wishlist.Add(book.Id,null,20000,BookCondition.Good);
                var comment = new Shop.Domain.Catalog.Reviews.Comment(user.Id,book.Id,"Approved review");
                comment.ChangeStatus(Shop.Domain.Catalog.Reviews.Enums.CommentStatus.Accepted);
                var pending = new Order(user.Id);
                pending.AddItem(listing.Id,12345.67m,1,new PurchasedBook(book.Id,edition.Id,seller.Id,"Historical title",edition.Isbn,"Publisher","Translator","Seed shop",new Slug("seed-book"),"actual.jpg",BookCondition.Good,"Used"));
                var paid = new Order(user.Id);
                paid.AddItem(listing.Id,12345.67m,1,new PurchasedBook(book.Id,edition.Id,seller.Id,"Historical title",edition.Isbn,"Publisher","Translator","Seed shop",new Slug("seed-book"),"actual.jpg",BookCondition.Good,"Used"));
                paid.ApplyDiscount(new Discount("Discount",10));
                paid.Checkout(new OrderAddress(new AddressDetails(city.Id,"1234567890","Snapshot address","09123456789","Name","Family","1234567891")),new ShippingMethod("Post",100),Now,Now.AddMinutes(15));
                paid.ConfirmPayment("verified-order",paid.TotalPrice,Now);
                context.AddRange(wallet,wishlist,comment,pending,paid);
                await context.SaveChangesAsync();
                SecondUserId=secondUser.Id;RoleId=role.Id;CommentId=comment.Id;BannerId=banner.Id;SliderId=slider.Id;
                PendingOrderId=pending.Id;PaidOrderId=paid.Id;
                Identity.UserId=user.Id;Identity.SellerId=seller.Id;Identity.IsAdministrator=true;
            }
            catch
            {
                await DisposeAsync();
                throw;
            }
        }

        public async Task<SqlTestSession> OpenSession()
        {
            Identity.UserId=UserId; Identity.SellerId=SellerId; Identity.IsAdministrator=true;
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

    public sealed class TestIdentity : IQueryIdentity
    {
        public long? UserId { get; set; }
        public long? SellerId { get; set; }
        public bool IsAdministrator { get; set; }
    }
    internal sealed class FixedTime : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => new(SqlTestDatabase.Now);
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
