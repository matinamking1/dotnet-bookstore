using Common.Application;
using Common.Domain.Exceptions;
using FluentAssertions;
using NSubstitute;
using Shop.Application.Geography.States.Edit;
using Shop.Domain.Geography.States;
using Test.Application.Geography.States.Support;

namespace Test.Application.Geography.States.Edit
{
    public class EditStateCommandHandlerTests
    {
        [Theory]
        [MemberData(nameof(EditStateCommandValidatorTests.ValidCommands),
            MemberType = typeof(EditStateCommandValidatorTests))]
        public async Task Handle_WhenValid_SavesNormalizedName(EditStateCommand command)
        {
            //Arrange
            var context = new StateCommandTestContext();
            var state = context.ExistingState(command.StateId);
            using var source = new CancellationTokenSource();

            //Acct
            var result = await context.EditHandler().Handle(command, source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            var saved = state ?? throw new InvalidOperationException("State not saved.");
            saved.Name.Should().Be(command.Name.Trim());
            saved.Id.Should().Be(command.StateId);
            await context.States.Received(1).GetTracking(command.StateId, source.Token);
            context.States.DidNotReceive().Add(Arg.Any<State>());
            await context.States.Received(1).Save(source.Token);
        }

        public static IEnumerable<object[]> InvalidNames() =>
            EditStateCommandValidatorTests.InvalidCommands().Where(row => (string)row[1] == "Name");

        [Theory]
        [MemberData(nameof(InvalidNames))]
        public async Task Handle_WhenNameInvalid_RejectsWithoutSaving(EditStateCommand command, string property)
        {
            //Arrange
            var context = new StateCommandTestContext();
            var state = context.ExistingState();

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(command, default);

            //Assert
            await action.Should().ThrowAsync<InvalidDomainException>("{0} is invalid", property);
            state.Name.Should().Be("Original");
            state.Id.Should().Be(42);
            context.States.DidNotReceive().Add(Arg.Any<State>());
            await context.States.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenCanceledInitially_DoesNotCallRepository()
        {
            //Arrange
            var context = new StateCommandTestContext();
            using var source = new CancellationTokenSource();
            source.Cancel();

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(new StateCommandInput().Edit(), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            context.States.ReceivedCalls().Should().BeEmpty();
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task Handle_WhenRepositoryFails_PropagatesOriginalFailure(bool duringSave)
        {
            //Arrange
            var context = new StateCommandTestContext();
            var state = context.ExistingState();
            var failure = new InvalidOperationException("Persistence failure");
            if (duringSave)
                context.States.Save(Arg.Any<CancellationToken>()).Returns(Task.FromException<long>(failure));
            else
                context.States.GetTracking(42, Arg.Any<CancellationToken>())
                    .Returns(Task.FromException<State?>(failure));

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(new StateCommandInput().Edit(), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<InvalidOperationException>();
            error.Which.Should().BeSameAs(failure);
            if (!duringSave) await context.States.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenStateMissing_ReturnsNotFoundWithoutSaving()
        {
            //Arrange
            var context = new StateCommandTestContext();

            //Acct
            var result = await context.EditHandler().Handle(new StateCommandInput().Edit(), default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.NotFound);
            context.States.DidNotReceive().Add(Arg.Any<State>());
            await context.States.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task Handle_WhenCanceledDuringRead_DoesNotMutateOrSave(bool found)
        {
            //Arrange
            var context = new StateCommandTestContext();
            var state = context.ExistingState();
            using var source = new CancellationTokenSource();
            context.States.GetTracking(42, source.Token).Returns(_ =>
            {
                source.Cancel();
                return Task.FromResult<State?>(found ? state : null);
            });

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(new StateCommandInput().Edit(), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            state.Name.Should().Be("Original");
            await context.States.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenNameUnchanged_AllowsEditAndSaves()
        {
            //Arrange
            var context = new StateCommandTestContext();
            var state = context.ExistingState();

            //Acct
            var result = await context.EditHandler().Handle(new EditStateCommand(" Original ", 42), default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            state.Name.Should().Be("Original");
            state.Id.Should().Be(42);
            await context.States.Received(1).Save(default);
        }
    }
}