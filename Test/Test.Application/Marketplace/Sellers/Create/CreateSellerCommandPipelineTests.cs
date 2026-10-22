using Common.Application;
using Common.Application.Validation;
using FluentAssertions;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Shop.Application.Marketplace.Sellers.Create;
using Shop.Domain.Marketplace.Sellers;
using Test.Application.Marketplace.Sellers.Support;

namespace Test.Application.Marketplace.Sellers.Create
{
    public class CreateSellerCommandPipelineTests
    {
        [Theory]
        [MemberData(nameof(CreateSellerCommandValidatorTests.InvalidCommands),
            MemberType = typeof(CreateSellerCommandValidatorTests))]
        public async Task Send_WhenInvalid_RejectsBeforeDependencies(CreateSellerCommand command, string property)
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
        [MemberData(nameof(CreateSellerCommandValidatorTests.ValidCommands),
            MemberType = typeof(CreateSellerCommandValidatorTests))]
        public async Task Send_WhenValid_ExecutesHandlerAndSaves(CreateSellerCommand command)
        {
            //Arrange
            var context = new SellerCommandTestContext();
            Seller? seller = null;
            context.Sellers.When(repository => repository.Add(Arg.Any<Seller>()))
                .Do(call => seller = call.Arg<Seller>());
            using var provider = context.Provider();
            using var scope = provider.CreateScope();
            using var source = new CancellationTokenSource();

            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>().Send(command, source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            var saved = seller ?? throw new InvalidOperationException("Seller not saved.");
            saved.ShopName.Should().Be(command.ShopName.Trim());
            saved.NationalCode.Should().Be(command.NationalCode);
            saved.UserId.Should().Be(command.UserId);
            await context.Sellers.Received(1).Save(source.Token);
        }
    }
}