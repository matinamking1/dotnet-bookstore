using Common.Application;
using Common.Domain.Exceptions;
using FluentAssertions;
using NSubstitute;
using Shop.Domain.Sales.Orders;
using Shop.Domain.Sales.Orders.Enums;
using Test.Application.Sales.Orders.Support;

namespace Test.Application.Sales.Orders.Ship
{
    public class ShipOrderCommandHandlerTests
    {
        [Fact]
        public async Task Handle_WhenValid_AppliesBehaviorAndSavesWithRequestToken()
        {
            //Arrange
            var context = new OrderCommandTestContext();
            var order = context.ExistingOrder("paid");
            var version = order.Version;
            using var source = new CancellationTokenSource();

            //Acct
            var result = await context.ShipHandler().Handle(new OrderCommandInput().Ship(), source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            order.Version.Should().Be(version + 1);
            order.Status.Should().Be(OrderStatus.Shipping);
            order.Shipments.Single().TrackingCode.Should().Be("tracking-code");
            await context.Orders.Received(1).Save(source.Token);
            await context.Orders.DidNotReceive().AddAsync(Arg.Any<Order>(), Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenDependencyMissing_DoesNotSave()
        {
            //Arrange
            var context = new OrderCommandTestContext();
            using var source = new CancellationTokenSource();

            //Acct
            var result = await context.ShipHandler().Handle(new OrderCommandInput().Ship(), source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.NotFound);
            await context.Orders.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenCanceledInitially_DoesNotCallDependencies()
        {
            //Arrange
            var context = new OrderCommandTestContext();
            using var source = new CancellationTokenSource();
            source.Cancel();

            //Acct
            Func<Task> action = () => context.ShipHandler().Handle(new OrderCommandInput().Ship(), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            context.AssertNoCalls();
        }

        [Fact]
        public async Task Handle_WhenCanceledDuringRead_DoesNotMutateOrSave()
        {
            //Arrange
            var context = new OrderCommandTestContext();
            var order = context.ExistingOrder("paid");
            var version = order.Version;
            var listingVersion = context.Listing.Version;
            using var source = new CancellationTokenSource();
            context.Orders.GetTracking(100, source.Token).Returns(_ =>
            {
                source.Cancel();
                return Task.FromResult<Order?>(null);
            });

            //Acct
            Func<Task> action = () => context.ShipHandler().Handle(new OrderCommandInput().Ship(), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            order.Version.Should().Be(version);
            context.Listing.Version.Should().Be(listingVersion);
            await context.Orders.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task Handle_WhenReadOrSaveFails_PropagatesOriginalException(bool duringSave)
        {
            //Arrange
            var context = new OrderCommandTestContext();
            var order = context.ExistingOrder("paid");
            using var source = new CancellationTokenSource();
            var failure = new InvalidOperationException("Dependency failure");
            if (duringSave) context.Orders.Save(source.Token).Returns(Task.FromException<long>(failure));
            else context.Orders.GetTracking(100, source.Token).Returns(Task.FromException<Order?>(failure));

            //Acct
            Func<Task> action = () => context.ShipHandler().Handle(new OrderCommandInput().Ship(), source.Token);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<InvalidOperationException>();
            error.Which.Should().BeSameAs(failure);
            if (!duringSave) await context.Orders.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenCallerDoesNotOwnResource_ReturnsNotFoundWithoutMutation()
        {
            //Arrange
            var context = new OrderCommandTestContext();
            var order = context.ExistingOrder("paid");
            var version = order.Version;

            //Acct
            var result = await context.ShipHandler().Handle(new OrderCommandInput { UserId = 99 }.Ship(), default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.NotFound);
            order.Version.Should().Be(version);
            await context.Orders.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Theory]
        [InlineData("pending")]
        [InlineData("awaiting")]
        public async Task Handle_WhenOrderStateInvalid_RejectsWithoutSaving(string phase)
        {
            //Arrange
            var context = new OrderCommandTestContext();
            var order = context.ExistingOrder(phase);
            var version = order.Version;

            //Acct
            Func<Task> action = () => context.ShipHandler().Handle(new OrderCommandInput().Ship(), default);

            //Assert
            await action.Should().ThrowAsync<InvalidDomainException>();
            order.Version.Should().Be(version);
            await context.Orders.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenOperationRepeated_RejectsWithoutSavingAgain()
        {
            //Arrange
            var context = new OrderCommandTestContext();
            var order = context.ExistingOrder("shipped");
            var version = order.Version;

            //Acct
            Func<Task> action = () => context.ShipHandler().Handle(new OrderCommandInput().Ship(), default);

            //Assert
            await action.Should().ThrowAsync<InvalidDomainException>();
            order.Version.Should().Be(version);
            await context.Orders.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        public async Task Handle_WhenTrackingCodeInvalid_PreservesShipment(string? tracking)
        {
            //Arrange
            var context = new OrderCommandTestContext();
            var order = context.ExistingOrder("paid");
            var version = order.Version;

            //Acct
            Func<Task> action = () =>
                context.ShipHandler().Handle(new OrderCommandInput { TrackingCode = tracking! }.Ship(), default);

            //Assert
            await action.Should().ThrowAsync<InvalidDomainException>();
            order.Version.Should().Be(version);
            order.Shipments.Single().Status.Should().Be(ShipmentStatus.Pending);
            order.Shipments.Single().TrackingCode.Should().BeNull();
            await context.Orders.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }
    }
}