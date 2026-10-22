using Common.Application;
using Common.Application.Validation;
using FluentAssertions;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Shop.Application.Marketplace.Sellers.ChangeStatus;
using Test.Application.Marketplace.Sellers.Support;

namespace Test.Application.Marketplace.Sellers.ChangeStatus
{
    public class ChangeSellerStatusCommandPipelineTests
    {
        [Theory]
        [MemberData(nameof(ChangeSellerStatusCommandValidatorTests.InvalidCommands),
            MemberType = typeof(ChangeSellerStatusCommandValidatorTests))]
        public async Task Send_WhenInvalid_RejectsBeforeDependencies(ChangeSellerStatusCommand command, string property)
        {
            //Arrange
            var context = new SellerCommandTestContext();
            using var provider = context.Provider();
            using var scope = provider.CreateScope();

            //Acct
            Func<Task> action = () => scope.ServiceProvider.GetRequiredService<IMediator>().Send(command);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<InvalidCommandException>();
            error.Which.Errors.Should().Contain(failure => failure.PropertyName == property);
            context.Sellers.ReceivedCalls().Should().BeEmpty();
            context.Domain.ReceivedCalls().Should().BeEmpty();
        }

        [Theory]
        [MemberData(nameof(ChangeSellerStatusCommandValidatorTests.ValidCommands),
            MemberType = typeof(ChangeSellerStatusCommandValidatorTests))]
        public async Task Send_WhenValid_ExecutesHandlerAndSaves(ChangeSellerStatusCommand command)
        {
            //Arrange
            var context = new SellerCommandTestContext();
            var seller = context.ExistingSeller(command.SellerId);
            using var provider = context.Provider();
            using var scope = provider.CreateScope();
            using var source = new CancellationTokenSource();

            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>().Send(command, source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            var saved = seller ?? throw new InvalidOperationException("Seller not saved.");
            saved.SellerStatus.Should().Be(command.Status);
            saved.Version.Should().Be(1);
            await context.Sellers.Received(1).Save(source.Token);
        }

        [Fact]
        public async Task Send_WhenSellerMissing_ReturnsNotFound()
        {
            //Arrange
            var context = new SellerCommandTestContext();
            using var provider = context.Provider();
            using var scope = provider.CreateScope();

            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>()
                .Send(new SellerCommandInput().ChangeStatus());

            //Assert
            result.Status.Should().Be(OperationResultStatus.NotFound);
            await context.Sellers.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }
    }
}