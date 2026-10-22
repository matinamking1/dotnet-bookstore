using Common.Application;
using FluentAssertions;
using NSubstitute;
using Shop.Domain.Sales.Orders;
using Shop.Domain.Sales.Orders.Enums;
using Shop.Domain.Marketplace.Listings;
using Test.Application.Sales.Orders.Support;

namespace Test.Application.Sales.Orders.ExpireReservation
{
    public class ExpireOrderReservationCommandHandlerTests
    {
        [Fact]
        public async Task Handle_WhenValid_AppliesBehaviorAndSavesWithRequestToken()
        {
            //Arrange
            var context = new OrderCommandTestContext();
            var order = context.ExistingOrder("awaiting");
            context.Time.GetUtcNow().Returns(new DateTimeOffset(context.Now + context.Policy.ReservationDuration));
            var version = order.Version;
            using var source = new CancellationTokenSource();

            //Acct
            var result = await context.ExpireReservationHandler()
                .Handle(new OrderCommandInput().ExpireReservation(), source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            order.Version.Should().Be(version + 1);
            order.Status.Should().Be(OrderStatus.Rejected);
            context.Listing.Reservations.Should().BeEmpty();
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
            var result = await context.ExpireReservationHandler()
                .Handle(new OrderCommandInput().ExpireReservation(), source.Token);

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
            Func<Task> action = () =>
                context.ExpireReservationHandler().Handle(new OrderCommandInput().ExpireReservation(), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            context.AssertNoCalls();
        }

        [Fact]
        public async Task Handle_WhenCanceledDuringRead_DoesNotMutateOrSave()
        {
            //Arrange
            var context = new OrderCommandTestContext();
            var order = context.ExistingOrder("awaiting");
            context.Time.GetUtcNow().Returns(new DateTimeOffset(context.Now + context.Policy.ReservationDuration));
            var version = order.Version;
            var listingVersion = context.Listing.Version;
            using var source = new CancellationTokenSource();
            context.Orders.GetTracking(100, source.Token).Returns(_ =>
            {
                source.Cancel();
                return Task.FromResult<Order?>(null);
            });

            //Acct
            Func<Task> action = () =>
                context.ExpireReservationHandler().Handle(new OrderCommandInput().ExpireReservation(), source.Token);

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
            var order = context.ExistingOrder("awaiting");
            context.Time.GetUtcNow().Returns(new DateTimeOffset(context.Now + context.Policy.ReservationDuration));
            using var source = new CancellationTokenSource();
            var failure = new InvalidOperationException("Dependency failure");
            if (duringSave) context.Orders.Save(source.Token).Returns(Task.FromException<long>(failure));
            else context.Orders.GetTracking(100, source.Token).Returns(Task.FromException<Order?>(failure));

            //Acct
            Func<Task> action = () =>
                context.ExpireReservationHandler().Handle(new OrderCommandInput().ExpireReservation(), source.Token);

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
            context.Time.GetUtcNow().Returns(new DateTimeOffset(context.Now.AddMinutes(15)));
            context.Orders.ClearReceivedCalls();

            //Acct
            var result = await context.ExpireReservationHandler()
                .Handle(new OrderCommandInput().ExpireReservation(), default);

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

        [Theory]
        [InlineData("pending")]
        [InlineData("paid")]
        [InlineData("shipped")]
        [InlineData("delivered")]
        [InlineData("awaiting")]
        public async Task Handle_WhenNotDue_DoesNothing(string phase)
        {
            //Arrange
            var context = new OrderCommandTestContext();
            var order = context.ExistingOrder(phase);
            var version = order.Version;
            var listingVersion = context.Listing.Version;

            //Acct
            var result = await context.ExpireReservationHandler()
                .Handle(new OrderCommandInput().ExpireReservation(), default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            order.Version.Should().Be(version);
            context.Listing.Version.Should().Be(listingVersion);
            context.Listings.ReceivedCalls().Should().BeEmpty();
            await context.Orders.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenCanceledDuringListingRead_PreservesRoots()
        {
            //Arrange
            var context = new OrderCommandTestContext();
            var order = context.ExistingOrder("awaiting");
            context.Time.GetUtcNow().Returns(new DateTimeOffset(context.Now.AddMinutes(15)));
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
            Func<Task> action = () =>
                context.ExpireReservationHandler().Handle(new OrderCommandInput().ExpireReservation(), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            order.Version.Should().Be(version);
            context.Listing.Version.Should().Be(listingVersion);
            context.Seller.Version.Should().Be(sellerVersion);
            await context.Orders.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }
    }
}