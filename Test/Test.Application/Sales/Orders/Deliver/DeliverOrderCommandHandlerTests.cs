using Common.Application;
using Common.Domain.Exceptions;
using FluentAssertions;
using NSubstitute;
using Shop.Domain.Sales.Orders;
using Shop.Domain.Sales.Orders.Enums;
using Test.Application.Sales.Orders.Support;

namespace Test.Application.Sales.Orders.Deliver
{
    public class DeliverOrderCommandHandlerTests
    {
        [Fact]
        public async Task Handle_WhenValid_AppliesBehaviorAndSavesWithRequestToken()
        {
            //Arrange
            var context = new OrderCommandTestContext();
            var order = context.ExistingOrder("shipped");
            var version = order.Version;
            using var source = new CancellationTokenSource();

            //Acct
            var result = await context.DeliverHandler().Handle(new OrderCommandInput().Deliver(), source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            order.Version.Should().Be(version + 1);
            order.Status.Should().Be(OrderStatus.Delivered);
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
            var result = await context.DeliverHandler().Handle(new OrderCommandInput().Deliver(), source.Token);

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
            Func<Task> action = () => context.DeliverHandler().Handle(new OrderCommandInput().Deliver(), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            context.AssertNoCalls();
        }

        [Fact]
        public async Task Handle_WhenCanceledDuringRead_DoesNotMutateOrSave()
        {
            //Arrange
            var context = new OrderCommandTestContext();
            var order = context.ExistingOrder("shipped");
            var version = order.Version;
            var listingVersion = context.Listing.Version;
            using var source = new CancellationTokenSource();
            context.Orders.GetTracking(100, source.Token).Returns(_ =>
            {
                source.Cancel();
                return Task.FromResult<Order?>(null);
            });

            //Acct
            Func<Task> action = () => context.DeliverHandler().Handle(new OrderCommandInput().Deliver(), source.Token);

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
            var order = context.ExistingOrder("shipped");
            using var source = new CancellationTokenSource();
            var failure = new InvalidOperationException("Dependency failure");
            if (duringSave) context.Orders.Save(source.Token).Returns(Task.FromException<long>(failure));
            else context.Orders.GetTracking(100, source.Token).Returns(Task.FromException<Order?>(failure));

            //Acct
            Func<Task> action = () => context.DeliverHandler().Handle(new OrderCommandInput().Deliver(), source.Token);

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
            var order = context.ExistingOrder("shipped");
            var version = order.Version;

            //Acct
            var result = await context.DeliverHandler()
                .Handle(new OrderCommandInput { UserId = 99 }.Deliver(), default);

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
            Func<Task> action = () => context.DeliverHandler().Handle(new OrderCommandInput().Deliver(), default);

            //Assert
            await action.Should().ThrowAsync<InvalidDomainException>();
            order.Version.Should().Be(version);
            await context.Orders.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenOnlyOneSellerDelivered_KeepsOrderShippingUntilAllDelivered()
        {
            //Arrange
            var context = new OrderCommandTestContext();
            var order = context.ExistingOrder();
            context.AddSecondSeller(order);
            order.Checkout(context.Address(), context.Policy.PerSellerShipping, context.Now,
                context.Now.AddMinutes(15));
            order.ConfirmPayment("verified-reference", order.TotalPrice, context.Now);
            order.Ship(42, "first");
            order.Ship(43, "second");

            //Acct
            var first = await context.DeliverHandler().Handle(new OrderCommandInput().Deliver(), default);

            //Assert
            first.Status.Should().Be(OperationResultStatus.Success);
            order.Status.Should().Be(OrderStatus.Shipping);
            order.Shipments.Single(shipment => shipment.SellerId == 42).Status.Should().Be(ShipmentStatus.Delivered);
            order.Shipments.Single(shipment => shipment.SellerId == 43).Status.Should().Be(ShipmentStatus.Shipped);

            //Acct
            var second = await context.DeliverHandler()
                .Handle(new OrderCommandInput { SellerId = 43 }.Deliver(), default);

            //Assert
            second.Status.Should().Be(OperationResultStatus.Success);
            order.Status.Should().Be(OrderStatus.Delivered);
        }

        [Fact]
        public async Task Handle_WhenOperationRepeated_RejectsWithoutSavingAgain()
        {
            //Arrange
            var context = new OrderCommandTestContext();
            var order = context.ExistingOrder("delivered");
            var version = order.Version;

            //Acct
            Func<Task> action = () => context.DeliverHandler().Handle(new OrderCommandInput().Deliver(), default);

            //Assert
            await action.Should().ThrowAsync<InvalidDomainException>();
            order.Version.Should().Be(version);
            await context.Orders.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }
    }
}