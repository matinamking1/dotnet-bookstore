using Common.Application;
using Common.Application.Validation;
using FluentAssertions;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Shop.Application.Customers.Wallets.RequestDeposit;
using Shop.Domain.Customers.Users;
using Shop.Domain.Customers.Wallets;
using Test.Application.Customers.Wallets.Support;

namespace Test.Application.Customers.Wallets.RequestDeposit
{
    public class RequestWalletDepositCommandPipelineTests
    {
        [Theory]
        [MemberData(nameof(RequestWalletDepositCommandValidatorTests.ValidCommands),
            MemberType = typeof(RequestWalletDepositCommandValidatorTests))]
        public async Task Send_WhenValid_CreatesPendingDeposit(RequestWalletDepositCommand command)
        {
            //Arrange
            var context = new WalletCommandTestContext();
            var user = User.Register("wallet@example.test", "hash",
                Substitute.For<Shop.Domain.Customers.Users.Services.IUserDomainService>());
            context.Users.GetAsync(command.UserId, Arg.Any<CancellationToken>()).Returns(user);
            WalletAccount? added = null;
            context.Wallets.AddAsync(Arg.Do<WalletAccount>(account => added = account), Arg.Any<CancellationToken>())
                .Returns(Task.CompletedTask);
            using var provider = context.Provider();
            using var scope = provider.CreateScope();
            using var source = new CancellationTokenSource();
            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>().Send(command, source.Token);
            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            added.Should().NotBeNull();
            var saved = added ?? throw new InvalidOperationException("Account was not added.");
            saved.Balance.Should().Be(0);
            saved.Entries.Should().ContainSingle().Which.IsFinally.Should().BeFalse();
            saved.Entries[0].TransactionId.ToString().Should().Be(result.Message);
            await context.Wallets.Received(1).Save(source.Token);
        }

        [Theory]
        [MemberData(nameof(RequestWalletDepositCommandValidatorTests.InvalidCommands),
            MemberType = typeof(RequestWalletDepositCommandValidatorTests))]
        public async Task Send_WhenInvalid_RejectsBeforeRepositories(RequestWalletDepositCommand command,
            string property)
        {
            //Arrange
            var context = new WalletCommandTestContext();
            using var provider = context.Provider();
            using var scope = provider.CreateScope();
            //Acct
            Func<Task> action = () => scope.ServiceProvider.GetRequiredService<IMediator>().Send(command);
            //Assert
            var error = await action.Should().ThrowExactlyAsync<InvalidCommandException>();
            error.Which.Errors.Should().Contain(failure => failure.PropertyName == property);
            context.Users.ReceivedCalls().Should().BeEmpty();
            context.Wallets.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public async Task Send_WhenUserMissing_ReturnsNotFound()
        {
            //Arrange
            var context = new WalletCommandTestContext();
            context.Users.GetAsync(42, Arg.Any<CancellationToken>()).Returns((User?)null);
            using var provider = context.Provider();
            using var scope = provider.CreateScope();
            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>()
                .Send(new WalletCommandInput().Build());
            //Assert
            result.Status.Should().Be(OperationResultStatus.NotFound);
            context.Wallets.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public async Task Send_WhenAccountExists_PreservesBalanceAndAddsPendingEntry()
        {
            //Arrange
            var context = new WalletCommandTestContext();
            var account = context.ExistingAccount();
            var version = account.Version;
            using var provider = context.Provider();
            using var scope = provider.CreateScope();
            using var source = new CancellationTokenSource();
            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>()
                .Send(new WalletCommandInput { Price = 9999999999999999.99m }.Build(), source.Token);
            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            account.Balance.Should().Be(20000m);
            account.Version.Should().Be(version + 1);
            account.Entries.Should().HaveCount(2);
            account.Entries.Last().IsFinally.Should().BeFalse();
            account.Entries.Last().TransactionId.ToString().Should().Be(result.Message);
            await context.Wallets.Received(1).GetByUser(42, source.Token);
            await context.Wallets.Received(1).Save(source.Token);
            await context.Wallets.DidNotReceive().AddAsync(Arg.Any<WalletAccount>(), Arg.Any<CancellationToken>());
        }
    }
}