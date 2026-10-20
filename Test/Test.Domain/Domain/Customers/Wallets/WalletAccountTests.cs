using Common.Domain;
using Common.Domain.Exceptions;
using FluentAssertions;
using Shop.Domain.Customers.Wallets;
using Shop.Domain.Customers.Wallets.Enums;
using Shop.Domain.Customers.Wallets.Exceptions;
using Test.Domain.Domain.Customers.Wallets.Builder;

namespace Test.Domain.Domain.Customers.Wallets
{
    public class WalletAccountTests
    {
        private static readonly DateTime Now = new(2026, 10, 20, 12, 0, 0, DateTimeKind.Utc);
        private const decimal MaximumAmount = 9999999999999999.99m;

        [Theory]
        [InlineData(1)]
        [InlineData(long.MaxValue)]
        public void Constructor_ShouldCreateEmptyWallet_ForPositiveUserId(long userId)
        {
            //Arrange
            var builder = new WalletAccountBuilder().SetUserId(userId);

            //Acct
            var wallet = builder.Build();

            //Assert
            wallet.UserId.Should().Be(userId);
            wallet.Id.Should().Be(0);
            wallet.Balance.Should().Be(0);
            wallet.Version.Should().Be(0);
            wallet.Entries.Should().BeEmpty();
            WalletAccount.MinimumDeposit.Should().Be(10000m);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(long.MinValue)]
        public void Constructor_ShouldRejectNonPositiveUserId(long userId)
        {
            //Arrange
            var builder = new WalletAccountBuilder().SetUserId(userId);

            //Acct
            Action act = () => builder.Build();

            //Assert
            act.Should().ThrowExactly<InvalidDomainException>();
        }

        public static IEnumerable<object[]> DepositAmounts()
        {
            yield return new object[] { 10000m };
            yield return new object[] { 10000.01m };
            yield return new object[] { MaximumAmount };
        }

        [Theory]
        [MemberData(nameof(DepositAmounts))]
        public void RequestDeposit_ShouldCreatePendingEntry_WithoutCreditingBalance(decimal amount)
        {
            //Arrange
            var wallet = StoredWallet();

            //Acct
            var id = wallet.RequestDeposit(amount, "  Deposit  ");

            //Assert
            id.Should().NotBeEmpty();
            var entry = wallet.Entries.Single();
            entry.TransactionId.Should().Be(id);
            entry.WalletAccountId.Should().Be(wallet.Id);
            entry.Price.Should().Be(amount);
            entry.Description.Should().Be("Deposit");
            entry.WalletType.Should().Be(WalletType.Deposit);
            entry.IsFinally.Should().BeFalse();
            entry.FinallyDate.Should().BeNull();
            entry.Reference.Should().BeNull();
            wallet.Balance.Should().Be(0);
            wallet.Version.Should().Be(1);
        }

        public static IEnumerable<object[]> InvalidDepositAmounts()
        {
            foreach (var amount in new[] { -1m, 0m, 9999.99m, 10000.001m, MaximumAmount + 0.01m })
                yield return new object[] { amount };
        }

        [Theory]
        [MemberData(nameof(InvalidDepositAmounts))]
        public void RequestDeposit_ShouldRejectInvalidAmount_WithoutChangingState(decimal amount)
        {
            //Arrange
            var wallet = FundedWallet();
            var before = State(wallet);

            //Acct
            Action act = () => wallet.RequestDeposit(amount, "Deposit");

            //Assert
            act.Should().ThrowExactly<InvalidDomainException>();
            State(wallet).Should().BeEquivalentTo(before);
        }

        [Theory]
        [InlineData(false, 1)]
        [InlineData(false, 500)]
        [InlineData(true, 1)]
        [InlineData(true, 500)]
        public void NewEntries_ShouldAcceptTrimmedDescriptionBoundaries(bool withdraw, int length)
        {
            //Arrange
            var wallet = FundedWallet();
            var description = new string('d', length);
            var version = wallet.Version;

            //Acct
            if (withdraw) wallet.Withdraw(1m, "withdraw", $"  {description}  ", Now);
            else wallet.RequestDeposit(10000m, $"  {description}  ");

            //Assert
            wallet.Entries.Last().Description.Should().Be(description);
            wallet.Version.Should().Be(version + 1);
        }

        public static IEnumerable<object?[]> InvalidEntryTexts()
        {
            foreach (var operation in new[]
                         { "DepositDescription", "WithdrawDescription", "ConfirmReference", "WithdrawReference" })
            foreach (var value in new[]
                     {
                         null, "", " \t\r\n ",
                         new string('x', operation.EndsWith("Description", StringComparison.Ordinal) ? 501 : 151)
                     })
                yield return new object?[] { operation, value };
        }

        [Theory]
        [MemberData(nameof(InvalidEntryTexts))]
        public void Entries_ShouldRejectInvalidText_WithoutChangingState(string operation, string? text)
        {
            //Arrange
            var wallet = FundedWallet();
            var pending = wallet.RequestDeposit(10000m, "Pending");
            var before = State(wallet);

            //Acct
            // Null deliberately exercises runtime domain guards.
            Action act = operation switch
            {
                "DepositDescription" => () => wallet.RequestDeposit(10000m, text!),
                "WithdrawDescription" => () => wallet.Withdraw(1m, "withdraw", text!, Now),
                "ConfirmReference" => () => wallet.ConfirmDeposit(pending, text!, Now),
                _ => () => wallet.Withdraw(1m, text!, "Withdrawal", Now)
            };

            //Assert
            act.Should().ThrowExactly<InvalidDomainException>();
            State(wallet).Should().BeEquivalentTo(before);
        }

        [Fact]
        public void RequestDeposit_ShouldCreateDistinctTransactions_ForRepeatedEqualRequests()
        {
            //Arrange
            var wallet = StoredWallet();

            //Acct
            var first = wallet.RequestDeposit(10000m, "Deposit");
            var second = wallet.RequestDeposit(10000m, "Deposit");

            //Assert
            second.Should().NotBe(first);
            wallet.Entries.Should().HaveCount(2);
            wallet.Entries.Should().OnlyContain(x => !x.IsFinally);
            wallet.Balance.Should().Be(0);
            wallet.Version.Should().Be(2);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(150)]
        public void ConfirmDeposit_ShouldCreditOnlySelectedTransaction_AndPreserveItsIdentity(int referenceLength)
        {
            //Arrange
            var wallet = StoredWallet();
            var id = wallet.RequestDeposit(10000.25m, "Selected");
            wallet.RequestDeposit(20000m, "Other pending");
            var entry = wallet.Entries.First();
            var version = wallet.Version;
            var reference = new string('r', referenceLength);

            //Acct
            wallet.ConfirmDeposit(id, $"  {reference}  ", Now);

            //Assert
            wallet.Balance.Should().Be(10000.25m);
            wallet.Version.Should().Be(version + 1);
            wallet.Entries.First().Should().BeSameAs(entry);
            entry.TransactionId.Should().Be(id);
            entry.IsFinally.Should().BeTrue();
            entry.FinallyDate.Should().Be(Now);
            entry.Reference.Should().Be(reference);
            wallet.Entries.Last().IsFinally.Should().BeFalse();
            wallet.Entries.Should().HaveCount(2);
        }

        [Fact]
        public void ConfirmDeposit_ShouldIgnoreReplayWithSameNormalizedReference()
        {
            //Arrange
            var wallet = FundedWallet();
            var entry = wallet.Entries.Single();
            var before = State(wallet);

            //Acct
            wallet.ConfirmDeposit(entry.TransactionId, "  funding  ", Now.AddDays(1));

            //Assert
            State(wallet).Should().BeEquivalentTo(before);
        }

        [Fact]
        public void ConfirmDeposit_ShouldRejectDifferentReferenceForConfirmedTransaction()
        {
            //Arrange
            var wallet = FundedWallet();
            var before = State(wallet);

            //Acct
            Action act = () => wallet.ConfirmDeposit(wallet.Entries.Single().TransactionId, "different", Now);

            //Assert
            act.Should().ThrowExactly<WalletReferenceConflictDomainException>();
            State(wallet).Should().BeEquivalentTo(before);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void ConfirmDeposit_ShouldRejectMissingOrForeignTransaction(bool foreign)
        {
            //Arrange
            var wallet = FundedWallet();
            var other = StoredWallet();
            var id = foreign ? other.RequestDeposit(10000m, "Foreign") : Guid.Empty;
            var before = State(wallet);

            //Acct
            Action act = () => wallet.ConfirmDeposit(id, "new-reference", Now);

            //Assert
            act.Should().ThrowExactly<WalletTransactionNotFoundDomainException>();
            State(wallet).Should().BeEquivalentTo(before);
        }

        [Fact]
        public void ConfirmDeposit_ShouldRejectWithdrawalTransaction()
        {
            //Arrange
            var wallet = FundedWallet();
            wallet.Withdraw(1m, "withdrawal", "Purchase", Now);
            var id = wallet.Entries.Last().TransactionId;
            var before = State(wallet);

            //Acct
            Action act = () => wallet.ConfirmDeposit(id, "withdrawal", Now);

            //Assert
            act.Should().ThrowExactly<InvalidDomainException>();
            State(wallet).Should().BeEquivalentTo(before);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void ConfirmDeposit_ShouldRejectReferenceUsedByAnotherEntry(bool withdrawalReference)
        {
            //Arrange
            var wallet = FundedWallet();
            if (withdrawalReference) wallet.Withdraw(1m, "used-reference", "Purchase", Now);
            var pending = wallet.RequestDeposit(10000m, "Pending");
            var before = State(wallet);

            //Acct
            Action act = () => wallet.ConfirmDeposit(pending, withdrawalReference ? "used-reference" : "funding", Now);

            //Assert
            act.Should().ThrowExactly<WalletReferenceConflictDomainException>();
            State(wallet).Should().BeEquivalentTo(before);
        }

        [Fact]
        public void ConfirmDeposit_ShouldRejectBalanceBeyondStorageLimit_WithoutConfirmingEntry()
        {
            //Arrange
            var wallet = FundedWallet(MaximumAmount);
            var id = wallet.RequestDeposit(10000m, "Would exceed balance limit");
            var before = State(wallet);

            //Acct
            Action act = () => wallet.ConfirmDeposit(id, "overflow", Now);

            //Assert
            act.Should().ThrowExactly<InvalidDomainException>();
            State(wallet).Should().BeEquivalentTo(before);
        }

        public static IEnumerable<object[]> WithdrawalAmounts()
        {
            yield return new object[] { 0.01m };
            yield return new object[] { 123.45m };
            yield return new object[] { 10000m };
        }

        [Theory]
        [MemberData(nameof(WithdrawalAmounts))]
        public void Withdraw_ShouldDebitExactAmount_AndCreateConfirmedEntry(decimal amount)
        {
            //Arrange
            var wallet = FundedWallet();
            var version = wallet.Version;

            //Acct
            wallet.Withdraw(amount, "  purchase  ", "  Purchase  ", Now);

            //Assert
            wallet.Balance.Should().Be(10000m - amount);
            wallet.Version.Should().Be(version + 1);
            var entry = wallet.Entries.Last();
            entry.TransactionId.Should().NotBeEmpty();
            entry.TransactionId.Should().NotBe(wallet.Entries.First().TransactionId);
            entry.WalletAccountId.Should().Be(wallet.Id);
            entry.WalletType.Should().Be(WalletType.Withdrawal);
            entry.Price.Should().Be(amount);
            entry.Description.Should().Be("Purchase");
            entry.Reference.Should().Be("purchase");
            entry.IsFinally.Should().BeTrue();
            entry.FinallyDate.Should().Be(Now);
            wallet.Entries.Should().HaveCount(2);
        }

        [Fact]
        public void Withdraw_ShouldAcceptMaximumAmountAndReferenceLength()
        {
            //Arrange
            var wallet = FundedWallet(MaximumAmount);
            var reference = new string('r', 150);

            //Acct
            wallet.Withdraw(MaximumAmount, $"  {reference}  ", "Purchase", Now);

            //Assert
            wallet.Balance.Should().Be(0);
            wallet.Entries.Last().Reference.Should().Be(reference);
        }

        public static IEnumerable<object[]> InvalidWithdrawalAmounts()
        {
            foreach (var amount in new[] { -1m, 0m, 0.001m, MaximumAmount + 0.01m })
                yield return new object[] { amount };
        }

        [Theory]
        [MemberData(nameof(InvalidWithdrawalAmounts))]
        public void Withdraw_ShouldRejectInvalidAmount_WithoutChangingState(decimal amount)
        {
            //Arrange
            var wallet = FundedWallet();
            var before = State(wallet);

            //Acct
            Action act = () => wallet.Withdraw(amount, "withdraw", "Purchase", Now);

            //Assert
            act.Should().ThrowExactly<InvalidDomainException>();
            State(wallet).Should().BeEquivalentTo(before);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void Withdraw_ShouldRejectInsufficientConfirmedBalance(bool onlyPendingDeposit)
        {
            //Arrange
            var wallet = onlyPendingDeposit ? StoredWallet() : FundedWallet();
            if (onlyPendingDeposit) wallet.RequestDeposit(20000m, "Unconfirmed");
            var before = State(wallet);

            //Acct
            Action act = () => wallet.Withdraw(10000.01m, "purchase", "Purchase", Now);

            //Assert
            act.Should().ThrowExactly<InsufficientWalletBalanceDomainException>();
            State(wallet).Should().BeEquivalentTo(before);
        }

        [Fact]
        public void Withdraw_ShouldIgnoreReplay_EvenAfterBalanceIsExhausted()
        {
            //Arrange
            var wallet = FundedWallet();
            wallet.Withdraw(10000m, "purchase", "Original description", Now);
            var before = State(wallet);

            //Acct
            wallet.Withdraw(10000m, "  purchase  ", "Different description", Now.AddDays(1));

            //Assert
            State(wallet).Should().BeEquivalentTo(before);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void Withdraw_ShouldRejectConflictingReference(bool depositReference)
        {
            //Arrange
            var wallet = FundedWallet();
            if (!depositReference) wallet.Withdraw(100m, "purchase", "Purchase", Now);
            var before = State(wallet);

            //Acct
            Action act = () => wallet.Withdraw(200m, depositReference ? "funding" : "purchase", "Purchase", Now);

            //Assert
            act.Should().ThrowExactly<WalletReferenceConflictDomainException>();
            State(wallet).Should().BeEquivalentTo(before);
        }

        [Fact]
        public void Transactions_ShouldMaintainBalanceAndVersion_AcrossMultipleDepositsAndWithdrawal()
        {
            //Arrange
            var wallet = StoredWallet();
            var first = wallet.RequestDeposit(10000m, "First");
            var second = wallet.RequestDeposit(20000.25m, "Second");

            //Acct
            wallet.ConfirmDeposit(second, "second", Now);
            wallet.ConfirmDeposit(first, "first", Now.AddMinutes(1));
            wallet.Withdraw(123.45m, "purchase", "Purchase", Now.AddMinutes(2));

            //Assert
            wallet.Balance.Should().Be(29876.80m);
            wallet.Version.Should().Be(5);
            wallet.Entries.Should().HaveCount(3);
            wallet.Entries.Should().OnlyContain(x => x.IsFinally);
        }

        [Fact]
        public void Entries_ShouldRejectExternalMutation_AndExposeNewRootEntries()
        {
            //Arrange
            var wallet = StoredWallet();
            var entries = wallet.Entries;

            //Acct
            wallet.RequestDeposit(10000m, "Pending");
            Action clear = () => ((IList<WalletEntry>)entries).Clear();

            //Assert
            entries.Should().ContainSingle();
            clear.Should().ThrowExactly<NotSupportedException>();
            wallet.Version.Should().Be(1);
        }

        [Fact]
        public void RequestDeposit_ShouldSupportUnsavedWalletOwnerIdentity()
        {
            //Arrange
            var wallet = new WalletAccountBuilder().Build();

            //Acct
            wallet.RequestDeposit(10000m, "Pending");

            //Assert
            wallet.Entries.Single().WalletAccountId.Should().Be(0);
        }

        private static WalletAccount StoredWallet()
        {
            var wallet = new WalletAccountBuilder().SetUserId(73).Build();
            var property = typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id));
            Assert.NotNull(property);
            property.SetValue(wallet, 42L);
            return wallet;
        }

        private static WalletAccount FundedWallet(decimal amount = 10000m)
        {
            var wallet = StoredWallet();
            var id = wallet.RequestDeposit(amount, "Funding");
            wallet.ConfirmDeposit(id, "funding", Now);
            return wallet;
        }

        private static object State(WalletAccount wallet) => new
        {
            wallet.Id, wallet.UserId, wallet.CreatedAt, wallet.Balance, wallet.Version,
            Entries = wallet.Entries.Select(x => new
            {
                x.TransactionId, x.WalletAccountId, x.Price, x.Description,
                x.WalletType, x.IsFinally, x.FinallyDate, x.Reference
            }).ToArray()
        };
    }
}