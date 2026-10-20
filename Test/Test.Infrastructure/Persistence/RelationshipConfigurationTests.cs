using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using Shop.Domain.Catalog.Books;
using Shop.Domain.Catalog.Editions;
using Shop.Domain.Customers.Users;
using Shop.Domain.Customers.Wallets;
using Shop.Domain.Customers.Wishlists;
using Shop.Domain.Marketplace.Sellers;
using Shop.Domain.Sales.Orders;
using Shop.Domain.Sales.Orders.ValueObject;
using Shop.Infrastructure.Persistent.Ef;
using Test.Infrastructure.Support;

namespace Test.Infrastructure.Persistence
{
    public class RelationshipConfigurationTests : IAsyncLifetime
    {
        private readonly SqlTestDatabase _database = new();
        public Task InitializeAsync() => _database.InitializeAsync();
        public Task DisposeAsync() => _database.DisposeAsync();

        [Fact]
        public void Unique_user_accounts_are_one_to_one_and_all_purchase_references_are_restricted()
        {
            using var context = new ShopContext(new DbContextOptionsBuilder<ShopContext>()
                .UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=ModelOnly;Integrated Security=true").Options);
            foreach (var type in new[] { typeof(Seller), typeof(WalletAccount), typeof(Wishlist) })
            {
                var entity = context.Model.FindEntityType(type);
                Assert.NotNull(entity);
                var relation = Assert.Single(entity.GetForeignKeys(), x => x.PrincipalEntityType.ClrType == typeof(User));
                Assert.True(relation.IsUnique);
                Assert.True(relation.IsRequired);
                Assert.Equal(DeleteBehavior.Restrict, relation.DeleteBehavior);
            }
            var snapshot = Assert.Single(context.Model.GetEntityTypes(), x => x.ClrType == typeof(PurchasedBook));
            foreach (var principal in new[] { typeof(Book), typeof(BookEdition), typeof(Seller) })
            {
                var relation = Assert.Single(snapshot.GetForeignKeys(), x => x.PrincipalEntityType.ClrType == principal);
                Assert.Equal(DeleteBehavior.Restrict, relation.DeleteBehavior);
                Assert.False(relation.IsOwnership);
            }
            var shipment = context.Model.FindEntityType(typeof(OrderShipment));
            Assert.NotNull(shipment);
            Assert.Equal(DeleteBehavior.Restrict, Assert.Single(shipment.GetForeignKeys(),
                x => x.PrincipalEntityType.ClrType == typeof(Seller)).DeleteBehavior);
        }

        [SqlServerFact]
        public async Task Dapper_join_reads_all_purchase_relations_without_rebuilding_historical_snapshot()
        {
            await using var session = await _database.OpenSession();
            await FinancialGraph.Create(session, _database);
            await session.Context.Database.ExecuteSqlInterpolatedAsync($"UPDATE [catalog].[Books] SET [Title]={"Changed live title"} WHERE [Id]={_database.BookId}");
            var connection = session.Context.Database.GetDbConnection();
            var row = await connection.QuerySingleAsync<PurchaseRow>(new CommandDefinition(@"
SELECT o.[Id] AS OrderId, i.[ListingId], i.[Book_BookId] AS BookId,
       i.[Book_BookEditionId] AS BookEditionId, i.[Book_SellerId] AS SellerId,
       sh.[SellerId] AS ShipmentSellerId, i.[Book_Title] AS SnapshotTitle, b.[Title] AS CurrentTitle
FROM [order].[Orders] o
JOIN [order].[OrderItems] i ON i.[OrderId]=o.[Id]
JOIN [catalog].[Books] b ON b.[Id]=i.[Book_BookId]
JOIN [catalog].[BookEditions] e ON e.[Id]=i.[Book_BookEditionId]
JOIN [seller].[Sellers] s ON s.[Id]=i.[Book_SellerId]
JOIN [seller].[Listings] l ON l.[Id]=i.[ListingId]
JOIN [order].[OrderShipments] sh ON sh.[OrderId]=o.[Id] AND sh.[SellerId]=s.[Id]
WHERE o.[UserId]=@UserId AND o.[PaymentReference]=@Reference",
                new { UserId = _database.UserId, Reference = "graph-order-payment" },
                transaction: session.Context.Database.CurrentTransaction?.GetDbTransaction()));
            Assert.Equal(_database.BookId, row.BookId);
            Assert.Equal(_database.EditionId, row.BookEditionId);
            Assert.Equal(_database.ListingId, row.ListingId);
            Assert.Equal(_database.SellerId, row.SellerId);
            Assert.Equal(row.SellerId, row.ShipmentSellerId);
            Assert.Equal("Historical title", row.SnapshotTitle);
            Assert.Equal("Changed live title", row.CurrentTitle);
        }

        [SqlServerTheory]
        [InlineData("snapshot", 51001)]
        [InlineData("shipment", 51002)]
        public async Task Upgrade_refuses_invalid_historical_references_without_deleting_or_guessing_data(string kind, int expectedError)
        {
            using var scope = _database.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ShopContext>();
            var migrator = context.GetService<IMigrator>();
            await using (var setup = await _database.OpenSession())
            { await FinancialGraph.Create(setup, _database); await setup.CommitAsync(); }
            // Remove only this disposable fixture's author data before testing the earlier relationship migration.
            await context.Database.ExecuteSqlRawAsync("DELETE FROM [user].[WishlistItems]; DELETE FROM [catalog].[BookAuthors]; DELETE FROM [catalog].[Authors]");
            await migrator.MigrateAsync("20261016021932_InitialBookstore");
            var sql = kind == "snapshot"
                ? "UPDATE [order].[OrderItems] SET [Book_BookId]=9223372036854775807"
                : "UPDATE [order].[OrderShipments] SET [SellerId]=9223372036854775807";
            await context.Database.ExecuteSqlRawAsync(sql);
            var error = await Assert.ThrowsAsync<SqlException>(() => migrator.MigrateAsync());
            Assert.Equal(expectedError, error.Number);
            Assert.Single(await context.Database.GetAppliedMigrationsAsync());
            Assert.Equal(2, await context.Orders.CountAsync());
            Assert.Equal(1, await context.Books.CountAsync());
            if (kind == "snapshot")
                Assert.Equal(long.MaxValue, (await context.Orders.SingleAsync(x => x.PaymentReference != null)).OrderItems[0].Book.BookId);
        }

        [SqlServerFact]
        public async Task Upgrade_from_initial_schema_preserves_existing_order_data_and_down_restores_only_relationships()
        {
            using var scope = _database.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ShopContext>();
            var migrator = context.GetService<IMigrator>();
            await using (var setup = await _database.OpenSession())
            { await FinancialGraph.Create(setup, _database); await setup.CommitAsync(); }
            // Remove only this disposable fixture's author data before testing the earlier relationship migration.
            await context.Database.ExecuteSqlRawAsync("DELETE FROM [user].[WishlistItems]; DELETE FROM [catalog].[BookAuthors]; DELETE FROM [catalog].[Authors]");
            await migrator.MigrateAsync("20261016021932_InitialBookstore");
            await migrator.MigrateAsync();
            Assert.False(context.Database.HasPendingModelChanges());
            Assert.Equal(context.Database.GetMigrations().ToArray(), (await context.Database.GetAppliedMigrationsAsync()).ToArray());
            Assert.Equal("Historical title", (await context.Orders.SingleAsync(x => x.PaymentReference != null)).OrderItems[0].Book.Title);
            await migrator.MigrateAsync("20261016021932_InitialBookstore");
            Assert.Equal(2, await context.Orders.CountAsync());
            await migrator.MigrateAsync();
            Assert.Equal(2, await context.Orders.CountAsync());
        }

        private sealed class PurchaseRow
        {
            public long OrderId { get; set; }
            public long ListingId { get; set; }
            public long BookId { get; set; }
            public long BookEditionId { get; set; }
            public long SellerId { get; set; }
            public long ShipmentSellerId { get; set; }
            public string SnapshotTitle { get; set; } = string.Empty;
            public string CurrentTitle { get; set; } = string.Empty;
        }
    }
}
