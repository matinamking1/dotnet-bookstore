using Common.Application;
using Common.Domain.Exceptions;
using FluentAssertions;
using NSubstitute;
using Shop.Domain.Customers.Wishlists;
using Test.Application.Customers.Wishlists.Support;

namespace Test.Application.Customers.Wishlists.RemoveItem
{
    public class RemoveWishlistItemCommandHandlerTests
    {
        [Fact]
        public async Task Handle_WhenItemBelongsToUser_RemovesOnlySelectedItemAndSaves()
        {
            //Arrange
            var context = new WishlistCommandTestContext();
            var wishlist = context.ExistingWishlist();
            var other = wishlist.Add(12, null, 100m, null);
            WishlistCommandTestContext.SetId(other, 8);
            var version = wishlist.Version;
            using var source = new CancellationTokenSource();
            //Acct
            var result = await context.RemoveHandler().Handle(new WishlistCommandInput().Remove(), source.Token);
            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            wishlist.Items.Should().ContainSingle().Which.Should().BeSameAs(other);
            wishlist.UserId.Should().Be(42);
            wishlist.Version.Should().Be(version + 1);
            await context.Wishlists.Received(1).GetByUser(42, source.Token);
            await context.Wishlists.Received(1).Save(source.Token);
            await context.Wishlists.DidNotReceive().AddAsync(Arg.Any<Wishlist>(), Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenWishlistMissing_ReturnsNotFoundWithoutSaving()
        {
            //Arrange
            var context = new WishlistCommandTestContext();
            //Acct
            var result = await context.RemoveHandler().Handle(new WishlistCommandInput().Remove(), default);
            //Assert
            result.Status.Should().Be(OperationResultStatus.NotFound);
            await context.Wishlists.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(long.MinValue)]
        [InlineData(99)]
        public async Task Handle_WhenItemInvalidOrOutsideUserWishlist_RejectsWithoutMutation(long id)
        {
            //Arrange
            var context = new WishlistCommandTestContext();
            var wishlist = context.ExistingWishlist();
            var items = wishlist.Items.ToArray();
            var version = wishlist.Version;
            var other = new Wishlist(43);
            var otherItem = other.Add(10, null, null, null);
            WishlistCommandTestContext.SetId(otherItem, 99);
            context.Wishlists.GetByUser(43, Arg.Any<CancellationToken>()).Returns(other);
            //Acct
            Func<Task> action = () =>
                context.RemoveHandler().Handle(new WishlistCommandInput { ItemId = id }.Remove(), default);
            //Assert
            await action.Should().ThrowAsync<InvalidDomainException>();
            wishlist.Items.Should().Equal(items);
            wishlist.Version.Should().Be(version);
            other.Items.Should().ContainSingle().Which.Should().BeSameAs(otherItem);
            await context.Wishlists.DidNotReceive().GetByUser(43, Arg.Any<CancellationToken>());
            await context.Wishlists.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task Handle_WhenCanceled_DoesNotRemoveOrSave(bool duringRead)
        {
            //Arrange
            var context = new WishlistCommandTestContext();
            var wishlist = context.ExistingWishlist();
            var version = wishlist.Version;
            using var source = new CancellationTokenSource();
            if (duringRead)
                context.Wishlists.GetByUser(42, source.Token).Returns(call =>
                {
                    source.Cancel();
                    return Task.FromResult<Wishlist?>(wishlist);
                });
            else source.Cancel();
            //Acct
            Func<Task> action = () => context.RemoveHandler().Handle(new WishlistCommandInput().Remove(), source.Token);
            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            wishlist.Items.Should().ContainSingle();
            wishlist.Version.Should().Be(version);
            await context.Wishlists.DidNotReceive().Save(Arg.Any<CancellationToken>());
            if (!duringRead) context.Wishlists.ReceivedCalls().Should().BeEmpty();
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task Handle_WhenRepositoryFails_DoesNotReturnSuccess(bool save)
        {
            //Arrange
            var context = new WishlistCommandTestContext();
            context.ExistingWishlist();
            var failure = new InvalidOperationException("Persistence failure");
            if (save) context.Wishlists.Save(Arg.Any<CancellationToken>()).Returns(Task.FromException<long>(failure));
            else
                context.Wishlists.GetByUser(42, Arg.Any<CancellationToken>())
                    .Returns(Task.FromException<Wishlist?>(failure));
            //Acct
            Func<Task> action = () => context.RemoveHandler().Handle(new WishlistCommandInput().Remove(), default);
            //Assert
            var error = await action.Should().ThrowExactlyAsync<InvalidOperationException>();
            error.Which.Should().BeSameAs(failure);
            if (!save) await context.Wishlists.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenRemovingAgain_RejectsAndDoesNotSaveAgain()
        {
            //Arrange
            var context = new WishlistCommandTestContext();
            var wishlist = context.ExistingWishlist();
            await context.RemoveHandler().Handle(new WishlistCommandInput().Remove(), default);
            var version = wishlist.Version;
            context.Wishlists.ClearReceivedCalls();
            //Acct
            Func<Task> action = () => context.RemoveHandler().Handle(new WishlistCommandInput().Remove(), default);
            //Assert
            await action.Should().ThrowAsync<InvalidDomainException>();
            wishlist.Items.Should().BeEmpty();
            wishlist.Version.Should().Be(version);
            await context.Wishlists.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }
    }
}