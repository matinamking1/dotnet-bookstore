using Common.Application;
using Common.Application.Validation;
using Common.Domain.Exceptions;
using FluentAssertions;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Shop.Application.Catalog.Categories.CreateChild;
using Shop.Domain.Catalog.Categories;
using Shop.Domain.Shared.ValueObject;
using Test.Application.Catalog.Categories.Support;

namespace Test.Application.Catalog.Categories.CreateChild
{
    public class CreateChildCategoryCommandPipelineTests
    {
        [Theory]
        [MemberData(nameof(CreateChildCategoryCommandValidatorTests.ValidCommands),
            MemberType = typeof(CreateChildCategoryCommandValidatorTests))]
        public async Task Send_WhenCommandPassesValidation_PersistsExpectedState(CreateChildCategoryCommand command)
        {
            //Arrange
            var context = new CategoryCommandTestContext();
            var category = context.ExistingCategory();
            using var source = new CancellationTokenSource();
            using var provider = context.Provider();
            using var scope = provider.CreateScope();

            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>().Send(command, source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            category.Children.Should()
                .ContainSingle(child => child.ParentId == 42 && child.Title == command.Title.Trim());
            await context.Categories.Received(1).Save(source.Token);
        }

        [Theory]
        [MemberData(nameof(CreateChildCategoryCommandValidatorTests.InvalidCommands),
            MemberType = typeof(CreateChildCategoryCommandValidatorTests))]
        public async Task Send_WhenValidationFails_DoesNotCallRepositoryOrDomainService(
            CreateChildCategoryCommand command, string property)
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
            var category = context.ExistingCategory();
            context.Domain.SlugIsExist(Arg.Any<Slug>()).Returns(true);
            using var provider = context.Provider();
            using var scope = provider.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            //Acct
            Func<Task> action = () => mediator.Send(context.CreateChild());

            //Assert
            await action.Should().ThrowExactlyAsync<SlugIsDuplicateDomainException>();
            await context.Categories.DidNotReceiveWithAnyArgs().Save(default);
        }

        [Fact]
        public async Task Send_WhenValidCommandTargetsMissingCategory_ReturnsNotFound()
        {
            //Arrange
            var context = new CategoryCommandTestContext();
            using var provider = context.Provider();
            using var scope = provider.CreateScope();

            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>().Send(context.CreateChild());

            //Assert
            result.Status.Should().Be(OperationResultStatus.NotFound);
            await context.Categories.Received(1).GetTracking(42, default);
            await context.Categories.DidNotReceiveWithAnyArgs().Save(default);
            context.Domain.ReceivedCalls().Should().BeEmpty();
        }
    }
}