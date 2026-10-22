using Common.Application;
using Common.Domain.Exceptions;
using FluentAssertions;
using NSubstitute;
using Shop.Domain.Sales.Orders;
using Shop.Domain.Sales.Orders.Enums;
using Shop.Domain.Marketplace.Listings;
using Test.Application.Sales.Orders.Support;

namespace Test.Application.Sales.Orders.Checkout
{
    public class CheckoutOrderCommandHandlerTests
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
            var result = await context.CheckoutHandler().Handle(new OrderCommandInput().Checkout(), source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            order.Version.Should().Be(version + 1);
            order.Status.Should().Be(OrderStatus.AwaitingPayment);
            context.Listing.Reservations.Should().ContainSingle();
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
            var result = await context.CheckoutHandler().Handle(new OrderCommandInput().Checkout(), source.Token);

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
                context.CheckoutHandler().Handle(new OrderCommandInput().Checkout(), source.Token);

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
            Func<Task> action = () =>
                context.CheckoutHandler().Handle(new OrderCommandInput().Checkout(), source.Token);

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
            Func<Task> action = () =>
                context.CheckoutHandler().Handle(new OrderCommandInput().Checkout(), source.Token);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<InvalidOperationException>();
            error.Which.Should().BeSameAs(failure);
            if (!duringSave) await context.Orders.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenMultipleSellers_ReservesAllAndUsesConfiguredShippingWithOneSave()
        {
            //Arrange
            var context = new OrderCommandTestContext();
            var order = context.ExistingOrder();
            var second = context.AddSecondSeller(order);
            var sellerVersion = context.Seller.Version;
            using var source = new CancellationTokenSource();

            //Acct
            var result = await context.CheckoutHandler().Handle(new OrderCommandInput().Checkout(), source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            order.Status.Should().Be(OrderStatus.AwaitingPayment);
            order.Shipments.Should().HaveCount(2);
            order.ShippingMethod.Should().NotBeNull();
            order.ShippingMethod?.ShippingCost.Should().Be(200m);
            order.ReservationExpiresAt.Should().Be(context.Now + context.Policy.ReservationDuration);
            context.Listing.Reservations.Should().ContainSingle().Which.Quantity.Should().Be(2);
            second.Reservations.Should().ContainSingle().Which.Quantity.Should().Be(1);
            context.Seller.Version.Should().Be(sellerVersion + 1);
            order.Address?.PostalAddress.Should().Be("Postal address");
            await context.Listings.Received(1).GetTracking(84, source.Token);
            await context.Listings.Received(1).GetTracking(85, source.Token);
            await context.Sellers.Received(1).GetTracking(42, source.Token);
            await context.Sellers.Received(1).GetTracking(43, source.Token);
            await context.Orders.Received(1).Save(source.Token);
            await context.Listings.DidNotReceive().Save(Arg.Any<CancellationToken>());
            await context.Sellers.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Theory]
        [InlineData("listing")]
        [InlineData("seller")]
        [InlineData("inactive")]
        [InlineData("price")]
        [InlineData("condition")]
        [InlineData("description")]
        [InlineData("stock")]
        public async Task Handle_WhenLaterPurchaseInvalid_DoesNotPartiallyCheckoutOrReserve(string problem)
        {
            //Arrange
            var context = new OrderCommandTestContext();
            var order = context.ExistingOrder();
            var second = context.AddSecondSeller(order);
            var version = order.Version;
            var firstVersion = context.Listing.Version;
            var sellerVersion = context.Seller.Version;
            if (problem == "listing")
                context.Listings.GetTracking(85, Arg.Any<CancellationToken>()).Returns((Listing?)null);
            if (problem == "seller")
                context.Sellers.GetTracking(43, Arg.Any<CancellationToken>())
                    .Returns((Shop.Domain.Marketplace.Sellers.Seller?)null);
            if (problem == "inactive") second.Deactivate();
            if (problem is "price" or "condition" or "description" or "stock")
                second.Edit(problem == "stock" ? 0 : 10,
                    problem == "price" ? 2000m : 1000m, null,
                    problem == "condition"
                        ? Shop.Domain.Marketplace.Listings.Enums.BookCondition.Good
                        : second.Condition,
                    problem == "description" ? "Changed" : second.ConditionDescription, "actual.jpg", context.Now);

            //Acct
            var result = await context.CheckoutHandler().Handle(new OrderCommandInput().Checkout(), default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Error);
            order.Status.Should().Be(OrderStatus.Pending);
            order.Version.Should().Be(version);
            order.Address.Should().BeNull();
            order.Shipments.Should().BeEmpty();
            context.Listing.Version.Should().Be(firstVersion);
            context.Seller.Version.Should().Be(sellerVersion);
            context.Listing.Reservations.Should().BeEmpty();
            second.Reservations.Should().BeEmpty();
            await context.Orders.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenCartEmpty_DomainRejectsWithoutReserving()
        {
            //Arrange
            var context = new OrderCommandTestContext();
            var order = context.ExistingOrder();
            order.RemoveItem(8);
            var version = order.Version;

            //Acct
            Func<Task> action = () => context.CheckoutHandler().Handle(new OrderCommandInput().Checkout(), default);

            //Assert
            await action.Should().ThrowAsync<InvalidDomainException>();
            order.Version.Should().Be(version);
            context.Listing.Reservations.Should().BeEmpty();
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
            var result = await context.CheckoutHandler()
                .Handle(new OrderCommandInput { UserId = 99 }.Checkout(), default);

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
            Func<Task> action = () =>
                context.CheckoutHandler().Handle(new OrderCommandInput().Checkout(), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            order.Version.Should().Be(version);
            context.Listing.Version.Should().Be(listingVersion);
            context.Seller.Version.Should().Be(sellerVersion);
            await context.Orders.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        public static IEnumerable<object[]> ValidAddresses() => CheckoutOrderCommandValidatorTests.ValidCommands()
            .Where(row => ((Shop.Application.Sales.Orders.Checkout.CheckoutOrderCommand)row[0]).UserId == 7 &&
                          ((Shop.Application.Sales.Orders.Checkout.CheckoutOrderCommand)row[0]).OrderId == 100);

        [Theory]
        [MemberData(nameof(ValidAddresses))]
        public async Task Handle_WhenAddressValid_StoresNormalizedAddress(
            Shop.Application.Sales.Orders.Checkout.CheckoutOrderCommand command)
        {
            //Arrange
            var context = new OrderCommandTestContext();
            var order = context.ExistingOrder();

            //Acct
            var result = await context.CheckoutHandler().Handle(command, default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            order.Address.Should().NotBeNull();
            order.Address?.Name.Should().Be(command.Name.Trim());
            order.Address?.Family.Should().Be(command.Family.Trim());
            order.Address?.PostalAddress.Should().Be(command.PostalAddress.Trim());
            order.Address?.PhoneNumber.Should().Be(command.PhoneNumber.Trim());
            order.Address?.CityId.Should().Be(command.CityId);
        }
    }
}