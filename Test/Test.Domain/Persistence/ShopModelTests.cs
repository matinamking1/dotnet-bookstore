using Common.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Shop.Domain.Catalog.Books;
using Shop.Domain.Catalog.Editions;
using Shop.Domain.Customers.Wallets;
using Shop.Domain.Marketplace.Listings;
using Shop.Domain.Sales.Orders;
using Shop.Infrastructure.Persistent.Ef;

namespace Test.Domain.Persistence
{
    public class ShopModelTests
    {
        private static ShopContext Context() => new(new DbContextOptionsBuilder<ShopContext>()
            .UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=ModelOnly;Integrated Security=true;TrustServerCertificate=true")
            .Options);

        [Fact]
        public void SqlServer_model_is_valid_and_create_script_contains_business_constraints()
        {
            using var context = Context();
            var sql = context.Database.GenerateCreateScript(); // Does not open a connection.
            Assert.Contains("CREATE TABLE [catalog].[Books]", sql);
            Assert.Contains("CREATE TABLE [catalog].[BookEditions]", sql);
            Assert.Contains("CREATE TABLE [seller].[Listings]", sql);
            Assert.Contains("CREATE TABLE [seller].[StockReservations]", sql);
            Assert.Contains("CK_Listings_StockPrice", sql);
            Assert.Contains("decimal(18,2)", sql);
            Assert.Contains("[Status] = 0", sql);
            Assert.Contains("WHERE [Isbn] IS NOT NULL", sql);
            Assert.Contains("CREATE TABLE [user].[WalletAccounts]", sql);
        }

        [Fact]
        public void Mutable_aggregate_roots_have_concurrency_tokens_and_domain_events_are_not_persisted()
        {
            using var context = Context();
            foreach (var type in new[] { typeof(Listing), typeof(Order), typeof(WalletAccount) })
            {
                var entity = context.Model.FindEntityType(type);
                Assert.NotNull(entity);
                Assert.True(entity.FindProperty("Version")?.IsConcurrencyToken);
            }
            foreach (var type in context.Model.GetEntityTypes().Where(x => typeof(AggregateRoot).IsAssignableFrom(x.ClrType)))
                Assert.Null(type.FindNavigation(nameof(AggregateRoot.DomainEvents)));
            Assert.DoesNotContain(typeof(Book).Assembly.GetReferencedAssemblies(), x => x.Name is "MediatR" or "Microsoft.EntityFrameworkCore");
            Assert.DoesNotContain(typeof(AggregateRoot).Assembly.GetReferencedAssemblies(), x => x.Name is "MediatR" or "Microsoft.EntityFrameworkCore");
        }

        [Fact]
        public void Loading_orders_uses_owned_snapshots_and_read_queries_default_to_no_tracking()
        {
            using var context = Context();
            var query = context.Orders.Where(x => x.UserId == 1).ToQueryString();
            Assert.Contains("OrderItems", query);
            Assert.Contains("OrderShipments", query);
            Assert.Contains("OrderAddresses", query);
            Assert.Equal(QueryTrackingBehavior.NoTracking, context.ChangeTracker.QueryTrackingBehavior);
        }
    }
}
