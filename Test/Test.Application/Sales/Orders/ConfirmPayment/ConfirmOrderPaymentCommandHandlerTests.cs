using Common.Application;
using FluentAssertions;
using NSubstitute;
using Shop.Application.Sales.Orders.ConfirmPayment.Services;
using Shop.Domain.Sales.Orders;
using Shop.Domain.Sales.Orders.Enums;
using Shop.Domain.Marketplace.Listings;
using Test.Application.Sales.Orders.Support;

namespace Test.Application.Sales.Orders.ConfirmPayment
{
    public class ConfirmOrderPaymentCommandHandlerTests
    {
        [Fact]
        public async Task Handle_WhenValid_AppliesBehaviorAndSavesWithRequestToken()
        {
            //Arrange
            var context = new OrderCommandTestContext();
            var order = context.ExistingOrder("awaiting");
            var version = order.Version;
            using var source = new CancellationTokenSource();

            //Acct
            var result = await context.ConfirmPaymentHandler()
                .Handle(new OrderCommandInput().ConfirmPayment(), source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            order.Version.Should().Be(version + 1);
            order.PaymentStatus.Should().Be(PaymentStatus.Paid);
            context.Listing.Count.Should().Be(8);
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
            var result = await context.ConfirmPaymentHandler()
                .Handle(new OrderCommandInput().ConfirmPayment(), source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Error);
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
                context.ConfirmPaymentHandler().Handle(new OrderCommandInput().ConfirmPayment(), source.Token);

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
            var version = order.Version;
            var listingVersion = context.Listing.Version;
            using var source = new CancellationTokenSource();
            context.Verifier.Verify(100, "verified-reference", source.Token).Returns(_ =>
            {
                source.Cancel();
                return Task.FromResult<VerifiedOrderPayment?>(null);
            });

            //Acct
            Func<Task> action = () =>
                context.ConfirmPaymentHandler().Handle(new OrderCommandInput().ConfirmPayment(), source.Token);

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
            using var source = new CancellationTokenSource();
            var failure = new InvalidOperationException("Dependency failure");
            if (duringSave) context.Orders.Save(source.Token).Returns(Task.FromException<long>(failure));
            else
                context.Verifier.Verify(100, "verified-reference", source.Token)
                    .Returns(Task.FromException<VerifiedOrderPayment?>(failure));

            //Acct
            Func<Task> action = () =>
                context.ConfirmPaymentHandler().Handle(new OrderCommandInput().ConfirmPayment(), source.Token);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<InvalidOperationException>();
            error.Which.Should().BeSameAs(failure);
            if (!duringSave) await context.Orders.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Theory]
        [InlineData("null")]
        [InlineData("order")]
        [InlineData("reference")]
        [InlineData("currency")]
        public async Task Handle_WhenGatewayResultInvalid_DoesNotCommitStock(string failure)
        {
            //Arrange
            var context = new OrderCommandTestContext();
            var order = context.ExistingOrder("awaiting");
            var version = order.Version;
            var stockVersion = context.Listing.Version;
            VerifiedOrderPayment? payment = failure == "null"
                ? null
                : new VerifiedOrderPayment(
                    failure == "order" ? 101 : 100, failure == "reference" ? "other" : "verified-reference",
                    failure == "amount" ? order.TotalPrice + 1 : order.TotalPrice,
                    failure == "currency" ? "USD" : "IRR");
            context.Verifier.Verify(100, "verified-reference", Arg.Any<CancellationToken>()).Returns(payment);

            //Acct
            var result = await context.ConfirmPaymentHandler()
                .Handle(new OrderCommandInput().ConfirmPayment(), default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Error);
            order.Version.Should().Be(version);
            order.PaymentStatus.Should().Be(PaymentStatus.Pending);
            context.Listing.Version.Should().Be(stockVersion);
            context.Listing.Count.Should().Be(10);
            context.Listing.Reservations.Should().ContainSingle();
            await context.Orders.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Theory]
        [InlineData("listing")]
        [InlineData("missing")]
        [InlineData("expired")]
        [InlineData("quantity")]
        public async Task Handle_WhenReservationInvalid_DoesNotConfirmPayment(string problem)
        {
            //Arrange
            var context = new OrderCommandTestContext();
            var order = context.ExistingOrder("awaiting");
            var version = order.Version;
            if (problem == "listing")
                context.Listings.GetTracking(84, Arg.Any<CancellationToken>()).Returns((Listing?)null);
            if (problem is "missing" or "quantity") context.Listing.Release(100);
            if (problem == "quantity") context.Listing.Reserve(100, 1, context.Now, context.Now.AddMinutes(15));
            if (problem == "expired") context.Time.GetUtcNow().Returns(new DateTimeOffset(context.Now.AddMinutes(15)));

            //Acct
            var result = await context.ConfirmPaymentHandler()
                .Handle(new OrderCommandInput().ConfirmPayment(), default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Error);
            order.Version.Should().Be(version);
            order.PaymentReference.Should().BeNull();
            context.Listing.Count.Should().Be(10);
            await context.Orders.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenPaymentRepeated_VerifiesAgainButDoesNotCommitOrSaveAgain()
        {
            //Arrange
            var context = new OrderCommandTestContext();
            var order = context.ExistingOrder("awaiting");
            using var source = new CancellationTokenSource();
            await context.ConfirmPaymentHandler().Handle(new OrderCommandInput().ConfirmPayment(), source.Token);
            var version = order.Version;
            var listingVersion = context.Listing.Version;
            context.Orders.ClearReceivedCalls();
            context.Listings.ClearReceivedCalls();
            context.Verifier.ClearReceivedCalls();

            //Acct
            var result = await context.ConfirmPaymentHandler()
                .Handle(new OrderCommandInput().ConfirmPayment(), source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            order.Version.Should().Be(version);
            context.Listing.Version.Should().Be(listingVersion);
            context.Listing.Count.Should().Be(8);
            await context.Verifier.Received(1).Verify(100, "verified-reference", source.Token);
            context.Listings.ReceivedCalls().Should().BeEmpty();
            await context.Orders.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenMultipleSellers_CommitsAllReservationsWithOneSave()
        {
            //Arrange
            var context = new OrderCommandTestContext();
            var order = context.ExistingOrder();
            var second = context.AddSecondSeller(order);
            await context.CheckoutHandler().Handle(new OrderCommandInput().Checkout(), default);
            context.Verifier.Verify(100, "verified-reference", Arg.Any<CancellationToken>())
                .Returns(new VerifiedOrderPayment(100, "verified-reference", order.TotalPrice, "IRR"));
            context.Orders.ClearReceivedCalls();

            //Acct
            var result = await context.ConfirmPaymentHandler()
                .Handle(new OrderCommandInput().ConfirmPayment(), default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            order.Status.Should().Be(OrderStatus.Finally);
            context.Listing.Count.Should().Be(8);
            second.Count.Should().Be(9);
            context.Listing.Reservations.Should().BeEmpty();
            second.Reservations.Should().BeEmpty();
            await context.Orders.Received(1).Save(default);
            await context.Listings.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenLaterReservationMissing_DoesNotConsumeEarlierReservation()
        {
            //Arrange
            var context = new OrderCommandTestContext();
            var order = context.ExistingOrder();
            var second = context.AddSecondSeller(order);
            await context.CheckoutHandler().Handle(new OrderCommandInput().Checkout(), default);
            second.Release(100);
            context.Verifier.Verify(100, "verified-reference", Arg.Any<CancellationToken>())
                .Returns(new VerifiedOrderPayment(100, "verified-reference", order.TotalPrice, "IRR"));
            var version = order.Version;
            context.Orders.ClearReceivedCalls();

            //Acct
            var result = await context.ConfirmPaymentHandler()
                .Handle(new OrderCommandInput().ConfirmPayment(), default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Error);
            order.Version.Should().Be(version);
            order.PaymentStatus.Should().Be(PaymentStatus.Pending);
            context.Listing.Count.Should().Be(10);
            context.Listing.Reservations.Should().ContainSingle();
            await context.Orders.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(0)]
        [InlineData(1)]
        public async Task Handle_WhenVerifiedAmountDoesNotMatch_DoesNotConsumeStock(int difference)
        {
            //Arrange
            var context = new OrderCommandTestContext();
            var order = context.ExistingOrder("awaiting");
            var version = order.Version;
            var amount = difference == 0 ? 0 : order.TotalPrice + difference;
            context.Verifier.Verify(100, "verified-reference", Arg.Any<CancellationToken>())
                .Returns(new VerifiedOrderPayment(100, "verified-reference", amount, "IRR"));

            //Acct
            Func<Task> action = () =>
                context.ConfirmPaymentHandler().Handle(new OrderCommandInput().ConfirmPayment(), default);

            //Assert
            await action.Should()
                .ThrowExactlyAsync<Shop.Domain.Sales.Orders.Exceptions.PaymentAmountMismatchDomainException>();
            order.Version.Should().Be(version);
            order.PaymentReference.Should().BeNull();
            context.Listing.Count.Should().Be(10);
            context.Listing.Reservations.Should().ContainSingle();
            await context.Orders.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Theory]
        [InlineData("order")]
        [InlineData("listing")]
        public async Task Handle_WhenCanceledAfterVerification_DoesNotConfirmOrCommit(string stage)
        {
            //Arrange
            var context = new OrderCommandTestContext();
            var order = context.ExistingOrder("awaiting");
            var version = order.Version;
            using var source = new CancellationTokenSource();
            if (stage == "order")
                context.Orders.GetTracking(100, source.Token).Returns(_ =>
                {
                    source.Cancel();
                    return Task.FromResult<Order?>(order);
                });
            else
                context.Listings.GetTracking(84, source.Token).Returns(_ =>
                {
                    source.Cancel();
                    return Task.FromResult<Listing?>(context.Listing);
                });

            //Acct
            Func<Task> action = () =>
                context.ConfirmPaymentHandler().Handle(new OrderCommandInput().ConfirmPayment(), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            order.Version.Should().Be(version);
            context.Listing.Count.Should().Be(10);
            context.Listing.Reservations.Should().ContainSingle();
            await context.Orders.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenVerifiedReferenceContainsOuterSpaces_ReplayRecognizesStoredReference()
        {
            //Arrange
            var context = new OrderCommandTestContext();
            var order = context.ExistingOrder("awaiting");
            var command = new OrderCommandInput { PaymentReference = " verified-reference " }.ConfirmPayment();
            context.Verifier.Verify(100, command.PaymentReference, Arg.Any<CancellationToken>())
                .Returns(new VerifiedOrderPayment(100, command.PaymentReference, order.TotalPrice, "IRR"));
            await context.ConfirmPaymentHandler().Handle(command, default);
            var version = order.Version;
            context.Orders.ClearReceivedCalls();

            //Acct
            var result = await context.ConfirmPaymentHandler().Handle(command, default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            order.PaymentReference.Should().Be("verified-reference");
            order.Version.Should().Be(version);
            context.Listing.Count.Should().Be(8);
            await context.Orders.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenCanceledDuringListingRead_PreservesRoots()
        {
            //Arrange
            var context = new OrderCommandTestContext();
            var order = context.ExistingOrder("awaiting");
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
                context.ConfirmPaymentHandler().Handle(new OrderCommandInput().ConfirmPayment(), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            order.Version.Should().Be(version);
            context.Listing.Version.Should().Be(listingVersion);
            context.Seller.Version.Should().Be(sellerVersion);
            await context.Orders.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }
    }
}