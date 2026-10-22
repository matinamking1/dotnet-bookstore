using Common.Application;
using Common.Domain.Exceptions;
using FluentAssertions;
using NSubstitute;
using Shop.Application.Customers.Wishlists.AddItem;
using Shop.Domain.Catalog.Books;
using Shop.Domain.Catalog.Editions;
using Shop.Domain.Customers.Users;
using Shop.Domain.Customers.Wishlists;
using Shop.Domain.Marketplace.Listings.Enums;
using Test.Application.Customers.Wishlists.Support;

namespace Test.Application.Customers.Wishlists.AddItem
{
    public class AddWishlistItemCommandHandlerTests
    {
        [Theory]
        [InlineData(false, false)]
        [InlineData(false, true)]
        [InlineData(true, false)]
        [InlineData(true, true)]
        public async Task Handle_WhenValid_AddsThroughRootAndReturnsSavedItemId(bool existing, bool preferences)
        {
            //Arrange
            var context = new WishlistCommandTestContext();
            Wishlist? wishlist = existing ? context.ExistingWishlist() : null;
            var previous = wishlist?.Items.ToArray() ?? Array.Empty<WishlistItem>();
            var version = wishlist?.Version ?? 0;
            var command = new WishlistCommandInput
            {
                BookEditionId = preferences ? 20 : null,
                MaximumPrice = preferences ? 100.01m : null,
                Condition = preferences ? BookCondition.Good : null
            }.Add();
            using var source = new CancellationTokenSource();
            context.Wishlists.AddAsync(Arg.Do<Wishlist>(added => wishlist = added), source.Token)
                .Returns(Task.CompletedTask);
            context.Wishlists.Save(source.Token).Returns(_ =>
            {
                var saved = wishlist ?? throw new InvalidOperationException("Wishlist not added.");
                WishlistCommandTestContext.SetId(saved.Items.Last(), 99);
                return Task.FromResult(1L);
            });
            //Acct
            var result = await context.AddHandler().Handle(command, source.Token);
            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            result.Data.Should().Be(99);
            var saved = wishlist ?? throw new InvalidOperationException("Wishlist not saved.");
            saved.UserId.Should().Be(42);
            saved.Version.Should().Be(version + 1);
            saved.Items.Take(previous.Length).Should().Equal(previous);
            var item = saved.Items.Last();
            item.WishlistId.Should().Be(saved.Id);
            item.BookId.Should().Be(command.BookId);
            item.BookEditionId.Should().Be(command.BookEditionId);
            item.MaximumPrice.Should().Be(command.MaximumPrice);
            item.WorstAcceptableCondition.Should().Be(command.WorstAcceptableCondition);
            await context.Users.Received(1).GetAsync(42, source.Token);
            await context.Books.Received(1).GetAsync(10, source.Token);
            await context.Editions.Received(preferences ? 1 : 0).GetAsync(20, source.Token);
            await context.Wishlists.Received(1).GetByUser(42, source.Token);
            await context.Wishlists.Received(existing ? 0 : 1).AddAsync(saved, source.Token);
            await context.Wishlists.Received(1).Save(source.Token);
        }

        [Theory]
        [InlineData("user")]
        [InlineData("book")]
        [InlineData("edition")]
        [InlineData("unrelated-edition")]
        public async Task Handle_WhenRequiredEntityMissingOrUnrelated_DoesNotReadOrSaveWishlist(string missing)
        {
            //Arrange
            var context = new WishlistCommandTestContext();
            if (missing == "user") context.Users.GetAsync(42, Arg.Any<CancellationToken>()).Returns((User?)null);
            if (missing == "book") context.Books.GetAsync(10, Arg.Any<CancellationToken>()).Returns((Book?)null);
            if (missing == "edition")
                context.Editions.GetAsync(20, Arg.Any<CancellationToken>()).Returns((BookEdition?)null);
            if (missing == "unrelated-edition") context.SetEdition(11);
            //Acct
            var result = await context.AddHandler()
                .Handle(new WishlistCommandInput { BookEditionId = 20 }.Add(), default);
            //Assert
            result.Status.Should().Be(missing is "user" or "book"
                ? OperationResultStatus.NotFound
                : OperationResultStatus.Error);
            context.Wishlists.ReceivedCalls().Should().BeEmpty();
            if (missing == "user") context.Books.ReceivedCalls().Should().BeEmpty();
            if (missing is "user" or "book") context.Editions.ReceivedCalls().Should().BeEmpty();
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task Handle_WhenSameBookAndEditionAlreadyPresent_RejectsWithoutMutation(bool edition)
        {
            //Arrange
            var context = new WishlistCommandTestContext();
            var wishlist = context.ExistingWishlist();
            wishlist.Add(10, edition ? 20 : null, null, null);
            var items = wishlist.Items.ToArray();
            var version = wishlist.Version;
            //Acct
            Func<Task> action = () => context.AddHandler().Handle(new WishlistCommandInput
                    { BookEditionId = edition ? 20 : null, MaximumPrice = 200, Condition = BookCondition.New }.Add(),
                default);
            //Assert
            await action.Should().ThrowAsync<InvalidDomainException>();
            wishlist.Items.Should().Equal(items);
            wishlist.Version.Should().Be(version);
            await context.Wishlists.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task Handle_WhenSameBookHasDifferentEditionSelection_AllowsSeparateItem(bool existingEdition)
        {
            //Arrange
            var context = new WishlistCommandTestContext();
            var wishlist = context.ExistingWishlist();
            wishlist.Add(10, existingEdition ? 20 : null, null, null);
            var version = wishlist.Version;
            //Acct
            var result = await context.AddHandler().Handle(new WishlistCommandInput
                { BookEditionId = existingEdition ? null : 20 }.Add(), default);
            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            wishlist.Items.Should().HaveCount(3);
            wishlist.Version.Should().Be(version + 1);
            wishlist.Items.Where(item => item.BookId == 10).Select(item => item.BookEditionId)
                .Should().BeEquivalentTo(new long?[] { null, 20 });
        }

        public static IEnumerable<object[]> DomainInvalidCommands() =>
            AddWishlistItemCommandValidatorTests.InvalidCommands()
                .Where(row => (string)row[1] is "MaximumPrice" or "WorstAcceptableCondition");

        [Theory]
        [MemberData(nameof(DomainInvalidCommands))]
        public async Task Handle_WhenDomainRejects_PreservesWishlist(AddWishlistItemCommand command, string property)
        {
            //Arrange
            var context = new WishlistCommandTestContext();
            var wishlist = context.ExistingWishlist();
            var items = wishlist.Items.ToArray();
            var version = wishlist.Version;
            //Acct
            Func<Task> action = () => context.AddHandler().Handle(command, default);
            //Assert
            await action.Should().ThrowAsync<InvalidDomainException>("{0} is invalid", property);
            wishlist.Items.Should().Equal(items);
            wishlist.Version.Should().Be(version);
            await context.Wishlists.DidNotReceive().AddAsync(Arg.Any<Wishlist>(), Arg.Any<CancellationToken>());
            await context.Wishlists.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Theory]
        [InlineData("initial")]
        [InlineData("user")]
        [InlineData("book")]
        [InlineData("edition")]
        [InlineData("wishlist")]
        [InlineData("add")]
        public async Task Handle_WhenCanceled_StopsBeforeFurtherWork(string stage)
        {
            //Arrange
            var context = new WishlistCommandTestContext();
            using var source = new CancellationTokenSource();
            Wishlist? wishlist = stage == "add" ? null : context.ExistingWishlist();
            var version = wishlist?.Version;
            if (stage == "initial") source.Cancel();
            if (stage == "user")
                context.Users.GetAsync(42, source.Token).Returns(call =>
                {
                    source.Cancel();
                    return Task.FromResult<User?>(null);
                });
            if (stage == "book")
                context.Books.GetAsync(10, source.Token).Returns(call =>
                {
                    source.Cancel();
                    return Task.FromResult<Book?>(null);
                });
            if (stage == "edition")
                context.Editions.GetAsync(20, source.Token).Returns(call =>
                {
                    source.Cancel();
                    return Task.FromResult<BookEdition?>(null);
                });
            if (stage == "wishlist")
                context.Wishlists.GetByUser(42, source.Token).Returns(call =>
                {
                    source.Cancel();
                    return Task.FromResult(wishlist);
                });
            if (stage == "add")
                context.Wishlists.AddAsync(Arg.Any<Wishlist>(), source.Token).Returns(call =>
                {
                    source.Cancel();
                    return Task.CompletedTask;
                });
            //Acct
            Func<Task> action = () =>
                context.AddHandler().Handle(new WishlistCommandInput { BookEditionId = 20 }.Add(), source.Token);
            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            if (wishlist != null) wishlist.Version.Should().Be(version);
            await context.Wishlists.DidNotReceive().Save(Arg.Any<CancellationToken>());
            if (stage is "initial" or "user") context.Books.ReceivedCalls().Should().BeEmpty();
            if (stage is "initial" or "user" or "book") context.Editions.ReceivedCalls().Should().BeEmpty();
            if (stage is "initial" or "user" or "book" or "edition")
                context.Wishlists.ReceivedCalls().Should().BeEmpty();
        }

        [Theory]
        [InlineData("user")]
        [InlineData("book")]
        [InlineData("edition")]
        [InlineData("wishlist")]
        [InlineData("add")]
        [InlineData("save-new")]
        [InlineData("save-existing")]
        public async Task Handle_WhenRepositoryFails_PropagatesOriginalFailure(string stage)
        {
            //Arrange
            var context = new WishlistCommandTestContext();
            if (stage == "save-existing") context.ExistingWishlist();
            var failure = new InvalidOperationException("Persistence failure");
            if (stage == "user")
                context.Users.GetAsync(42, Arg.Any<CancellationToken>()).Returns(Task.FromException<User?>(failure));
            if (stage == "book")
                context.Books.GetAsync(10, Arg.Any<CancellationToken>()).Returns(Task.FromException<Book?>(failure));
            if (stage == "edition")
                context.Editions.GetAsync(20, Arg.Any<CancellationToken>())
                    .Returns(Task.FromException<BookEdition?>(failure));
            if (stage == "wishlist")
                context.Wishlists.GetByUser(42, Arg.Any<CancellationToken>())
                    .Returns(Task.FromException<Wishlist?>(failure));
            if (stage == "add")
                context.Wishlists.AddAsync(Arg.Any<Wishlist>(), Arg.Any<CancellationToken>())
                    .Returns(Task.FromException(failure));
            if (stage.StartsWith("save", StringComparison.Ordinal))
                context.Wishlists.Save(Arg.Any<CancellationToken>()).Returns(Task.FromException<long>(failure));
            //Acct
            Func<Task> action = () =>
                context.AddHandler().Handle(new WishlistCommandInput { BookEditionId = 20 }.Add(), default);
            //Assert
            var error = await action.Should().ThrowExactlyAsync<InvalidOperationException>();
            error.Which.Should().BeSameAs(failure);
            if (!stage.StartsWith("save", StringComparison.Ordinal))
                await context.Wishlists.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }
    }
}