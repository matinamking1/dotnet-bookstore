using NSubstitute;
using Shop.Application.Customers.Wallets.RequestDeposit;
using Shop.Domain.Customers.Users;
using Shop.Domain.Customers.Users.Enums;
using Shop.Domain.Customers.Users.Repository;
using Shop.Domain.Customers.Users.Services;
using Shop.Domain.Customers.Wallets;

namespace Test.Application.Customers
{
    public class WalletCancellationTests
    {
        [Fact]
        public async Task Cancellation_during_a_repository_read_prevents_deposit_and_save()
        {
            var users = Substitute.For<IUserRepository>();
            var wallets = Substitute.For<IWalletAccountRepository>();
            var account = new WalletAccount(1);
            var user = User.Register("test@example.com", "hash", Substitute.For<IUserDomainService>());
            using var source = new CancellationTokenSource();
            users.GetAsync(1).Returns(_ =>
            {
                source.Cancel();
                return Task.FromResult<User?>(user);
            });
            wallets.GetByUser(1).Returns(account);
            var command = new ChargeWalletUserCommand(1, 10000, "Deposit", false, WalletType.Deposit);
            await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
                new ChargeWalletUserCommandHandler(wallets, users).Handle(command, source.Token));
            Assert.Empty(account.Entries);
            Assert.Equal(0m, account.Balance);
            await wallets.DidNotReceive().Save();
            await wallets.DidNotReceive().AddAsync(Arg.Any<WalletAccount>());
        }
    }
}
