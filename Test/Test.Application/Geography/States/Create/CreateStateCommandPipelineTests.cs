using Common.Application;
using Common.Application.Validation;
using FluentAssertions;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Shop.Application.Geography.States.Create;
using Shop.Domain.Geography.States;
using Test.Application.Geography.States.Support;

namespace Test.Application.Geography.States.Create
{
    public class CreateStateCommandPipelineTests
    {
        [Theory]
        [MemberData(nameof(CreateStateCommandValidatorTests.InvalidCommands),
            MemberType = typeof(CreateStateCommandValidatorTests))]
        public async Task Send_WhenInvalid_RejectsBeforeRepository(CreateStateCommand command, string property)
        {
            //Arrange
            var context = new StateCommandTestContext();
            using var provider = context.Provider();
            using var scope = provider.CreateScope();

            //Acct
            Func<Task> action = () => scope.ServiceProvider.GetRequiredService<IMediator>().Send(command);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<InvalidCommandException>();
            error.Which.Errors.Should().Contain(failure => failure.PropertyName == property);
            context.States.ReceivedCalls().Should().BeEmpty();
        }

        [Theory]
        [MemberData(nameof(CreateStateCommandValidatorTests.ValidCommands),
            MemberType = typeof(CreateStateCommandValidatorTests))]
        public async Task Send_WhenValid_ExecutesHandlerAndSaves(CreateStateCommand command)
        {
            //Arrange
            var context = new StateCommandTestContext();
            State? state = null;
            context.States.When(repository => repository.Add(Arg.Any<State>())).Do(call => state = call.Arg<State>());
            using var provider = context.Provider();
            using var scope = provider.CreateScope();
            using var source = new CancellationTokenSource();

            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>().Send(command, source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            var saved = state ?? throw new InvalidOperationException("State not saved.");
            saved.Name.Should().Be(command.Name.Trim());
            await context.States.Received(1).Save(source.Token);
            context.States.Received(1).Add(saved);
        }
    }
}