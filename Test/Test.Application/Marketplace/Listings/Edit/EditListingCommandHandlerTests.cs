using Common.Application;
using Common.Domain.Exceptions;
using FluentAssertions;
using NSubstitute;
using Shop.Application.Marketplace.Listings.Edit;
using Shop.Domain.Marketplace.Listings;
using Shop.Domain.Marketplace.Listings.Exceptions;
using Test.Application.Marketplace.Listings.Support;

namespace Test.Application.Marketplace.Listings.Edit
{
    public class EditListingCommandHandlerTests
    {
        [Theory]
        [MemberData(nameof(EditListingCommandValidatorTests.ValidCommands),
            MemberType = typeof(EditListingCommandValidatorTests))]
        public async Task Handle_WhenValid_SavesAllDetailsAndUpdatesVersion(EditListingCommand command)
        {
            //Arrange
            var context = new ListingCommandTestContext();
            var listing = context.ExistingListing();
            var version = listing.Version;
            var sellerVersion = context.Seller.Version;
            using var source = new CancellationTokenSource();

            //Acct
            var result = await context.EditHandler().Handle(command, source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            var saved = listing ?? throw new InvalidOperationException("Listing not saved.");
            saved.SellerId.Should().Be(42);
            saved.BookEditionId.Should().Be(20);
            saved.Price.Should().Be(command.Price);
            saved.Count.Should().Be(command.Count);
            saved.DiscountPercentage.Should().Be(command.DiscountPercentage);
            saved.Condition.Should().Be(command.Condition);
            saved.ConditionDescription.Should().Be(command.ConditionDescription.Trim());
            saved.ActualImageName.Should().Be(command.ActualImageName?.Trim());
            saved.IsActive.Should().BeTrue();
            saved.Version.Should().Be(version + 1);
            saved.SalePrice.Should().Be(decimal.Round(command.Price * (100 - (command.DiscountPercentage ?? 0)) / 100m,
                2, MidpointRounding.AwayFromZero));
            context.Seller.Version.Should().Be(sellerVersion);
            await context.Listings.Received(1).GetTracking(84, source.Token);
            await context.Listings.DidNotReceive().AddAsync(Arg.Any<Listing>(), Arg.Any<CancellationToken>());
            await context.Listings.Received(1).Save(source.Token);
        }

        public static IEnumerable<object[]> DomainInvalidCommands() => EditListingCommandValidatorTests
            .InvalidCommands()
            .Where(row => (string)row[1] is not "SellerId" and not "BookEditionId" and not "ListingId");

        [Theory]
        [MemberData(nameof(DomainInvalidCommands))]
        public async Task Handle_WhenDomainRejects_DoesNotSaveOrChangeExistingState(EditListingCommand command,
            string property)
        {
            //Arrange
            var context = new ListingCommandTestContext();
            var listing = context.ExistingListing();
            var version = listing.Version;
            var sellerVersion = context.Seller.Version;

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(command, default);

            //Assert
            await action.Should().ThrowAsync<InvalidDomainException>("{0} is invalid", property);
            listing.Price.Should().Be(20000m);
            listing.Count.Should().Be(5);
            listing.ConditionDescription.Should().Be("Original description");
            listing.ActualImageName.Should().Be("original.jpg");
            listing.Version.Should().Be(version);
            context.Seller.Version.Should().Be(sellerVersion);
            await context.Listings.DidNotReceive().AddAsync(Arg.Any<Listing>(), Arg.Any<CancellationToken>());
            await context.Listings.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenCanceledInitially_DoesNotCallRepositories()
        {
            //Arrange
            var context = new ListingCommandTestContext();
            using var source = new CancellationTokenSource();
            source.Cancel();

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(new ListingCommandInput().Edit(), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            context.Listings.ReceivedCalls().Should().BeEmpty();
            context.Sellers.ReceivedCalls().Should().BeEmpty();
            context.Editions.ReceivedCalls().Should().BeEmpty();
        }

        [Theory]
        [InlineData("read")]
        [InlineData("save")]
        public async Task Handle_WhenRepositoryFails_PropagatesOriginalFailure(string stage)
        {
            //Arrange
            var context = new ListingCommandTestContext();
            var listing = context.ExistingListing();
            var version = listing.Version;
            var failure = new InvalidOperationException("Persistence failure");
            if (stage == "read")
                context.Listings.GetTracking(84, Arg.Any<CancellationToken>())
                    .Returns(Task.FromException<Listing?>(failure));
            if (stage == "save")
                context.Listings.Save(Arg.Any<CancellationToken>()).Returns(Task.FromException<long>(failure));

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(new ListingCommandInput().Edit(), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<InvalidOperationException>();
            error.Which.Should().BeSameAs(failure);
            if (stage != "save") await context.Listings.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task Handle_WhenMissingOrOwnedByAnotherSeller_ReturnsNotFound(bool exists)
        {
            //Arrange
            var context = new ListingCommandTestContext();
            var listing = exists ? context.ExistingListing() : null;
            var version = listing?.Version;

            //Acct
            var result = await context.EditHandler().Handle(new ListingCommandInput { SellerId = 43 }.Edit(), default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.NotFound);
            if (listing != null) listing.Version.Should().Be(version);
            await context.Listings.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Theory]
        [InlineData(-1, false)]
        [InlineData(0, false)]
        [InlineData(1, true)]
        public async Task Handle_WhenReservationExists_UsesRequestTimeToCheckExpiry(int seconds, bool blocked)
        {
            //Arrange
            var context = new ListingCommandTestContext();
            var listing = context.ExistingListing();
            listing.Reserve(9, 2, context.Now.AddMinutes(-1), context.Now.AddSeconds(seconds));
            var version = listing.Version;
            var reservation = listing.Reservations.Single();

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(new ListingCommandInput().Edit(), default);

            //Assert
            if (blocked)
            {
                await action.Should().ThrowExactlyAsync<ListingReservedDomainException>();
                listing.Version.Should().Be(version);
                listing.Price.Should().Be(20000m);
                await context.Listings.DidNotReceive().Save(Arg.Any<CancellationToken>());
            }
            else
            {
                await action.Should().NotThrowAsync();
                listing.Version.Should().Be(version + 1);
                await context.Listings.Received(1).Save(default);
            }

            listing.Reservations.Should().ContainSingle().Which.Should().BeSameAs(reservation);
            context.Time.Received(1).GetUtcNow();
        }

        [Fact]
        public async Task Handle_WhenListingInactive_DoesNotActivateItDuringEdit()
        {
            //Arrange
            var context = new ListingCommandTestContext();
            var listing = context.ExistingListing(false);

            //Acct
            var result = await context.EditHandler().Handle(new ListingCommandInput().Edit(), default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            listing.IsActive.Should().BeFalse();
            listing.Version.Should().Be(1);
        }

        [Fact]
        public async Task Handle_WhenCanceledDuringRead_DoesNotMutate()
        {
            //Arrange
            var context = new ListingCommandTestContext();
            var listing = context.ExistingListing();
            var version = listing.Version;
            using var source = new CancellationTokenSource();
            context.Listings.GetTracking(84, source.Token).Returns(_ =>
            {
                source.Cancel();
                return Task.FromResult<Listing?>(listing);
            });

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(new ListingCommandInput().Edit(), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            listing.Version.Should().Be(version);
            listing.Price.Should().Be(20000m);
            context.Time.DidNotReceive().GetUtcNow();
            await context.Listings.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }
    }
}