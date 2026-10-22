using Common.Application;
using Common.Domain.Exceptions;
using FluentAssertions;
using NSubstitute;
using Shop.Domain.Sales.Orders;
using Shop.Domain.Marketplace.Listings;
using Test.Application.Sales.Orders.Support;

namespace Test.Application.Sales.Orders.IncreaseItemQuantity
{
    public class IncreaseOrderItemQuantityCommandHandlerTests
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
            var result = await context.IncreaseItemQuantityHandler()
                .Handle(new OrderCommandInput().IncreaseItemQuantity(), source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            order.Version.Should().Be(version + 1);
            order.OrderItems.Single().Count.Should().Be(3);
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
            var result = await context.IncreaseItemQuantityHandler()
                .Handle(new OrderCommandInput().IncreaseItemQuantity(), source.Token);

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
                context.IncreaseItemQuantityHandler()
                    .Handle(new OrderCommandInput().IncreaseItemQuantity(), source.Token);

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
            context.Orders.CurrentOrderBy(7, source.Token).Returns(_ =>
            {
                source.Cancel();
                return Task.FromResult<Order?>(null);
            });

            //Acct
            Func<Task> action = () =>
                context.IncreaseItemQuantityHandler()
                    .Handle(new OrderCommandInput().IncreaseItemQuantity(), source.Token);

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
            else context.Orders.CurrentOrderBy(7, source.Token).Returns(Task.FromException<Order?>(failure));

            //Acct
            Func<Task> action = () =>
                context.IncreaseItemQuantityHandler()
                    .Handle(new OrderCommandInput().IncreaseItemQuantity(), source.Token);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<InvalidOperationException>();
            error.Which.Should().BeSameAs(failure);
            if (!duringSave) await context.Orders.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenItemNotInCurrentCart_DoesNotMutateOrSave()
        {
            //Arrange
            var context = new OrderCommandTestContext();
            var order = context.ExistingOrder();
            var version = order.Version;

            //Acct
            var result = await context.IncreaseItemQuantityHandler()
                .Handle(new OrderCommandInput { ItemId = 99 }.IncreaseItemQuantity(), default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.NotFound);
            order.Version.Should().Be(version);
            await context.Orders.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenOrderAlreadyCheckedOut_RejectsMutation()
        {
            //Arrange
            var context = new OrderCommandTestContext();
            var order = context.ExistingOrder("awaiting");
            var version = order.Version;

            //Acct
            Func<Task> action = () =>
                context.IncreaseItemQuantityHandler().Handle(new OrderCommandInput().IncreaseItemQuantity(), default);

            //Assert
            await action.Should().ThrowAsync<Shop.Domain.Sales.Orders.Exceptions.OrderNotEditableDomainException>();
            order.Version.Should().Be(version);
            await context.Orders.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public async Task Handle_WhenQuantityInvalid_RejectsWithoutSaving(int count)
        {
            //Arrange
            var context = new OrderCommandTestContext();
            var order = context.ExistingOrder();
            var version = order.Version;

            //Acct
            Func<Task> action = () =>
                context.IncreaseItemQuantityHandler()
                    .Handle(new OrderCommandInput { Count = count }.IncreaseItemQuantity(), default);

            //Assert
            await action.Should().ThrowAsync<InvalidDomainException>();
            order.Version.Should().Be(version);
            await context.Orders.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Theory]
        [InlineData("price")]
        [InlineData("condition")]
        [InlineData("description")]
        [InlineData("stock")]
        [InlineData("inactive")]
        [InlineData("seller")]
        public async Task Handle_WhenListingChanged_DoesNotIncreaseQuantity(string problem)
        {
            //Arrange
            var context = new OrderCommandTestContext();
            var order = context.ExistingOrder();
            var version = order.Version;
            if (problem == "inactive") context.Listing.Deactivate();
            if (problem == "seller")
                context.Seller.ChangeStatus(Shop.Domain.Marketplace.Sellers.Enums.SellerStatus.Rejected);
            if (problem is "price" or "condition" or "description")
                context.Listing.Edit(10, problem == "price" ? 2000m : 1000m,
                    10,
                    problem == "condition"
                        ? Shop.Domain.Marketplace.Listings.Enums.BookCondition.Good
                        : context.Listing.Condition,
                    problem == "description" ? "Changed" : "New book", "actual.jpg", context.Now);

            //Acct
            var result = await context.IncreaseItemQuantityHandler().Handle(
                new OrderCommandInput { Count = problem == "stock" ? int.MaxValue : 1 }.IncreaseItemQuantity(),
                default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Error);
            order.Version.Should().Be(version);
            await context.Orders.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenEditionDiffersFromSnapshot_DoesNotIncreaseQuantity()
        {
            //Arrange
            var context = new OrderCommandTestContext();
            var order = context.ExistingOrder();
            var version = order.Version;
            var listing = new Listing(42, 21, 10, 1000m, 10, context.Listing.Condition,
                context.Listing.ConditionDescription, null);
            listing.Activate(true);
            context.Listings.GetAsync(84, Arg.Any<CancellationToken>()).Returns(listing);

            //Acct
            var result = await context.IncreaseItemQuantityHandler()
                .Handle(new OrderCommandInput().IncreaseItemQuantity(), default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Error);
            order.Version.Should().Be(version);
            await context.Orders.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }
    }
}