using Common.Application;
using FluentAssertions;
using NSubstitute;
using Shop.Domain.Sales.Orders;
using Shop.Domain.Sales.Orders.Enums;
using Shop.Domain.Marketplace.Listings;
using Test.Application.Sales.Orders.Support;

namespace Test.Application.Sales.Orders.Cancel
{
    public class CancelOrderCommandHandlerTests
    {
        [Fact]
        public async Task Handle_WhenValid_AppliesBehaviorAndSavesWithRequestToken()
        {
            //Arrange
            var context = new OrderCommandTestContext();
            var order = context.ExistingOrder("pending");
            var version = order.Version;
            using var source = new CancellationTokenSource();

            //Acct
            var result = await context.CancelHandler().Handle(new OrderCommandInput().Cancel(), source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            order.Version.Should().Be(version + 1);
            order.Status.Should().Be(OrderStatus.Rejected);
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
            var result = await context.CancelHandler().Handle(new OrderCommandInput().Cancel(), source.Token);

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
            Func<Task> action = () => context.CancelHandler().Handle(new OrderCommandInput().Cancel(), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            context.AssertNoCalls();
        }

        [Fact]
        public async Task Handle_WhenCanceledDuringRead_DoesNotMutateOrSave()
        {
            //Arrange
            var context = new OrderCommandTestContext();
            var order = context.ExistingOrder("pending");
            var version = order.Version;
            var listingVersion = context.Listing.Version;
            using var source = new CancellationTokenSource();
            context.Orders.GetTracking(100, source.Token).Returns(_ =>
            {
                source.Cancel();
                return Task.FromResult<Order?>(null);
            });

            //Acct
            Func<Task> action = () => context.CancelHandler().Handle(new OrderCommandInput().Cancel(), source.Token);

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
            var order = context.ExistingOrder("pending");
            using var source = new CancellationTokenSource();
            var failure = new InvalidOperationException("Dependency failure");
            if (duringSave) context.Orders.Save(source.Token).Returns(Task.FromException<long>(failure));
            else context.Orders.GetTracking(100, source.Token).Returns(Task.FromException<Order?>(failure));

            //Acct
            Func<Task> action = () => context.CancelHandler().Handle(new OrderCommandInput().Cancel(), source.Token);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<InvalidOperationException>();
            error.Which.Should().BeSameAs(failure);
            if (!duringSave) await context.Orders.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenCanceled_ReleasesEveryListingAndSavesOnce()
        {
            //Arrange
            var context = new OrderCommandTestContext();
            var order = context.ExistingOrder();
            var second = context.AddSecondSeller(order);
            await context.CheckoutHandler().Handle(new OrderCommandInput().Checkout(), default);

            context.Orders.ClearReceivedCalls();

            //Acct
            var result = await context.CancelHandler().Handle(new OrderCommandInput().Cancel(), default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            order.Status.Should().Be(OrderStatus.Rejected);
            context.Listing.Reservations.Should().BeEmpty();
            second.Reservations.Should().BeEmpty();
            context.Listing.Count.Should().Be(10);
            second.Count.Should().Be(10);
            await context.Orders.Received(1).Save(default);
            await context.Listings.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenAlreadyCanceled_DoesNotSaveAgain()
        {
            //Arrange
            var context = new OrderCommandTestContext();
            var order = context.ExistingOrder();
            order.Cancel();
            var version = order.Version;

            //Acct
            var result = await context.CancelHandler().Handle(new OrderCommandInput().Cancel(), default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            order.Version.Should().Be(version);
            context.Listings.ReceivedCalls().Should().BeEmpty();
            await context.Orders.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenPaid_RejectsCancellationAndPreservesStock()
        {
            //Arrange
            var context = new OrderCommandTestContext();
            var order = context.ExistingOrder("paid");
            var version = order.Version;
            var listingVersion = context.Listing.Version;

            //Acct
            Func<Task> action = () => context.CancelHandler().Handle(new OrderCommandInput().Cancel(), default);

            //Assert
            await action.Should()
                .ThrowExactlyAsync<Shop.Domain.Sales.Orders.Exceptions.PaidOrderCancellationDomainException>();
            order.Version.Should().Be(version);
            context.Listing.Version.Should().Be(listingVersion);
            context.Listing.Count.Should().Be(8);
            await context.Orders.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenCallerDoesNotOwnResource_ReturnsNotFoundWithoutMutation()
        {
            //Arrange
            var context = new OrderCommandTestContext();
            var order = context.ExistingOrder("pending");
            var version = order.Version;

            //Acct
            var result = await context.CancelHandler().Handle(new OrderCommandInput { UserId = 99 }.Cancel(), default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.NotFound);
            order.Version.Should().Be(version);
            await context.Orders.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenCanceledDuringListingRead_PreservesRoots()
        {
            //Arrange
            var context = new OrderCommandTestContext();
            var order = context.ExistingOrder();
            var version = order.Version;
            var listingVersion = context.Listing.Version;
            var sellerVersion = context.Seller.Version;
            using var source = new CancellationTokenSource();
            context.Listings.GetTracking(84, source.Token).Returns(_ =>
            {
                source.Cancel();
                return Task.FromResult<Listing?>(context.Listing);
            });

            //Acct
            Func<Task> action = () => context.CancelHandler().Handle(new OrderCommandInput().Cancel(), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            order.Version.Should().Be(version);
            context.Listing.Version.Should().Be(listingVersion);
            context.Seller.Version.Should().Be(sellerVersion);
            await context.Orders.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }
    }
}