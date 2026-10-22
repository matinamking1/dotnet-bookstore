using Common.Application;
using Common.Domain.Exceptions;
using FluentAssertions;
using NSubstitute;
using Shop.Domain.Sales.Orders;
using Shop.Domain.Sales.Orders.Enums;
using Shop.Domain.Marketplace.Listings;
using Test.Application.Sales.Orders.Support;

namespace Test.Application.Sales.Orders.AddItem
{
    public class AddOrderItemCommandHandlerTests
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
            var result = await context.AddItemHandler().Handle(new OrderCommandInput().AddItem(), source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            order.Version.Should().Be(version + 1);
            order.OrderItems.Single().Count.Should().Be(3);
            await context.Orders.Received(1).Save(source.Token);
            await context.Orders.DidNotReceive().AddAsync(Arg.Any<Order>(), Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenListingMissing_DoesNotSave()
        {
            //Arrange
            var context = new OrderCommandTestContext();
            context.Listings.GetAsync(84, Arg.Any<CancellationToken>()).Returns((Listing?)null);
            using var source = new CancellationTokenSource();

            //Acct
            var result = await context.AddItemHandler().Handle(new OrderCommandInput().AddItem(), source.Token);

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
            Func<Task> action = () => context.AddItemHandler().Handle(new OrderCommandInput().AddItem(), source.Token);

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
            context.Listings.GetAsync(84, source.Token).Returns(_ =>
            {
                source.Cancel();
                return Task.FromResult<Listing?>(null);
            });

            //Acct
            Func<Task> action = () => context.AddItemHandler().Handle(new OrderCommandInput().AddItem(), source.Token);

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
            else context.Listings.GetAsync(84, source.Token).Returns(Task.FromException<Listing?>(failure));

            //Acct
            Func<Task> action = () => context.AddItemHandler().Handle(new OrderCommandInput().AddItem(), source.Token);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<InvalidOperationException>();
            error.Which.Should().BeSameAs(failure);
            if (!duringSave) await context.Orders.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenNoCart_CreatesPendingCartAndSnapshotsCatalog()
        {
            //Arrange
            var context = new OrderCommandTestContext();
            Order? added = null;
            using var source = new CancellationTokenSource();
            context.Orders.AddAsync(Arg.Do<Order>(order => added = order), source.Token).Returns(Task.CompletedTask);

            //Acct
            var result = await context.AddItemHandler().Handle(new OrderCommandInput().AddItem(), source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            var saved = added ?? throw new InvalidOperationException("Order not added.");
            saved.UserId.Should().Be(7);
            saved.Status.Should().Be(OrderStatus.Pending);
            var item = saved.OrderItems.Should().ContainSingle().Which;
            item.ListingId.Should().Be(84);
            item.Price.Should().Be(900m);
            item.Book.Should().Be(context.Snapshot());
            await context.Listings.Received(1).GetAsync(84, source.Token);
            await context.Sellers.Received(1).GetAsync(42, source.Token);
            await context.Editions.Received(1).GetAsync(20, source.Token);
            await context.Books.Received(1).GetAsync(10, source.Token);
            await context.Orders.Received(1).CurrentOrderBy(7, source.Token);
            await context.Orders.Received(1).AddAsync(saved, source.Token);
            await context.Orders.Received(1).Save(source.Token);
        }

        [Theory]
        [InlineData("seller")]
        [InlineData("edition")]
        [InlineData("book")]
        [InlineData("inactive")]
        [InlineData("unaccepted")]
        [InlineData("stock")]
        [InlineData("reserved-stock")]
        public async Task Handle_WhenCatalogUnavailable_RejectsWithoutChangingCart(string problem)
        {
            //Arrange
            var context = new OrderCommandTestContext();
            var order = context.ExistingOrder();
            var version = order.Version;
            if (problem == "seller")
                context.Sellers.GetAsync(42, Arg.Any<CancellationToken>())
                    .Returns((Shop.Domain.Marketplace.Sellers.Seller?)null);
            if (problem == "edition")
                context.Editions.GetAsync(20, Arg.Any<CancellationToken>())
                    .Returns((Shop.Domain.Catalog.Editions.BookEdition?)null);
            if (problem == "book")
                context.Books.GetAsync(10, Arg.Any<CancellationToken>()).Returns((Shop.Domain.Catalog.Books.Book?)null);
            if (problem == "inactive") context.Listing.Deactivate();
            if (problem == "unaccepted")
                context.Seller.ChangeStatus(Shop.Domain.Marketplace.Sellers.Enums.SellerStatus.Rejected);
            if (problem == "reserved-stock") context.Listing.Reserve(101, 8, context.Now, context.Now.AddMinutes(1));
            var count = problem == "stock" ? int.MaxValue : 1;

            //Acct
            var result = await context.AddItemHandler()
                .Handle(new OrderCommandInput { Count = count }.AddItem(), default);

            //Assert
            result.Status.Should().Be(problem is "edition" or "book"
                ? OperationResultStatus.NotFound
                : OperationResultStatus.Error);
            order.Version.Should().Be(version);
            order.OrderItems.Single().Count.Should().Be(2);
            await context.Orders.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task Handle_WhenAddOrSaveOfNewCartFails_PropagatesFailure(bool save)
        {
            //Arrange
            var context = new OrderCommandTestContext();
            var failure = new InvalidOperationException("Persistence failure");
            if (save) context.Orders.Save(Arg.Any<CancellationToken>()).Returns(Task.FromException<long>(failure));
            else
                context.Orders.AddAsync(Arg.Any<Order>(), Arg.Any<CancellationToken>())
                    .Returns(Task.FromException(failure));

            //Acct
            Func<Task> action = () => context.AddItemHandler().Handle(new OrderCommandInput().AddItem(), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<InvalidOperationException>();
            error.Which.Should().BeSameAs(failure);
            if (!save) await context.Orders.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public async Task Handle_WhenCountInvalid_PreservesCart(int count)
        {
            //Arrange
            var context = new OrderCommandTestContext();
            var order = context.ExistingOrder();
            var version = order.Version;

            //Acct
            Func<Task> action = () =>
                context.AddItemHandler().Handle(new OrderCommandInput { Count = count }.AddItem(), default);

            //Assert
            await action.Should().ThrowAsync<InvalidDomainException>();
            order.Version.Should().Be(version);
            await context.Orders.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }
    }
}