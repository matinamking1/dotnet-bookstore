using Common.Application;
using Common.Application.Validation;
using Common.Domain.Exceptions;
using FluentAssertions;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Shop.Application.Geography.Cities.Create;
using Shop.Domain.Geography.Cities;
using Test.Application.Geography.Cities.Support;

namespace Test.Application.Geography.Cities.Create
{
    public class CreateCityCommandPipelineTests
    {
        [Theory]
        [MemberData(nameof(CreateCityCommandValidatorTests.InvalidCommands),
            MemberType = typeof(CreateCityCommandValidatorTests))]
        public async Task Send_WhenInvalid_RejectsBeforeDependencies(CreateCityCommand command, string property)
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
        [MemberData(nameof(CreateCityCommandValidatorTests.ValidCommands),
            MemberType = typeof(CreateCityCommandValidatorTests))]
        public async Task Send_WhenValid_ExecutesHandlerAndSaves(CreateCityCommand command)
        {
            //Arrange
            var context = new CityCommandTestContext();
            City? city = null;
            context.Cities.When(repository => repository.Add(Arg.Any<City>())).Do(call => city = call.Arg<City>());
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
            context.Domain.Received(1).CityIsValidForState(command.StateId, command.Name.Trim(), 0);
            await context.Cities.Received(1).Save(source.Token);
        }

        [Fact]
        public async Task Send_WhenDomainRejects_DoesNotSave()
        {
            //Arrange
            var context = new CityCommandTestContext();

            context.Domain.CityIsValidForState(2, "Tehran", 0).Returns(false);
            using var provider = context.Provider();
            using var scope = provider.CreateScope();
            //Acct
            Func<Task> action = () =>
                scope.ServiceProvider.GetRequiredService<IMediator>().Send(new CityCommandInput().Create());
            //Assert
            await action.Should().ThrowAsync<InvalidDomainException>();
            await context.Cities.DidNotReceive().Save(Arg.Any<CancellationToken>());
        }
    }
}