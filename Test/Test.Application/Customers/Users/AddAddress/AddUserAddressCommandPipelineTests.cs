using Common.Application;
using Common.Application.Validation;
using FluentAssertions;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Shop.Application.Customers.Users.AddAddress;
using Test.Application.Customers.Users.Support;

namespace Test.Application.Customers.Users.AddAddress
{
    public class AddUserAddressCommandPipelineTests
    {
        [Theory]
        [MemberData(nameof(AddUserAddressCommandValidatorTests.ValidCommands),
            MemberType = typeof(AddUserAddressCommandValidatorTests))]
        public async Task Send_WhenValid_ExecutesValidatedHandlerAndSaves(AddUserAddressCommand command)
        {
            //Arrange
            var context = new UserCommandTestContext();
            var user = context.ExistingUser(false);
            var version = user.Version;
            using var source = new CancellationTokenSource();
            using var provider = context.Provider();
            using var scope = provider.CreateScope();

            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>().Send(command, source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            user.Version.Should().Be(version + 1);
            await context.Users.Received(1).Save(source.Token);
        }

        [Theory]
        [MemberData(nameof(AddUserAddressCommandValidatorTests.InvalidCommands),
            MemberType = typeof(AddUserAddressCommandValidatorTests))]
        public async Task Send_WhenValidationFails_DoesNotHashReadOrWrite(AddUserAddressCommand command,
            string property)
        {
            //Arrange
            var context = new UserCommandTestContext();
            using var provider = context.Provider();
            using var scope = provider.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            //Acct
            Func<Task> action = () => mediator.Send(command);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<InvalidCommandException>();
            error.Which.Errors.Should().Contain(failure => failure.PropertyName == property);
            context.Users.ReceivedCalls().Should().BeEmpty();
            context.Hasher.ReceivedCalls().Should().BeEmpty();
            context.Domain.ReceivedCalls().Should().BeEmpty();
            context.Files.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public async Task Send_WhenUserIsMissing_ReturnsNotFoundWithoutSaving()
        {
            //Arrange
            var context = new UserCommandTestContext();
            using var provider = context.Provider();
            using var scope = provider.CreateScope();

            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>().Send(context.AddAddress());

            //Assert
            result.Status.Should().Be(OperationResultStatus.NotFound);
            await context.Users.DidNotReceiveWithAnyArgs().Save(default);
        }
    }
}