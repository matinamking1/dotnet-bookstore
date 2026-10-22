using Common.Application;
using Common.Domain.Exceptions;
using FluentAssertions;
using NSubstitute;
using Shop.Application.Geography.Cities.Edit;
using Shop.Domain.Geography.Cities;
using Test.Application.Geography.Cities.Support;

namespace Test.Application.Geography.Cities.Edit
{
    public class EditCityCommandHandlerTests
    {
        [Theory]
        [MemberData(nameof(EditCityCommandValidatorTests.ValidCommands),
            MemberType = typeof(EditCityCommandValidatorTests))]
        public async Task Handle_WhenValid_StoresNormalizedDetails(EditCityCommand command)
        {
            //Arrange
            var context = new CityCommandTestContext();
            var city = context.ExistingCity(command.CityId);
            using var source = new CancellationTokenSource();
            //Acct
            var result = await context.EditHandler().Handle(command, source.Token);
            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            var saved = city ?? throw new InvalidOperationException("City not saved.");
            saved.Name.Should().Be(command.Name.Trim());
            saved.StateId.Should().Be(command.StateId);
            context.Domain.Received(1).CityIsValidForState(command.StateId, command.Name.Trim(), command.CityId);
            await context.Cities.Received(1).GetTracking(command.CityId, source.Token);
            context.Cities.DidNotReceive().Add(Arg.Any<City>());
            await context.Cities.Received(1).Save(source.Token);
        }

        public static IEnumerable<object[]> DomainInvalidCommands() =>
            EditCityCommandValidatorTests.InvalidCommands().Where(row => (string)row[1] != "CityId");

        [Theory]
        [MemberData(nameof(DomainInvalidCommands))]
        public async Task Handle_WhenDomainInputInvalid_DoesNotMutateOrSave(EditCityCommand command, string property)
        {
            //Arrange
            var context = new CityCommandTestContext();
            var city = context.ExistingCity();
            //Acct
            Func<Task> action = () => context.EditHandler().Handle(command, default);
            //Assert
            await action.Should().ThrowAsync<InvalidDomainException>("{0} is invalid", property);
            city.Name.Should().Be("Original");
            city.StateId.Should().Be(1);
            context.Domain.ReceivedCalls().Should().BeEmpty();
            context.Cities.DidNotReceive().Add(Arg.Any<City>());
            await context.Cities.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenStateInvalidOrNameDuplicate_PropagatesDomainRejection()
        {
            //Arrange
            var context = new CityCommandTestContext();
            var city = context.ExistingCity();
            context.Domain.CityIsValidForState(2, "Tehran", 42).Returns(false);
            //Acct
            Func<Task> action = () => context.EditHandler().Handle(new CityCommandInput().Edit(), default);
            //Assert
            await action.Should().ThrowAsync<InvalidDomainException>();
            city.Name.Should().Be("Original");
            city.StateId.Should().Be(1);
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
            Func<Task> action = () => context.EditHandler().Handle(new CityCommandInput().Edit(), source.Token);
            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            context.Cities.ReceivedCalls().Should().BeEmpty();
            context.Domain.ReceivedCalls().Should().BeEmpty();
        }

        [Theory]
        [InlineData("domain")]
        [InlineData("read")]
        [InlineData("save")]
        public async Task Handle_WhenDependencyFails_PropagatesOriginalException(string stage)
        {
            //Arrange
            var context = new CityCommandTestContext();
            var city = context.ExistingCity();
            var failure = new InvalidOperationException("Dependency failure");
            if (stage == "domain") context.Domain.CityIsValidForState(2, "Tehran", 42).Returns(_ => throw failure);
            if (stage == "read")
                context.Cities.GetTracking(42, Arg.Any<CancellationToken>())
                    .Returns(Task.FromException<City?>(failure));
            if (stage == "save")
                context.Cities.Save(Arg.Any<CancellationToken>()).Returns(Task.FromException<long>(failure));
            //Acct
            Func<Task> action = () => context.EditHandler().Handle(new CityCommandInput().Edit(), default);
            //Assert
            var error = await action.Should().ThrowExactlyAsync<InvalidOperationException>();
            error.Which.Should().BeSameAs(failure);
            if (stage != "save") await context.Cities.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenCityMissing_ReturnsNotFound()
        {
            //Arrange
            var context = new CityCommandTestContext();
            //Acct
            var result = await context.EditHandler().Handle(new CityCommandInput().Edit(), default);
            //Assert
            result.Status.Should().Be(OperationResultStatus.NotFound);
            context.Domain.ReceivedCalls().Should().BeEmpty();
            await context.Cities.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenCanceledDuringRead_PreservesDetails()
        {
            //Arrange
            var context = new CityCommandTestContext();
            var city = context.ExistingCity();
            using var source = new CancellationTokenSource();
            context.Cities.GetTracking(42, source.Token).Returns(_ =>
            {
                source.Cancel();
                return Task.FromResult<City?>(city);
            });
            //Acct
            Func<Task> action = () => context.EditHandler().Handle(new CityCommandInput().Edit(), source.Token);
            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            city.Name.Should().Be("Original");
            city.StateId.Should().Be(1);
            context.Domain.ReceivedCalls().Should().BeEmpty();
            await context.Cities.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenKeepingOwnName_ExcludesOwnIdFromDuplicateCheck()
        {
            //Arrange
            var context = new CityCommandTestContext();
            var city = context.ExistingCity();
            context.Domain.CityIsValidForState(1, "Original", 0).Returns(false);
            context.Domain.CityIsValidForState(1, "Original", 42).Returns(true);
            //Acct
            var result = await context.EditHandler().Handle(new EditCityCommand("Original", 1, 42), default);
            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            context.Domain.Received(1).CityIsValidForState(1, "Original", 42);
            context.Domain.DidNotReceive().CityIsValidForState(1, "Original", 0);
            city.Name.Should().Be("Original");
        }
    }
}