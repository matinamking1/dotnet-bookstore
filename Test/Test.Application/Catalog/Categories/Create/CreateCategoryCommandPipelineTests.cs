using Common.Application;
using Common.Application.Validation;
using Common.Domain.Exceptions;
using FluentAssertions;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Shop.Application.Catalog.Categories.Create;
using Shop.Domain.Catalog.Categories;
using Shop.Domain.Shared.ValueObject;
using Test.Application.Catalog.Categories.Support;

namespace Test.Application.Catalog.Categories.Create
{
    public class CreateCategoryCommandPipelineTests
    {
        [Theory]
        [MemberData(nameof(CreateCategoryCommandValidatorTests.ValidCommands),
            MemberType = typeof(CreateCategoryCommandValidatorTests))]
        public async Task Send_WhenCommandPassesValidation_PersistsExpectedState(CreateCategoryCommand command)
        {
            //Arrange
            var context = new CategoryCommandTestContext();

            using var source = new CancellationTokenSource();
            using var provider = context.Provider();
            using var scope = provider.CreateScope();

            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>().Send(command, source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            await context.Categories.Received(1).AddAsync(Arg.Any<Category>(), source.Token);
            await context.Categories.Received(1).Save(source.Token);
        }

        [Theory]
        [MemberData(nameof(CreateCategoryCommandValidatorTests.InvalidCommands),
            MemberType = typeof(CreateCategoryCommandValidatorTests))]
        public async Task Send_WhenValidationFails_DoesNotCallRepositoryOrDomainService(CreateCategoryCommand command,
            string property)
        {
            //Arrange
            var context = new CategoryCommandTestContext();
            using var provider = context.Provider();
            using var scope = provider.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            //Acct
            Func<Task> action = () => mediator.Send(command);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<InvalidCommandException>();
            error.Which.Errors.Should().Contain(failure => failure.PropertyName == property);
            context.Categories.ReceivedCalls().Should().BeEmpty();
            context.Domain.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public async Task Send_WhenValidSlugIsAlreadyUsed_PropagatesDomainErrorWithoutSaving()
        {
            //Arrange
            var context = new CategoryCommandTestContext();

            context.Domain.SlugIsExist(Arg.Any<Slug>()).Returns(true);
            using var provider = context.Provider();
            using var scope = provider.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            //Acct
            Func<Task> action = () => mediator.Send(context.Create());

            //Assert
            await action.Should().ThrowExactlyAsync<SlugIsDuplicateDomainException>();
            await context.Categories.DidNotReceiveWithAnyArgs().Save(default);
        }
    }
}