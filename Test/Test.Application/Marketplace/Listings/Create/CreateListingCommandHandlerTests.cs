using Common.Application;
using Common.Domain.Exceptions;
using FluentAssertions;
using NSubstitute;
using Shop.Application.Marketplace.Listings.Create;
using Shop.Domain.Marketplace.Listings;
using Shop.Domain.Marketplace.Sellers;
using Shop.Domain.Marketplace.Sellers.Enums;
using Shop.Domain.Catalog.Editions;
using Test.Application.Marketplace.Listings.Support;

namespace Test.Application.Marketplace.Listings.Create
{
    public class CreateListingCommandHandlerTests
    {
        [Theory]
        [MemberData(nameof(CreateListingCommandValidatorTests.ValidCommands),
            MemberType = typeof(CreateListingCommandValidatorTests))]
        public async Task Handle_WhenValid_SavesAllDetailsAndUpdatesVersion(CreateListingCommand command)
        {
            //Arrange
            var context = new ListingCommandTestContext();
            Listing? listing = null;
            context.Listings.AddAsync(Arg.Do<Listing>(added => listing = added), Arg.Any<CancellationToken>())
                .Returns(Task.CompletedTask);
            var sellerVersion = context.Seller.Version;
            using var source = new CancellationTokenSource();

            //Acct
            var result = await context.CreateHandler().Handle(command, source.Token);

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
            saved.Version.Should().Be(1);
            saved.SalePrice.Should().Be(decimal.Round(command.Price * (100 - (command.DiscountPercentage ?? 0)) / 100m,
                2, MidpointRounding.AwayFromZero));
            context.Seller.Version.Should().Be(sellerVersion + 1);
            await context.Sellers.Received(1).GetTracking(42, source.Token);
            await context.Editions.Received(1).GetAsync(20, source.Token);
            await context.Listings.Received(1).AddAsync(saved, source.Token);
            await context.Listings.Received(1).Save(source.Token);
        }

        public static IEnumerable<object[]> DomainInvalidCommands() => CreateListingCommandValidatorTests
            .InvalidCommands()
            .Where(row => (string)row[1] is not "SellerId" and not "BookEditionId" and not "ListingId");

        [Theory]
        [MemberData(nameof(DomainInvalidCommands))]
        public async Task Handle_WhenDomainRejects_DoesNotSaveOrChangeExistingState(CreateListingCommand command,
            string property)
        {
            //Arrange
            var context = new ListingCommandTestContext();

            var sellerVersion = context.Seller.Version;

            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(command, default);

            //Assert
            await action.Should().ThrowAsync<InvalidDomainException>("{0} is invalid", property);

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
            Func<Task> action = () => context.CreateHandler().Handle(new ListingCommandInput().Create(), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            context.Listings.ReceivedCalls().Should().BeEmpty();
            context.Sellers.ReceivedCalls().Should().BeEmpty();
            context.Editions.ReceivedCalls().Should().BeEmpty();
        }

        [Theory]
        [InlineData("seller")]
        [InlineData("edition")]
        [InlineData("add")]
        [InlineData("save")]
        public async Task Handle_WhenRepositoryFails_PropagatesOriginalFailure(string stage)
        {
            //Arrange
            var context = new ListingCommandTestContext();

            var failure = new InvalidOperationException("Persistence failure");
            if (stage == "seller")
                context.Sellers.GetTracking(42, Arg.Any<CancellationToken>())
                    .Returns(Task.FromException<Seller?>(failure));
            if (stage == "edition")
                context.Editions.GetAsync(20, Arg.Any<CancellationToken>())
                    .Returns(Task.FromException<BookEdition?>(failure));
            if (stage == "add")
                context.Listings.AddAsync(Arg.Any<Listing>(), Arg.Any<CancellationToken>())
                    .Returns(Task.FromException(failure));
            if (stage == "save")
                context.Listings.Save(Arg.Any<CancellationToken>()).Returns(Task.FromException<long>(failure));

            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(new ListingCommandInput().Create(), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<InvalidOperationException>();
            error.Which.Should().BeSameAs(failure);
            if (stage != "save") await context.Listings.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Theory]
        [InlineData("seller")]
        [InlineData("edition")]
        public async Task Handle_WhenEntityMissing_ReturnsNotFoundWithoutMutation(string missing)
        {
            //Arrange
            var context = new ListingCommandTestContext();
            var version = context.Seller.Version;
            if (missing == "seller")
                context.Sellers.GetTracking(42, Arg.Any<CancellationToken>()).Returns((Seller?)null);
            else context.Editions.GetAsync(20, Arg.Any<CancellationToken>()).Returns((BookEdition?)null);

            //Acct
            var result = await context.CreateHandler().Handle(new ListingCommandInput().Create(), default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.NotFound);
            context.Seller.Version.Should().Be(version);
            context.Listings.ReceivedCalls().Should().BeEmpty();
            if (missing == "seller") context.Editions.ReceivedCalls().Should().BeEmpty();
        }

        [Theory]
        [InlineData(SellerStatus.Now)]
        [InlineData(SellerStatus.Rejected)]
        [InlineData(SellerStatus.InActive)]
        public async Task Handle_WhenSellerNotAccepted_DoesNotCreateListing(SellerStatus status)
        {
            //Arrange
            var context = new ListingCommandTestContext();
            context.Seller.ChangeStatus(status);
            var version = context.Seller.Version;

            //Acct
            var result = await context.CreateHandler().Handle(new ListingCommandInput().Create(), default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Error);
            context.Seller.Version.Should().Be(version);
            context.Listings.ReceivedCalls().Should().BeEmpty();
        }

        [Theory]
        [InlineData("seller")]
        [InlineData("edition")]
        [InlineData("add")]
        public async Task Handle_WhenCanceledDuringIo_DoesNotSave(string stage)
        {
            //Arrange
            var context = new ListingCommandTestContext();
            var version = context.Seller.Version;
            using var source = new CancellationTokenSource();
            if (stage == "seller")
                context.Sellers.GetTracking(42, source.Token).Returns(_ =>
                {
                    source.Cancel();
                    return Task.FromResult<Seller?>(context.Seller);
                });
            if (stage == "edition")
                context.Editions.GetAsync(20, source.Token).Returns(_ =>
                {
                    source.Cancel();
                    return Task.FromResult<BookEdition?>(null);
                });
            if (stage == "add")
                context.Listings.AddAsync(Arg.Any<Listing>(), source.Token).Returns(_ =>
                {
                    source.Cancel();
                    return Task.CompletedTask;
                });

            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(new ListingCommandInput().Create(), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            await context.Listings.DidNotReceive().Save(Arg.Any<CancellationToken>());
            if (stage != "add") context.Seller.Version.Should().Be(version);
            if (stage == "seller") context.Editions.ReceivedCalls().Should().BeEmpty();
        }
    }
}