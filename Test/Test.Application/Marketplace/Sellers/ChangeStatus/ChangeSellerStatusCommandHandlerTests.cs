using Common.Application;
using Common.Domain.Exceptions;
using FluentAssertions;
using NSubstitute;
using Shop.Application.Marketplace.Sellers.ChangeStatus;
using Shop.Domain.Marketplace.Sellers;
using Shop.Domain.Marketplace.Sellers.Enums;
using Test.Application.Marketplace.Sellers.Support;

namespace Test.Application.Marketplace.Sellers.ChangeStatus
{
    public class ChangeSellerStatusCommandHandlerTests
    {
        [Theory]
        [MemberData(nameof(ChangeSellerStatusCommandValidatorTests.ValidCommands),
            MemberType = typeof(ChangeSellerStatusCommandValidatorTests))]
        public async Task Handle_WhenValid_SavesExpectedStateAndVersion(ChangeSellerStatusCommand command)
        {
            //Arrange
            var context = new SellerCommandTestContext();
            var seller = context.ExistingSeller(command.SellerId);
            var version = seller.Version;
            var before = DateTime.UtcNow;
            using var source = new CancellationTokenSource();

            //Acct
            var result = await context.ChangeStatusHandler().Handle(command, source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            var saved = seller ?? throw new InvalidOperationException("Seller not saved.");
            saved.ShopName.Should().Be("Original");
            saved.NationalCode.Should().Be("1234567891");
            saved.UserId.Should().Be(7);
            saved.SellerStatus.Should().Be(command.Status);
            saved.Version.Should().Be(version + 1);
            saved.UpdatedAt.Should().BeOnOrAfter(before).And.BeOnOrBefore(DateTime.UtcNow);
            saved.Id.Should().Be(command.SellerId);
            await context.Sellers.Received(1).GetTracking(command.SellerId, source.Token);
            context.Sellers.DidNotReceive().Add(Arg.Any<Seller>());
            context.Domain.ReceivedCalls().Should().BeEmpty();
            await context.Sellers.Received(1).Save(source.Token);
        }

        public static IEnumerable<object[]> DomainInvalidCommands() => ChangeSellerStatusCommandValidatorTests
            .InvalidCommands().Where(row => (string)row[1] == "Status");

        [Theory]
        [MemberData(nameof(DomainInvalidCommands))]
        public async Task Handle_WhenDomainRejects_DoesNotSaveOrMutate(ChangeSellerStatusCommand command,
            string property)
        {
            //Arrange
            var context = new SellerCommandTestContext();
            var seller = context.ExistingSeller();

            //Acct
            Func<Task> action = () => context.ChangeStatusHandler().Handle(command, default);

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
            Func<Task> action = () =>
                context.ChangeStatusHandler().Handle(new SellerCommandInput().ChangeStatus(), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            context.Sellers.ReceivedCalls().Should().BeEmpty();
            context.Domain.ReceivedCalls().Should().BeEmpty();
        }

        [Theory]
        [InlineData("read")]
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
            if (stage == "save")
                context.Sellers.Save(Arg.Any<CancellationToken>()).Returns(Task.FromException<long>(failure));

            //Acct
            Func<Task> action = () =>
                context.ChangeStatusHandler().Handle(new SellerCommandInput().ChangeStatus(), default);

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
            var result = await context.ChangeStatusHandler().Handle(new SellerCommandInput().ChangeStatus(), default);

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
            Func<Task> action = () =>
                context.ChangeStatusHandler().Handle(new SellerCommandInput().ChangeStatus(), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            seller.ShopName.Should().Be("Original");
            seller.Version.Should().Be(0);
            seller.UpdatedAt.Should().Be(default);
            seller.SellerStatus.Should().Be(SellerStatus.Now);
            context.Domain.ReceivedCalls().Should().BeEmpty();
            await context.Sellers.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Theory]
        [InlineData(SellerStatus.Now)]
        [InlineData(SellerStatus.Accepted)]
        [InlineData(SellerStatus.InActive)]
        [InlineData(SellerStatus.Rejected)]
        public async Task Handle_WhenSameStatusRequested_StillSavesAndIncrementsVersion(SellerStatus value)
        {
            //Arrange
            var context = new SellerCommandTestContext();
            var seller = context.ExistingSeller(status: value);
            var version = seller.Version;

            //Acct
            var result = await context.ChangeStatusHandler().Handle(new ChangeSellerStatusCommand(42, value), default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            seller.SellerStatus.Should().Be(value);
            seller.Version.Should().Be(version + 1);
            await context.Sellers.Received(1).Save(default);
        }
    }
}