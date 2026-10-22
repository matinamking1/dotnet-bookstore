using Common.Application;
using Common.Application.Validation;
using FluentAssertions;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Shop.Application.Geography.States.Edit;
using Shop.Domain.Geography.States;
using Test.Application.Geography.States.Support;

namespace Test.Application.Geography.States.Edit
{
    public class EditStateCommandPipelineTests
    {
        [Theory]
        [MemberData(nameof(EditStateCommandValidatorTests.InvalidCommands),
            MemberType = typeof(EditStateCommandValidatorTests))]
        public async Task Send_WhenInvalid_RejectsBeforeRepository(EditStateCommand command, string property)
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
        [MemberData(nameof(EditStateCommandValidatorTests.ValidCommands),
            MemberType = typeof(EditStateCommandValidatorTests))]
        public async Task Send_WhenValid_ExecutesHandlerAndSaves(EditStateCommand command)
        {
            //Arrange
            var context = new StateCommandTestContext();
            var state = context.ExistingState(command.StateId);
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
            await context.States.Received(1).GetTracking(command.StateId, source.Token);
            context.States.DidNotReceive().Add(Arg.Any<State>());
        }

        [Fact]
        public async Task Send_WhenStateMissing_ReturnsNotFoundWithoutSaving()
        {
            //Arrange
            var context = new StateCommandTestContext();
            using var provider = context.Provider();
            using var scope = provider.CreateScope();

            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>()
                .Send(new StateCommandInput().Edit());

            //Assert
            result.Status.Should().Be(OperationResultStatus.NotFound);
            await context.States.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }
    }
}