using Shop.Domain.Catalog.Authors.Repository;
using Shop.Domain.Catalog.Categories.Repository;
using Shop.Domain.Customers.Wallets.Repository;
using Shop.Domain.Customers.Wishlists.Repository;
using Shop.Domain.Geography.States;
using Shop.Domain.Geography.States.Repository;
using Shop.Domain.Sales.Orders.Repository;
using Test.Infrastructure.Support;

namespace Test.Infrastructure.Persistence
{
    public class RepositoryCancellationTests : IClassFixture<SqlTestDatabase>
    {
        private readonly SqlTestDatabase _database;
        public RepositoryCancellationTests(SqlTestDatabase database) => _database = database;

        [SqlServerTheory]
        [InlineData("Read")]
        [InlineData("Tracking")]
        [InlineData("Exists")]
        [InlineData("Add")]
        [InlineData("AddRange")]
        [InlineData("Save")]
        [InlineData("Category")]
        [InlineData("Wallet")]
        [InlineData("Wishlist")]
        [InlineData("Order")]
        [InlineData("Authors")]
        [InlineData("EmptyAuthors")]
        public async Task Cancelled_operations_propagate_cancellation_without_persisting(string operation)
        {
            await using var session = await _database.OpenSession();
            var repository = session.Get<IStateRepository>();
            var entity = new State("Cancelled repository operation");
            if (operation == "Save") repository.Add(entity);
            using var source = new CancellationTokenSource();
            source.Cancel();
            var token = source.Token;

            await Assert.ThrowsAnyAsync<OperationCanceledException>(async () =>
            {
                switch (operation)
                {
                    case "Read": await repository.GetAsync(_database.StateId, token); break;
                    case "Tracking": await repository.GetTracking(_database.StateId, token); break;
                    case "Exists": await repository.ExistsAsync(x => x.Id == _database.StateId, token); break;
                    case "Add": await repository.AddAsync(entity, token); break;
                    case "AddRange": await repository.AddRange(new[] { entity }, token); break;
                    case "Save": await repository.Save(token); break;
                    case "Category": await session.Get<ICategoryRepository>().GetTracking(_database.CategoryId, token); break;
                    case "Wallet": await session.Get<IWalletAccountRepository>().GetByUser(_database.UserId, token); break;
                    case "Wishlist": await session.Get<IWishlistRepository>().GetByUser(_database.UserId, token); break;
                    case "Order": await session.Get<IOrderRepository>().CurrentOrderBy(_database.UserId, token); break;
                    case "Authors": await session.Get<IAuthorRepository>().AllExistAsync(new[] { _database.AuthorId }, token); break;
                    case "EmptyAuthors": await session.Get<IAuthorRepository>().AllExistAsync(Array.Empty<long>(), token); break;
                    default: throw new ArgumentOutOfRangeException(nameof(operation));
                }
            });

            Assert.Equal(0, entity.Id);
            if (operation != "Save") Assert.Empty(session.Context.ChangeTracker.Entries());
            Assert.False(await repository.ExistsAsync(x => x.Name == entity.Name));
        }
    }
}
