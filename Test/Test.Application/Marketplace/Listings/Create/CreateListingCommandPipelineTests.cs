using Common.Application;
using Common.Application.Validation;
using FluentAssertions;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Shop.Application.Marketplace.Listings.Create;
using Shop.Domain.Marketplace.Listings;
using Test.Application.Marketplace.Listings.Support;

namespace Test.Application.Marketplace.Listings.Create
{
    public class CreateListingCommandPipelineTests
    {
        [Theory]
        [MemberData(nameof(CreateListingCommandValidatorTests.InvalidCommands),
            MemberType = typeof(CreateListingCommandValidatorTests))]
        public async Task Send_WhenInvalid_RejectsBeforeRepositories(CreateListingCommand command, string property)
        {
            //Arrange
            var context = new ListingCommandTestContext();
            using var provider = context.Provider();
            using var scope = provider.CreateScope();

            //Acct
            Func<Task> action = () => scope.ServiceProvider.GetRequiredService<IMediator>().Send(command);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<InvalidCommandException>();
            error.Which.Errors.Should().Contain(failure => failure.PropertyName == property);
            context.Listings.ReceivedCalls().Should().BeEmpty();
            context.Sellers.ReceivedCalls().Should().BeEmpty();
            context.Editions.ReceivedCalls().Should().BeEmpty();
        }

        [Theory]
        [MemberData(nameof(CreateListingCommandValidatorTests.ValidCommands),
            MemberType = typeof(CreateListingCommandValidatorTests))]
        public async Task Send_WhenValid_SavesListing(CreateListingCommand command)
        {
            //Arrange
            var context = new ListingCommandTestContext();
            Listing? listing = null;
            context.Listings.AddAsync(Arg.Do<Listing>(added => listing = added), Arg.Any<CancellationToken>())
                .Returns(Task.CompletedTask);
            using var provider = context.Provider();
            using var scope = provider.CreateScope();
            using var source = new CancellationTokenSource();

            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>().Send(command, source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            var saved = listing ?? throw new InvalidOperationException("Listing not saved.");
            saved.Price.Should().Be(command.Price);
            saved.Count.Should().Be(command.Count);
            saved.Condition.Should().Be(command.Condition);
            saved.ConditionDescription.Should().Be(command.ConditionDescription.Trim());
            saved.ActualImageName.Should().Be(command.ActualImageName?.Trim());
            await context.Listings.Received(1).Save(source.Token);
        }
    }
}