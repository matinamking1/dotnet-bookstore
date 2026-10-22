using Common.Application;
using Common.Application.Validation;
using Common.Domain.Exceptions;
using FluentAssertions;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Shop.Application.Geography.Cities.Edit;
using Shop.Domain.Geography.Cities;
using Test.Application.Geography.Cities.Support;

namespace Test.Application.Geography.Cities.Edit
{
    public class EditCityCommandPipelineTests
    {
        [Theory]
        [MemberData(nameof(EditCityCommandValidatorTests.InvalidCommands),
            MemberType = typeof(EditCityCommandValidatorTests))]
        public async Task Send_WhenInvalid_RejectsBeforeDependencies(EditCityCommand command, string property)
        {
            //Arrange
            var context = new CityCommandTestContext();
            using var provider = context.Provider();
            using var scope = provider.CreateScope();
            //Acct
            Func<Task> action = () => scope.ServiceProvider.GetRequiredService<IMediator>().Send(command);
            //Assert
            var error = await action.Should().ThrowExactlyAsync<InvalidCommandException>();
            error.Which.Errors.Should().Contain(failure => failure.PropertyName == property);
            context.Cities.ReceivedCalls().Should().BeEmpty();
            context.Domain.ReceivedCalls().Should().BeEmpty();
        }

        [Theory]
        [MemberData(nameof(EditCityCommandValidatorTests.ValidCommands),
            MemberType = typeof(EditCityCommandValidatorTests))]
        public async Task Send_WhenValid_ExecutesHandlerAndSaves(EditCityCommand command)
        {
            //Arrange
            var context = new CityCommandTestContext();
            var city = context.ExistingCity(command.CityId);
            context.Cities.GetTracking(command.CityId, Arg.Any<CancellationToken>()).Returns(city);
            using var provider = context.Provider();
            using var scope = provider.CreateScope();
            using var source = new CancellationTokenSource();
            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>().Send(command, source.Token);
            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            var saved = city ?? throw new InvalidOperationException("City not saved.");
            saved.Name.Should().Be(command.Name.Trim());
            saved.StateId.Should().Be(command.StateId);
            context.Domain.Received(1).CityIsValidForState(command.StateId, command.Name.Trim(), command.CityId);
            await context.Cities.Received(1).Save(source.Token);
        }

        [Fact]
        public async Task Send_WhenDomainRejects_DoesNotSave()
        {
            //Arrange
            var context = new CityCommandTestContext();
            context.ExistingCity();
            context.Domain.CityIsValidForState(2, "Tehran", 42).Returns(false);
            using var provider = context.Provider();
            using var scope = provider.CreateScope();
            //Acct
            Func<Task> action = () =>
                scope.ServiceProvider.GetRequiredService<IMediator>().Send(new CityCommandInput().Edit());
            //Assert
            await action.Should().ThrowAsync<InvalidDomainException>();
            await context.Cities.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }
    }
}