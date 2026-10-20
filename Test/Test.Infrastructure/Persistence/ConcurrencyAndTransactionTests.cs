using System.Linq.Expressions;
using Common.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Shop.Domain.Customers.Users;
using Shop.Domain.Customers.Wallets;
using Shop.Domain.Customers.Wallets.Repository;
using Shop.Domain.Customers.Wishlists;
using Shop.Domain.Marketplace.Listings;
using Shop.Domain.Marketplace.Sellers;
using Shop.Domain.Marketplace.Sellers.Enums;
using Shop.Domain.Sales.Orders;
using Shop.Domain.Sales.Orders.Enums;
using Test.Infrastructure.Support;

namespace Test.Infrastructure.Persistence
{
    public class ConcurrencyAndTransactionTests : IAsyncLifetime
    {
        private readonly SqlTestDatabase _database = new();
        public Task InitializeAsync() => _database.InitializeAsync();
        public Task DisposeAsync() => _database.DisposeAsync();

        [SqlServerTheory]
        [InlineData("Listing")]
        [InlineData("Seller")]
        [InlineData("Order")]
        [InlineData("User")]
        [InlineData("Wallet")]
        [InlineData("Wishlist")]
        public async Task Every_versioned_root_rejects_a_stale_write_without_persisting_its_children(string kind)
        {
            await using (var setup = await _database.OpenSession())
            {
                await FinancialGraph.Create(setup, _database);
                await setup.CommitAsync();
            }
            using var firstScope = _database.CreateScope();
            using var secondScope = _database.CreateScope();
            var first = firstScope.ServiceProvider.GetRequiredService<Shop.Infrastructure.Persistent.Ef.ShopContext>();
            var second = secondScope.ServiceProvider.GetRequiredService<Shop.Infrastructure.Persistent.Ef.ShopContext>();
            switch (kind)
            {
                case "Listing":
                    await Check(first, second, (Listing x) => x.Id == _database.ListingId,
                        x => x.Deactivate(), x => x.Activate(true), x => Assert.False(x.IsActive)); break;
                case "Seller":
                    await Check(first, second, (Seller x) => x.Id == _database.SellerId,
                        x => x.ChangeStatus(SellerStatus.InActive), x => x.ChangeStatus(SellerStatus.Rejected),
                        x => Assert.Equal(SellerStatus.InActive, x.SellerStatus)); break;
                case "Order":
                    await Check(first, second, (Order x) => x.Status == OrderStatus.Pending,
                        x => x.Cancel(), x => x.Cancel(), x => Assert.Equal(OrderStatus.Rejected, x.Status)); break;
                case "User":
                    await Check(first, second, (User x) => x.Id == _database.UserId,
                        x => x.SetAvatar("first.jpg"), x => x.SetAvatar("second.jpg"), x => Assert.Equal("first.jpg", x.AvatarName)); break;
                case "Wallet":
                    await Check(first, second, (WalletAccount x) => x.UserId == _database.UserId,
                        x => x.Withdraw(1000, "first-withdrawal", "First", SqlTestDatabase.Now),
                        x => x.Withdraw(2000, "second-withdrawal", "Second", SqlTestDatabase.Now), x =>
                        { Assert.Equal(9000.12m, x.Balance); Assert.Equal(2, x.Entries.Count); Assert.DoesNotContain(x.Entries, e => e.Reference == "second-withdrawal"); }); break;
                case "Wishlist":
                    await Check(first, second, (Wishlist x) => x.UserId == _database.UserId,
                        x => x.Remove(Assert.Single(x.Items).Id), x => x.Add(_database.BookId, _database.EditionId, 123, null),
                        x => Assert.Empty(x.Items)); break;
                default: throw new ArgumentOutOfRangeException(nameof(kind));
            }
        }

        private static async Task Check<T>(DbContext first, DbContext second, Expression<Func<T, bool>> predicate,
            Action<T> firstChange, Action<T> secondChange, Action<T> verify) where T : AggregateRoot
        {
            var winner = await first.Set<T>().AsTracking().SingleAsync(predicate);
            var loser = await second.Set<T>().AsTracking().SingleAsync(predicate);
            firstChange(winner); secondChange(loser);
            await first.SaveChangesAsync();
            await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => second.SaveChangesAsync());
            first.ChangeTracker.Clear();
            verify(await first.Set<T>().SingleAsync(x => x.Id == winner.Id));
        }

        [SqlServerFact]
        public async Task Failure_in_one_root_rolls_back_other_roots_and_owned_inserts_from_the_same_save()
        {
            await using (var setup = await _database.OpenSession())
            { await FinancialGraph.Create(setup, _database); await setup.CommitAsync(); }
            using var staleScope = _database.CreateScope();
            var stale = staleScope.ServiceProvider.GetRequiredService<Shop.Infrastructure.Persistent.Ef.ShopContext>();
            var wallet = await stale.WalletAccounts.AsTracking().SingleAsync();
            var user = await stale.Users.AsTracking().SingleAsync(x => x.Id == _database.UserId);
            using (var winnerScope = _database.CreateScope())
            {
                var winner = winnerScope.ServiceProvider.GetRequiredService<Shop.Infrastructure.Persistent.Ef.ShopContext>();
                var updated = await winner.WalletAccounts.AsTracking().SingleAsync();
                updated.Withdraw(100, "winner", "Winner", SqlTestDatabase.Now);
                await winner.SaveChangesAsync();
            }
            user.SetAvatar("must-rollback.jpg");
            wallet.Withdraw(200, "loser", "Loser", SqlTestDatabase.Now);
            await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => stale.SaveChangesAsync());
            using var verifyScope = _database.CreateScope();
            var verify = verifyScope.ServiceProvider.GetRequiredService<Shop.Infrastructure.Persistent.Ef.ShopContext>();
            Assert.Equal("avatar.png", (await verify.Users.SingleAsync(x => x.Id == user.Id)).AvatarName);
            var persisted = await verify.WalletAccounts.SingleAsync();
            Assert.Equal(9900.12m, persisted.Balance);
            Assert.DoesNotContain(persisted.Entries, x => x.Reference == "loser");
        }

        [SqlServerFact]
        public async Task Confirmed_wallet_deposit_and_withdrawal_are_idempotent_across_context_reloads()
        {
            Guid transactionId;
            await using (var session = await _database.OpenSession())
            {
                var wallet = new WalletAccount(_database.UserId);
                transactionId = wallet.RequestDeposit(10000.12m, "Deposit");
                session.Context.Add(wallet); await session.Context.SaveChangesAsync();
                wallet.ConfirmDeposit(transactionId, "verified", SqlTestDatabase.Now);
                await session.Context.SaveChangesAsync(); await session.CommitAsync();
            }
            await using (var replay = await _database.OpenSession())
            {
                var wallet = await replay.Get<IWalletAccountRepository>().GetByUser(_database.UserId);
                Assert.NotNull(wallet);
                wallet.ConfirmDeposit(transactionId, "verified", SqlTestDatabase.Now);
                Assert.Equal(0, await replay.Context.SaveChangesAsync());
                wallet.Withdraw(123.45m, "withdraw-once", "Purchase", SqlTestDatabase.Now);
                await replay.Context.SaveChangesAsync(); await replay.CommitAsync();
            }
            await using var final = await _database.OpenSession();
            var persisted = await final.Get<IWalletAccountRepository>().GetByUser(_database.UserId);
            Assert.NotNull(persisted);
            persisted.Withdraw(123.45m, "withdraw-once", "Purchase", SqlTestDatabase.Now);
            Assert.Equal(0, await final.Context.SaveChangesAsync());
            Assert.Equal(9876.67m, persisted.Balance);
            Assert.Equal(2, persisted.Entries.Count);
        }
    }
}
