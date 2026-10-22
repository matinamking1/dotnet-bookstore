using Common.Application;
using Common.Application.Validation;
using Common.Domain.Exceptions;
using FluentAssertions;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Shop.Application.Customers.Wishlists.RemoveItem;
using Test.Application.Customers.Wishlists.Support;

namespace Test.Application.Customers.Wishlists.RemoveItem
{
    public class RemoveWishlistItemCommandPipelineTests
    {
        [Theory]
        [MemberData(nameof(RemoveWishlistItemCommandValidatorTests.InvalidCommands),
            MemberType = typeof(RemoveWishlistItemCommandValidatorTests))]
        public async Task Send_WhenInvalid_RejectsBeforeRepositories(RemoveWishlistItemCommand command, string property)
        {
            //Arrange
            var context = new WishlistCommandTestContext();
            using var provider = context.Provider();
            using var scope = provider.CreateScope();
            //Acct
            Func<Task> action = () => scope.ServiceProvider.GetRequiredService<IMediator>().Send(command);
            //Assert
            var error = await action.Should().ThrowExactlyAsync<InvalidCommandException>();
            error.Which.Errors.Should().Contain(failure => failure.PropertyName == property);
            context.Users.ReceivedCalls().Should().BeEmpty();
            context.Books.ReceivedCalls().Should().BeEmpty();
            context.Editions.ReceivedCalls().Should().BeEmpty();
            context.Wishlists.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public async Task Send_WhenValid_RemovesItemAndSaves()
        {
            //Arrange
            var context = new WishlistCommandTestContext();
            var wishlist = context.ExistingWishlist();
            var version = wishlist.Version;
            using var provider = context.Provider();
            using var scope = provider.CreateScope();
            using var source = new CancellationTokenSource();
            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>()
                .Send(new WishlistCommandInput().Remove(), source.Token);
            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            wishlist.Items.Should().BeEmpty();
            wishlist.Version.Should().Be(version + 1);
            await context.Wishlists.Received(1).Save(source.Token);
            context.Users.ReceivedCalls().Should().BeEmpty();
            context.Books.ReceivedCalls().Should().BeEmpty();
            context.Editions.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public async Task Send_WhenWishlistMissing_ReturnsNotFound()
        {
            //Arrange
            var context = new WishlistCommandTestContext();
            using var provider = context.Provider();
            using var scope = provider.CreateScope();
            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>()
                .Send(new WishlistCommandInput().Remove());
            //Assert
            result.Status.Should().Be(OperationResultStatus.NotFound);
            await context.Wishlists.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Send_WhenItemOutsideUserWishlist_RejectsWithoutSaving()
        {
            //Arrange
            var context = new WishlistCommandTestContext();
            var wishlist = context.ExistingWishlist();
            var version = wishlist.Version;
            using var provider = context.Provider();
            using var scope = provider.CreateScope();
            //Acct
            Func<Task> action = () => scope.ServiceProvider.GetRequiredService<IMediator>()
                .Send(new WishlistCommandInput { ItemId = 99 }.Remove());
            //Assert
            await action.Should().ThrowAsync<InvalidDomainException>();
            wishlist.Items.Should().ContainSingle();
            wishlist.Version.Should().Be(version);
            await context.Wishlists.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }
    }
}