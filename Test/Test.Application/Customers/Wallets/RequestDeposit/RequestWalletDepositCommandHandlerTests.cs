using Common.Application;
using Common.Domain.Exceptions;
using FluentAssertions;
using NSubstitute;
using Shop.Application.Customers.Wallets.RequestDeposit;
using Shop.Domain.Customers.Users;
using Shop.Domain.Customers.Wallets;
using Shop.Domain.Customers.Wallets.Enums;
using Test.Application.Customers.Wallets.Support;

namespace Test.Application.Customers.Wallets.RequestDeposit
{
    public class RequestWalletDepositCommandHandlerTests
    {
        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task Handle_WhenValid_ReturnsTransactionIdAndSavesPendingDeposit(bool existing)
        {
            //Arrange
            var context = new WalletCommandTestContext();
            WalletAccount? account = existing ? context.ExistingAccount() : null;
            var previousEntries = account?.Entries.ToArray() ?? Array.Empty<WalletEntry>();
            var version = account?.Version ?? 0;
            var balance = account?.Balance ?? 0;
            var command = new WalletCommandInput { Description = "  New deposit  " }.Build();
            context.Wallets.AddAsync(Arg.Do<WalletAccount>(added => account = added), Arg.Any<CancellationToken>())
                .Returns(Task.CompletedTask);
            context.Wallets.Save(Arg.Any<CancellationToken>()).Returns(_ =>
            {
                account.Should().NotBeNull();
                var pending = account ?? throw new InvalidOperationException("Account was not added.");
                pending.Entries.Should().HaveCount(previousEntries.Length + 1);
                return Task.FromResult(1L);
            });
            using var source = new CancellationTokenSource();
            //Acct
            var result = await context.Handler().Handle(command, source.Token);
            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            var saved = account ?? throw new InvalidOperationException("Account was not saved.");
            saved.UserId.Should().Be(42);
            saved.Balance.Should().Be(balance);
            saved.Version.Should().Be(version + 1);
            saved.Entries.Take(previousEntries.Length).Should().Equal(previousEntries);
            var entry = saved.Entries.Last();
            entry.TransactionId.Should().NotBeEmpty();
            result.Message.Should().Be(entry.TransactionId.ToString());
            entry.Price.Should().Be(command.Price);
            entry.Description.Should().Be("New deposit");
            entry.WalletAccountId.Should().Be(saved.Id);
            entry.WalletType.Should().Be(WalletType.Deposit);
            entry.IsFinally.Should().BeFalse();
            entry.Reference.Should().BeNull();
            entry.FinallyDate.Should().BeNull();
            await context.Users.Received(1).GetAsync(42, source.Token);
            await context.Wallets.Received(1).GetByUser(42, source.Token);
            await context.Wallets.Received(existing ? 0 : 1).AddAsync(saved, source.Token);
            await context.Wallets.Received(1).Save(source.Token);
        }

        [Fact]
        public async Task Handle_WhenUserMissing_DoesNotReadOrSaveWallet()
        {
            //Arrange
            var context = new WalletCommandTestContext();
            context.Users.GetAsync(42, Arg.Any<CancellationToken>()).Returns((User?)null);
            //Acct
            var result = await context.Handler().Handle(new WalletCommandInput().Build(), default);
            //Assert
            result.Status.Should().Be(OperationResultStatus.NotFound);
            context.Wallets.ReceivedCalls().Should().BeEmpty();
        }

        [Theory]
        [InlineData(true, WalletType.Deposit)]
        [InlineData(false, WalletType.Withdrawal)]
        [InlineData(false, (WalletType)(-1))]
        public async Task Handle_WhenConfirmationOrWithdrawalRequested_RejectsBeforeReading(bool final, WalletType type)
        {
            //Arrange
            var context = new WalletCommandTestContext();
            var command = new WalletCommandInput { IsFinally = final, WalletType = type }.Build();
            //Acct
            var result = await context.Handler().Handle(command, default);
            //Assert
            result.Status.Should().Be(OperationResultStatus.Error);
            context.Users.ReceivedCalls().Should().BeEmpty();
            context.Wallets.ReceivedCalls().Should().BeEmpty();
        }

        public static IEnumerable<object[]> DomainInvalidCommands()
        {
            foreach (var row in RequestWalletDepositCommandValidatorTests.InvalidCommands())
                if ((string)row[1] is "Price" or "Description")
                    yield return row;
        }

        [Theory]
        [MemberData(nameof(DomainInvalidCommands))]
        public async Task Handle_WhenDomainRejects_PreservesAccountAndDoesNotSave(RequestWalletDepositCommand command,
            string property)
        {
            //Arrange
            var context = new WalletCommandTestContext();
            var account = context.ExistingAccount();
            var entries = account.Entries.ToArray();
            var version = account.Version;
            var balance = account.Balance;
            //Acct
            Func<Task> action = () => context.Handler().Handle(command, default);
            //Assert
            await action.Should().ThrowAsync<InvalidDomainException>("{0} is invalid", property);
            account.Entries.Should().Equal(entries);
            account.Version.Should().Be(version);
            account.Balance.Should().Be(balance);
            await context.Wallets.DidNotReceive().AddAsync(Arg.Any<WalletAccount>(), Arg.Any<CancellationToken>());
            await context.Wallets.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenCanceledInitially_DoesNotCallRepositories()
        {
            //Arrange
            var context = new WalletCommandTestContext();
            using var source = new CancellationTokenSource();
            source.Cancel();
            //Acct
            Func<Task> action = () => context.Handler().Handle(new WalletCommandInput().Build(), source.Token);
            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            context.Users.ReceivedCalls().Should().BeEmpty();
            context.Wallets.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public async Task Handle_WhenCanceledDuringUserRead_DoesNotReadWallet()
        {
            //Arrange
            var context = new WalletCommandTestContext();
            using var source = new CancellationTokenSource();
            context.Users.GetAsync(42, source.Token).Returns(_ =>
            {
                source.Cancel();
                return Task.FromResult<User?>(null);
            });
            //Acct
            Func<Task> action = () => context.Handler().Handle(new WalletCommandInput().Build(), source.Token);
            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            context.Wallets.ReceivedCalls().Should().BeEmpty();
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task Handle_WhenCanceledDuringWalletRead_DoesNotMutateOrSave(bool existing)
        {
            //Arrange
            var context = new WalletCommandTestContext();
            var account = existing ? context.ExistingAccount() : null;
            var version = account?.Version;
            using var source = new CancellationTokenSource();
            context.Wallets.GetByUser(42, source.Token).Returns(_ =>
            {
                source.Cancel();
                return Task.FromResult(account);
            });
            //Acct
            Func<Task> action = () => context.Handler().Handle(new WalletCommandInput().Build(), source.Token);
            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            account?.Version.Should().Be(version);
            await context.Wallets.DidNotReceive().AddAsync(Arg.Any<WalletAccount>(), Arg.Any<CancellationToken>());
            await context.Wallets.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenCanceledDuringAdd_DoesNotSave()
        {
            //Arrange
            var context = new WalletCommandTestContext();
            using var source = new CancellationTokenSource();
            context.Wallets.AddAsync(Arg.Any<WalletAccount>(), source.Token).Returns(_ =>
            {
                source.Cancel();
                return Task.CompletedTask;
            });
            //Acct
            Func<Task> action = () => context.Handler().Handle(new WalletCommandInput().Build(), source.Token);
            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            await context.Wallets.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Theory]
        [InlineData("user")]
        [InlineData("wallet")]
        [InlineData("add")]
        [InlineData("save-new")]
        [InlineData("save-existing")]
        public async Task Handle_WhenRepositoryFails_PropagatesFailure(string stage)
        {
            //Arrange
            var context = new WalletCommandTestContext();
            if (stage == "save-existing") context.ExistingAccount();
            var failure = new InvalidOperationException("Persistence failure");
            if (stage == "user")
                context.Users.GetAsync(42, Arg.Any<CancellationToken>()).Returns(Task.FromException<User?>(failure));
            if (stage == "wallet")
                context.Wallets.GetByUser(42, Arg.Any<CancellationToken>())
                    .Returns(Task.FromException<WalletAccount?>(failure));
            if (stage == "add")
                context.Wallets.AddAsync(Arg.Any<WalletAccount>(), Arg.Any<CancellationToken>())
                    .Returns(Task.FromException(failure));
            if (stage.StartsWith("save", StringComparison.Ordinal))
                context.Wallets.Save(Arg.Any<CancellationToken>()).Returns(Task.FromException<long>(failure));
            //Acct
            Func<Task> action = () => context.Handler().Handle(new WalletCommandInput().Build(), default);
            //Assert
            var error = await action.Should().ThrowExactlyAsync<InvalidOperationException>();
            error.Which.Should().BeSameAs(failure);
            if (!stage.StartsWith("save", StringComparison.Ordinal))
                await context.Wallets.DidNotReceive().Save(Arg.Any<CancellationToken>());
            if (stage == "user") context.Wallets.ReceivedCalls().Should().BeEmpty();
            if (stage == "save-existing")
                await context.Wallets.DidNotReceive().AddAsync(Arg.Any<WalletAccount>(), Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenRequestedTwice_CreatesDistinctPendingTransactionsWithoutCreditingBalance()
        {
            //Arrange
            var context = new WalletCommandTestContext();
            var account = context.ExistingAccount();
            var version = account.Version;
            //Acct
            var first = await context.Handler().Handle(new WalletCommandInput().Build(), default);
            var second = await context.Handler().Handle(new WalletCommandInput().Build(), default);
            //Assert
            first.Message.Should().NotBe(second.Message);
            account.Entries.Should().HaveCount(3);
            account.Entries.Skip(1).Should().OnlyContain(entry => !entry.IsFinally && entry.Reference == null);
            account.Balance.Should().Be(20000m);
            account.Version.Should().Be(version + 2);
            await context.Wallets.Received(2).Save(default);
        }
    }
}