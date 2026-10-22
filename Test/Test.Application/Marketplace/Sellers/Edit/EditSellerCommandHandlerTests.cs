using Common.Application;
using Common.Domain.Exceptions;
using FluentAssertions;
using NSubstitute;
using Shop.Application.Marketplace.Sellers.Edit;
using Shop.Domain.Marketplace.Sellers;
using Shop.Domain.Marketplace.Sellers.Enums;
using Test.Application.Marketplace.Sellers.Support;

namespace Test.Application.Marketplace.Sellers.Edit
{
    public class EditSellerCommandHandlerTests
    {
        [Theory]
        [MemberData(nameof(EditSellerCommandValidatorTests.ValidCommands),
            MemberType = typeof(EditSellerCommandValidatorTests))]
        public async Task Handle_WhenValid_SavesExpectedStateAndVersion(EditSellerCommand command)
        {
            //Arrange
            var context = new SellerCommandTestContext();
            var seller = context.ExistingSeller(command.SellerId, command.SellerStatus);
            var version = seller.Version;
            var before = DateTime.UtcNow;
            using var source = new CancellationTokenSource();

            //Acct
            var result = await context.EditHandler().Handle(command, source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            var saved = seller ?? throw new InvalidOperationException("Seller not saved.");
            saved.ShopName.Should().Be(command.ShopName.Trim());
            saved.NationalCode.Should().Be(command.NationalCode);
            saved.UserId.Should().Be(command.UserId);
            saved.SellerStatus.Should().Be(command.SellerStatus);
            saved.Version.Should().Be(version + 1);
            saved.UpdatedAt.Should().BeOnOrAfter(before).And.BeOnOrBefore(DateTime.UtcNow);
            saved.Id.Should().Be(command.SellerId);
            await context.Sellers.Received(1).GetTracking(command.SellerId, source.Token);
            context.Sellers.DidNotReceive().Add(Arg.Any<Seller>());
            if (command.NationalCode != "1234567891")
                context.Domain.Received(1).NationalCodeIsExist(command.NationalCode);
            else context.Domain.DidNotReceive().NationalCodeIsExist(Arg.Any<string>());
            await context.Sellers.Received(1).Save(source.Token);
        }

        public static IEnumerable<object[]> DomainInvalidCommands() => EditSellerCommandValidatorTests.InvalidCommands()
            .Where(row => (string)row[1] is "ShopName" or "NationalCode");

        [Theory]
        [MemberData(nameof(DomainInvalidCommands))]
        public async Task Handle_WhenDomainRejects_DoesNotSaveOrMutate(EditSellerCommand command, string property)
        {
            //Arrange
            var context = new SellerCommandTestContext();
            var seller = context.ExistingSeller();

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(command, default);

            //Assert
            await action.Should().ThrowAsync<InvalidDomainException>("{0} is invalid", property);
            seller.ShopName.Should().Be("Original");
            seller.NationalCode.Should().Be("1234567891");
            seller.SellerStatus.Should().Be(SellerStatus.Now);
            seller.Version.Should().Be(0);
            seller.UpdatedAt.Should().Be(default);
            context.Sellers.DidNotReceive().Add(Arg.Any<Seller>());
            await context.Sellers.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenInitiallyCanceled_DoesNotCallDependencies()
        {
            //Arrange
            var context = new SellerCommandTestContext();
            using var source = new CancellationTokenSource();
            source.Cancel();

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(new SellerCommandInput().Edit(), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            context.Sellers.ReceivedCalls().Should().BeEmpty();
            context.Domain.ReceivedCalls().Should().BeEmpty();
        }

        [Theory]
        [InlineData("read")]
        [InlineData("domain")]
        [InlineData("save")]
        public async Task Handle_WhenDependencyFails_PropagatesOriginalException(string stage)
        {
            //Arrange
            var context = new SellerCommandTestContext();
            var seller = context.ExistingSeller();
            var failure = new InvalidOperationException("Dependency failure");
            if (stage == "read")
                context.Sellers.GetTracking(42, Arg.Any<CancellationToken>())
                    .Returns(Task.FromException<Seller?>(failure));
            if (stage == "domain") context.Domain.NationalCodeIsExist("9876543210").Returns(_ => throw failure);
            if (stage == "save")
                context.Sellers.Save(Arg.Any<CancellationToken>()).Returns(Task.FromException<long>(failure));

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(new SellerCommandInput().Edit(), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<InvalidOperationException>();
            error.Which.Should().BeSameAs(failure);
            if (stage != "save") await context.Sellers.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenSellerMissing_ReturnsNotFoundWithoutSaving()
        {
            //Arrange
            var context = new SellerCommandTestContext();

            //Acct
            var result = await context.EditHandler().Handle(new SellerCommandInput().Edit(), default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.NotFound);
            context.Domain.ReceivedCalls().Should().BeEmpty();
            await context.Sellers.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task Handle_WhenCanceledDuringRead_DoesNotMutateOrSave(bool found)
        {
            //Arrange
            var context = new SellerCommandTestContext();
            var seller = context.ExistingSeller();
            using var source = new CancellationTokenSource();
            context.Sellers.GetTracking(42, source.Token).Returns(_ =>
            {
                source.Cancel();
                return Task.FromResult<Seller?>(found ? seller : null);
            });

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(new SellerCommandInput().Edit(), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            seller.ShopName.Should().Be("Original");
            seller.Version.Should().Be(0);
            seller.UpdatedAt.Should().Be(default);
            seller.SellerStatus.Should().Be(SellerStatus.Now);
            context.Domain.ReceivedCalls().Should().BeEmpty();
            await context.Sellers.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenNotOwner_ReturnsNotFoundAndPreservesSeller()
        {
            //Arrange
            var context = new SellerCommandTestContext();
            var seller = context.ExistingSeller();

            //Acct
            var result = await context.EditHandler().Handle(new SellerCommandInput { UserId = 8 }.Edit(), default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.NotFound);
            seller.UserId.Should().Be(7);
            seller.ShopName.Should().Be("Original");
            seller.Version.Should().Be(0);
            context.Domain.ReceivedCalls().Should().BeEmpty();
            await context.Sellers.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Theory]
        [InlineData(SellerStatus.Accepted)]
        [InlineData(SellerStatus.InActive)]
        [InlineData(SellerStatus.Rejected)]
        public async Task Handle_WhenStatusChangeRequested_RejectsWithoutEditingProfile(SellerStatus requested)
        {
            //Arrange
            var context = new SellerCommandTestContext();
            var seller = context.ExistingSeller();

            //Acct
            var result = await context.EditHandler()
                .Handle(new SellerCommandInput { Status = requested }.Edit(), default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Error);
            seller.ShopName.Should().Be("Original");
            seller.NationalCode.Should().Be("1234567891");
            seller.SellerStatus.Should().Be(SellerStatus.Now);
            seller.Version.Should().Be(0);
            context.Domain.ReceivedCalls().Should().BeEmpty();
            await context.Sellers.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenNationalCodeDuplicate_PreservesEntireProfile()
        {
            //Arrange
            var context = new SellerCommandTestContext();
            var seller = context.ExistingSeller();
            context.Domain.NationalCodeIsExist("9876543210").Returns(true);

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(new SellerCommandInput().Edit(), default);

            //Assert
            await action.Should().ThrowAsync<InvalidDomainException>();
            seller.ShopName.Should().Be("Original");
            seller.NationalCode.Should().Be("1234567891");
            seller.Version.Should().Be(0);
            seller.UpdatedAt.Should().Be(default);
            await context.Sellers.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenKeepingOwnNationalCode_DoesNotCheckDuplicateCode()
        {
            //Arrange
            var context = new SellerCommandTestContext();
            var seller = context.ExistingSeller();
            context.Domain.NationalCodeIsExist("1234567891").Returns(true);

            //Acct
            var result = await context.EditHandler()
                .Handle(new SellerCommandInput { NationalCode = "1234567891" }.Edit(), default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            seller.NationalCode.Should().Be("1234567891");
            context.Domain.DidNotReceive().NationalCodeIsExist(Arg.Any<string>());
        }
    }
}