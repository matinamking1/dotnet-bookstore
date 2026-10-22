using Common.Application;
using Common.Domain.Exceptions;
using FluentAssertions;
using NSubstitute;
using Shop.Application.Geography.States.Create;
using Shop.Domain.Geography.States;
using Test.Application.Geography.States.Support;

namespace Test.Application.Geography.States.Create
{
    public class CreateStateCommandHandlerTests
    {
        [Theory]
        [MemberData(nameof(CreateStateCommandValidatorTests.ValidCommands),
            MemberType = typeof(CreateStateCommandValidatorTests))]
        public async Task Handle_WhenValid_SavesNormalizedName(CreateStateCommand command)
        {
            //Arrange
            var context = new StateCommandTestContext();
            State? state = null;
            context.States.When(repository => repository.Add(Arg.Any<State>())).Do(call => state = call.Arg<State>());
            using var source = new CancellationTokenSource();

            //Acct
            var result = await context.CreateHandler().Handle(command, source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            var saved = state ?? throw new InvalidOperationException("State not saved.");
            saved.Name.Should().Be(command.Name.Trim());
            context.States.Received(1).Add(saved);
            await context.States.Received(1).Save(source.Token);
        }

        public static IEnumerable<object[]> InvalidNames() =>
            CreateStateCommandValidatorTests.InvalidCommands().Where(row => (string)row[1] == "Name");

        [Theory]
        [MemberData(nameof(InvalidNames))]
        public async Task Handle_WhenNameInvalid_RejectsWithoutSaving(CreateStateCommand command, string property)
        {
            //Arrange
            var context = new StateCommandTestContext();


            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(command, default);

            //Assert
            await action.Should().ThrowAsync<InvalidDomainException>("{0} is invalid", property);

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
            Func<Task> action = () => context.CreateHandler().Handle(new StateCommandInput().Create(), source.Token);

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

            var failure = new InvalidOperationException("Persistence failure");
            if (duringSave)
                context.States.Save(Arg.Any<CancellationToken>()).Returns(Task.FromException<long>(failure));
            else context.States.When(repository => repository.Add(Arg.Any<State>())).Do(_ => throw failure);

            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(new StateCommandInput().Create(), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<InvalidOperationException>();
            error.Which.Should().BeSameAs(failure);
            if (!duringSave) await context.States.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenCanceledDuringAdd_DoesNotSave()
        {
            //Arrange
            var context = new StateCommandTestContext();
            using var source = new CancellationTokenSource();
            context.States.When(repository => repository.Add(Arg.Any<State>())).Do(_ => source.Cancel());

            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(new StateCommandInput().Create(), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            await context.States.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }
    }
}