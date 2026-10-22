using Common.Application;
using Common.Domain.Exceptions;
using FluentAssertions;
using NSubstitute;
using Shop.Application.Geography.Cities.Create;
using Shop.Domain.Geography.Cities;
using Test.Application.Geography.Cities.Support;

namespace Test.Application.Geography.Cities.Create
{
    public class CreateCityCommandHandlerTests
    {
        [Theory]
        [MemberData(nameof(CreateCityCommandValidatorTests.ValidCommands),
            MemberType = typeof(CreateCityCommandValidatorTests))]
        public async Task Handle_WhenValid_StoresNormalizedDetails(CreateCityCommand command)
        {
            //Arrange
            var context = new CityCommandTestContext();
            City? city = null;
            context.Cities.When(repository => repository.Add(Arg.Any<City>())).Do(call => city = call.Arg<City>());
            using var source = new CancellationTokenSource();
            //Acct
            var result = await context.CreateHandler().Handle(command, source.Token);
            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            var saved = city ?? throw new InvalidOperationException("City not saved.");
            saved.Name.Should().Be(command.Name.Trim());
            saved.StateId.Should().Be(command.StateId);
            context.Domain.Received(1).CityIsValidForState(command.StateId, command.Name.Trim(), 0);
            context.Cities.Received(1).Add(saved);
            await context.Cities.Received(1).Save(source.Token);
        }

        public static IEnumerable<object[]> DomainInvalidCommands() =>
            CreateCityCommandValidatorTests.InvalidCommands().Where(row => (string)row[1] != "CityId");

        [Theory]
        [MemberData(nameof(DomainInvalidCommands))]
        public async Task Handle_WhenDomainInputInvalid_DoesNotMutateOrSave(CreateCityCommand command, string property)
        {
            //Arrange
            var context = new CityCommandTestContext();

            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(command, default);
            //Assert
            await action.Should().ThrowAsync<InvalidDomainException>("{0} is invalid", property);

            context.Domain.ReceivedCalls().Should().BeEmpty();
            context.Cities.DidNotReceive().Add(Arg.Any<City>());
            await context.Cities.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenStateInvalidOrNameDuplicate_PropagatesDomainRejection()
        {
            //Arrange
            var context = new CityCommandTestContext();

            context.Domain.CityIsValidForState(2, "Tehran", 0).Returns(false);
            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(new CityCommandInput().Create(), default);
            //Assert
            await action.Should().ThrowAsync<InvalidDomainException>();

            context.Cities.DidNotReceive().Add(Arg.Any<City>());
            await context.Cities.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenInitiallyCanceled_DoesNotCallDependencies()
        {
            //Arrange
            var context = new CityCommandTestContext();
            using var source = new CancellationTokenSource();
            source.Cancel();
            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(new CityCommandInput().Create(), source.Token);
            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            context.Cities.ReceivedCalls().Should().BeEmpty();
            context.Domain.ReceivedCalls().Should().BeEmpty();
        }

        [Theory]
        [InlineData("domain")]
        [InlineData("add")]
        [InlineData("save")]
        public async Task Handle_WhenDependencyFails_PropagatesOriginalException(string stage)
        {
            //Arrange
            var context = new CityCommandTestContext();

            var failure = new InvalidOperationException("Dependency failure");
            if (stage == "domain") context.Domain.CityIsValidForState(2, "Tehran", 0).Returns(_ => throw failure);
            if (stage == "add")
                context.Cities.When(repository => repository.Add(Arg.Any<City>())).Do(_ => throw failure);
            if (stage == "save")
                context.Cities.Save(Arg.Any<CancellationToken>()).Returns(Task.FromException<long>(failure));
            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(new CityCommandInput().Create(), default);
            //Assert
            var error = await action.Should().ThrowExactlyAsync<InvalidOperationException>();
            error.Which.Should().BeSameAs(failure);
            if (stage != "save") await context.Cities.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenCanceledDuringAdd_DoesNotSave()
        {
            //Arrange
            var context = new CityCommandTestContext();
            using var source = new CancellationTokenSource();
            context.Cities.When(repository => repository.Add(Arg.Any<City>())).Do(_ => source.Cancel());
            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(new CityCommandInput().Create(), source.Token);
            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            await context.Cities.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }
    }
}