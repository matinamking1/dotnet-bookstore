using Common.Application;
using Common.Application.Validation;
using FluentAssertions;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Shop.Application.Customers.Users.Create;
using Test.Application.Customers.Users.Support;

namespace Test.Application.Customers.Users.Create
{
    public class CreateUserCommandPipelineTests
    {
        [Theory]
        [MemberData(nameof(CreateUserCommandValidatorTests.ValidCommands),
            MemberType = typeof(CreateUserCommandValidatorTests))]
        public async Task Send_WhenValid_ExecutesValidatedHandlerAndSaves(CreateUserCommand command)
        {
            //Arrange
            var context = new UserCommandTestContext();
            Shop.Domain.Customers.Users.User? added = null;
            context.Users.When(repository => repository.Add(Arg.Any<Shop.Domain.Customers.Users.User>()))
                .Do(call => added = call.Arg<Shop.Domain.Customers.Users.User>());
            using var source = new CancellationTokenSource();
            using var provider = context.Provider();
            using var scope = provider.CreateScope();

            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>().Send(command, source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            added.Should().NotBeNull();
            added.Should().Match<Shop.Domain.Customers.Users.User>(user => user.Password == "test-password-hash"
                                                                           && user.Email == command.Email.Trim()
                                                                               .ToLowerInvariant());
            context.Hasher.Received(1).Hash(command.Password);
            await context.Users.Received(1).Save(source.Token);
        }

        [Theory]
        [MemberData(nameof(CreateUserCommandValidatorTests.InvalidCommands),
            MemberType = typeof(CreateUserCommandValidatorTests))]
        public async Task Send_WhenValidationFails_DoesNotHashReadOrWrite(CreateUserCommand command, string property)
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
    }
}