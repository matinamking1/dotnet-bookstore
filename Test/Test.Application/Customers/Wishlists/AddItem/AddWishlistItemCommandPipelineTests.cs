using Common.Application;
using Common.Application.Validation;
using Common.Domain.Exceptions;
using FluentAssertions;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Shop.Application.Customers.Wishlists.AddItem;
using Shop.Domain.Customers.Wishlists;
using Test.Application.Customers.Wishlists.Support;

namespace Test.Application.Customers.Wishlists.AddItem
{
    public class AddWishlistItemCommandPipelineTests
    {
        [Theory]
        [MemberData(nameof(AddWishlistItemCommandValidatorTests.InvalidCommands),
            MemberType = typeof(AddWishlistItemCommandValidatorTests))]
        public async Task Send_WhenInvalid_RejectsBeforeRepositories(AddWishlistItemCommand command, string property)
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

        [Theory]
        [MemberData(nameof(AddWishlistItemCommandValidatorTests.ValidCommands),
            MemberType = typeof(AddWishlistItemCommandValidatorTests))]
        public async Task Send_WhenValid_ValidatesAndSavesWishlistItem(AddWishlistItemCommand command)
        {
            //Arrange
            var context = new WishlistCommandTestContext();
            Wishlist? wishlist = null;
            using var source = new CancellationTokenSource();
            context.Wishlists.AddAsync(Arg.Do<Wishlist>(added => wishlist = added), source.Token)
                .Returns(Task.CompletedTask);
            context.Wishlists.Save(source.Token).Returns(call =>
            {
                var added = wishlist ?? throw new InvalidOperationException("Wishlist not added.");
                WishlistCommandTestContext.SetId(added.Items.Single(), 99);
                return Task.FromResult(1L);
            });
            using var provider = context.Provider();
            using var scope = provider.CreateScope();
            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>().Send(command, source.Token);
            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            result.Data.Should().Be(99);
            var saved = wishlist ?? throw new InvalidOperationException("Wishlist not saved.");
            var item = saved.Items.Should().ContainSingle().Which;
            item.BookId.Should().Be(command.BookId);
            item.BookEditionId.Should().Be(command.BookEditionId);
            item.MaximumPrice.Should().Be(command.MaximumPrice);
            item.WorstAcceptableCondition.Should().Be(command.WorstAcceptableCondition);
            saved.Version.Should().Be(1);
            await context.Wishlists.Received(1).Save(source.Token);
        }

        [Fact]
        public async Task Send_WhenDuplicate_PropagatesDomainErrorWithoutSaving()
        {
            //Arrange
            var context = new WishlistCommandTestContext();
            var wishlist = context.ExistingWishlist();
            wishlist.Add(10, null, null, null);
            var version = wishlist.Version;
            using var provider = context.Provider();
            using var scope = provider.CreateScope();
            //Acct
            Func<Task> action = () =>
                scope.ServiceProvider.GetRequiredService<IMediator>().Send(new WishlistCommandInput().Add());
            //Assert
            await action.Should().ThrowAsync<InvalidDomainException>();
            wishlist.Version.Should().Be(version);
            await context.Wishlists.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }
    }
}