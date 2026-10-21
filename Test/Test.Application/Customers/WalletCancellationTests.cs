using NSubstitute;
using Shop.Application.Customers.Wallets.RequestDeposit;
using Shop.Domain.Customers.Users;
using Shop.Domain.Customers.Users.Repository;
using Shop.Domain.Customers.Users.Services;
using Shop.Domain.Customers.Wallets;
using Shop.Domain.Customers.Wallets.Enums;
using Shop.Domain.Customers.Wallets.Repository;

namespace Test.Application.Customers
{
    public class WalletCancellationTests
    {
        [Fact]
        public async Task Deposit_passes_the_request_token_to_reads_add_and_save()
        {
            //Arrange
            var users = Substitute.For<IUserRepository>();
            var wallets = Substitute.For<IWalletAccountRepository>();
            using var source = new CancellationTokenSource();
            var token = source.Token;
            var user = User.Register("token@example.com", "hash", Substitute.For<IUserDomainService>());
            users.GetAsync(1, token).Returns(user);
            var command = new RequestWalletDepositCommand(1, 10000, "Deposit", false, WalletType.Deposit);

            //Acct
            await new RequestWalletDepositCommandHandler(wallets, users).Handle(command, token);

            //Assert
            await users.Received(1).GetAsync(1, token);
            await wallets.Received(1).GetByUser(1, token);
            await wallets.Received(1).AddAsync(Arg.Is<WalletAccount>(x => x.UserId == 1 && x.Entries.Count == 1), token);
            await wallets.Received(1).Save(token);
        }

        [Fact]
        public async Task Cancellation_during_a_repository_read_prevents_deposit_and_save()
        {
            //Arrange
            var users = Substitute.For<IUserRepository>();
            var wallets = Substitute.For<IWalletAccountRepository>();
            var account = new WalletAccount(1);
            var user = User.Register("test@example.com", "hash", Substitute.For<IUserDomainService>());
            using var source = new CancellationTokenSource();
            users.GetAsync(1, source.Token).Returns(_ =>
            {
                source.Cancel();
                return Task.FromResult<User?>(user);
            });
            wallets.GetByUser(1, source.Token).Returns(account);
            var command = new RequestWalletDepositCommand(1, 10000, "Deposit", false, WalletType.Deposit);
            //Acct
            await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
                new RequestWalletDepositCommandHandler(wallets, users).Handle(command, source.Token));
            //Assert
            Assert.Empty(account.Entries);
            Assert.Equal(0m, account.Balance);
            await wallets.DidNotReceiveWithAnyArgs().Save();
            await wallets.DidNotReceiveWithAnyArgs().AddAsync(Arg.Any<WalletAccount>());
        }
    }
}
