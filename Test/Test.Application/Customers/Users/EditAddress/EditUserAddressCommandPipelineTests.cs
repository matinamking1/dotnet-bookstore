using Common.Application;
using Common.Application.Validation;
using FluentAssertions;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Shop.Application.Customers.Users.EditAddress;
using Test.Application.Customers.Users.Support;

namespace Test.Application.Customers.Users.EditAddress
{
    public class EditUserAddressCommandPipelineTests
    {
        [Theory]
        [MemberData(nameof(EditUserAddressCommandValidatorTests.ValidCommands),
            MemberType = typeof(EditUserAddressCommandValidatorTests))]
        public async Task Send_WhenValid_ExecutesValidatedHandlerAndSaves(EditUserAddressCommand command)
        {
            //Arrange
            var context = new UserCommandTestContext();
            var user = context.ExistingUser(true);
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
        [MemberData(nameof(EditUserAddressCommandValidatorTests.InvalidCommands),
            MemberType = typeof(EditUserAddressCommandValidatorTests))]
        public async Task Send_WhenValidationFails_DoesNotHashReadOrWrite(EditUserAddressCommand command,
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
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>().Send(context.EditAddress());

            //Assert
            result.Status.Should().Be(OperationResultStatus.NotFound);
            await context.Users.DidNotReceiveWithAnyArgs().Save(default);
        }

        [Fact]
        public async Task Send_WhenAddressIsOutsideUserRoot_DoesNotMutateOrSave()
        {
            //Arrange
            var context = new UserCommandTestContext();
            var user = context.ExistingUser(true);
            var version = user.Version;
            using var provider = context.Provider();
            using var scope = provider.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            //Acct
            Func<Task> action = () => mediator.Send(new AddressCommandInput { Id = 99 }.EditAddress());

            //Assert
            await action.Should().ThrowExactlyAsync<Common.Domain.Exceptions.NullOrEmptyDomainException>();
            user.Version.Should().Be(version);
            user.Addresses.Should().HaveCount(2);
            await context.Users.DidNotReceiveWithAnyArgs().Save(default);
        }
    }
}