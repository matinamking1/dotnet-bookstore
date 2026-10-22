using Common.Application;
using Common.Application.Validation;
using Common.Domain.Exceptions;
using FluentAssertions;
using NSubstitute;
using Shop.Application.Catalog.Categories.CreateChild;
using Shop.Domain.Catalog.Categories;
using Shop.Domain.Shared.ValueObject;
using Test.Application.Catalog.Categories.Support;

namespace Test.Application.Catalog.Categories.CreateChild
{
    public class CreateChildCategoryCommandHandlerTests
    {
        [Theory]
        [MemberData(nameof(CreateChildCategoryCommandValidatorTests.ValidCommands),
            MemberType = typeof(CreateChildCategoryCommandValidatorTests))]
        public async Task Handle_WhenCommandIsValid_PersistsExpectedStateWithRequestToken(
            CreateChildCategoryCommand command)
        {
            //Arrange
            var context = new CategoryCommandTestContext();
            var category = context.ExistingCategory();
            using var source = new CancellationTokenSource();


            //Acct
            var result = await context.CreateChildHandler().Handle(command, source.Token);

            //Assert
            result.Should().BeEquivalentTo(OperationResult.Success());
            category.Title.Should().Be("Original");
            category.Slug.Value.Should().Be("original");
            category.Children.Should().ContainSingle(child => child.Title == command.Title.Trim()
                                                              && child.Slug == new Slug(command.Slug) &&
                                                              child.ParentId == 42 && child.SeoData == command.SeoData);
            await context.Categories.Received(1).GetTracking(42, source.Token);
            await context.Categories.DidNotReceiveWithAnyArgs().AddAsync(Arg.Any<Category>(), default);
            await context.Categories.Received(1).Save(source.Token);
        }

        public static IEnumerable<object[]> InvalidDomainCommands() =>
            CreateChildCategoryCommandValidatorTests.InvalidCommands().Where(row => (string)row[1] != "Id");

        [Theory]
        [MemberData(nameof(InvalidDomainCommands))]
        public async Task Handle_WhenInputIsInvalid_DoesNotSave(CreateChildCategoryCommand command, string property)
        {
            //Arrange
            var context = new CategoryCommandTestContext();
            var category = context.ExistingCategory();

            //Acct
            Func<Task> action = () => context.CreateChildHandler().Handle(command, default);

            //Assert
            if (command.SeoData == null)
                await action.Should().ThrowExactlyAsync<InvalidCommandException>();
            else
                await action.Should().ThrowAsync<BaseDomainException>("{0} is invalid", property);
            await context.Categories.DidNotReceiveWithAnyArgs().Save(default);
            await context.Categories.DidNotReceiveWithAnyArgs().AddAsync(Arg.Any<Category>(), default);
            category.Title.Should().Be("Original");
            category.Slug.Value.Should().Be("original");
            category.Children.Should().BeEmpty();
        }

        [Fact]
        public async Task Handle_WhenSlugIsAlreadyUsed_RejectsWithoutSaving()
        {
            //Arrange
            var context = new CategoryCommandTestContext();
            var category = context.ExistingCategory();
            context.Domain.SlugIsExist(Arg.Any<Slug>()).Returns(true);

            //Acct
            Func<Task> action = () => context.CreateChildHandler().Handle(context.CreateChild(), default);

            //Assert
            await action.Should().ThrowExactlyAsync<SlugIsDuplicateDomainException>();
            await context.Categories.DidNotReceiveWithAnyArgs().Save(default);
            await context.Categories.DidNotReceiveWithAnyArgs().AddAsync(Arg.Any<Category>(), default);
            category.Title.Should().Be("Original");
            category.Slug.Value.Should().Be("original");
            category.Children.Should().BeEmpty();
        }

        [Fact]
        public async Task Handle_WhenRequestIsAlreadyCanceled_DoesNotCallPorts()
        {
            //Arrange
            var context = new CategoryCommandTestContext();
            var token = new CancellationToken(true);

            //Acct
            Func<Task> action = () => context.CreateChildHandler().Handle(context.CreateChild(), token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            context.Categories.ReceivedCalls().Should().BeEmpty();
            context.Domain.ReceivedCalls().Should().BeEmpty();
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task Handle_WhenRepositoryFails_PropagatesOriginalFailure(bool failDuringSave)
        {
            //Arrange
            var context = new CategoryCommandTestContext();
            var category = context.ExistingCategory();
            var failure = new IOException("Test persistence failure");
            if (failDuringSave)
                context.Categories.Save(Arg.Any<CancellationToken>()).Returns(Task.FromException<long>(failure));
            else
                context.Categories.GetTracking(42, Arg.Any<CancellationToken>())
                    .Returns(Task.FromException<Category?>(failure));

            //Acct
            Func<Task> action = () => context.CreateChildHandler().Handle(context.CreateChild(), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<IOException>();
            error.Which.Should().BeSameAs(failure);
            await context.Categories.Received(failDuringSave ? 1 : 0).Save(default);
        }

        [Fact]
        public async Task Handle_WhenCategoryDoesNotExist_ReturnsNotFoundWithoutSaving()
        {
            //Arrange
            var context = new CategoryCommandTestContext();

            //Acct
            var result = await context.CreateChildHandler().Handle(context.CreateChild(), default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.NotFound);
            await context.Categories.Received(1).GetTracking(42, default);
            await context.Categories.DidNotReceiveWithAnyArgs().Save(default);
            context.Domain.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public async Task Handle_WhenCanceledDuringRead_DoesNotMutateOrSave()
        {
            //Arrange
            var context = new CategoryCommandTestContext();
            var category = context.ExistingCategory();
            using var source = new CancellationTokenSource();
            context.Categories.GetTracking(42, source.Token).Returns(_ =>
            {
                source.Cancel();
                return Task.FromResult<Category?>(category);
            });

            //Acct
            Func<Task> action = () => context.CreateChildHandler().Handle(context.CreateChild(), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            category.Title.Should().Be("Original");
            category.Children.Should().BeEmpty();
            context.Domain.ReceivedCalls().Should().BeEmpty();
            await context.Categories.DidNotReceiveWithAnyArgs().Save(default);
        }

        [Theory]
        [InlineData("original")]
        [InlineData("existing-child")]
        public async Task Handle_WhenSlugMatchesParentOrSibling_DoesNotAddAnotherChild(string slug)
        {
            //Arrange
            var context = new CategoryCommandTestContext();
            var parent = context.ExistingCategory(true);
            var existingChild = parent.Children[0];
            var command = new CategoryCommandInput { Slug = slug }.CreateChild();

            //Acct
            Func<Task> action = () => context.CreateChildHandler().Handle(command, default);

            //Assert
            await action.Should().ThrowExactlyAsync<SlugIsDuplicateDomainException>();
            parent.Children.Should().ContainSingle().Which.Should().BeSameAs(existingChild);
            parent.Title.Should().Be("Original");
            await context.Categories.DidNotReceiveWithAnyArgs().Save(default);
        }

        [Fact]
        public async Task Handle_WhenAddingAnotherChild_PreservesExistingChildAndSavesThroughParent()
        {
            //Arrange
            var context = new CategoryCommandTestContext();
            var parent = context.ExistingCategory(true);
            var existingChild = parent.Children[0];

            //Acct
            var result = await context.CreateChildHandler().Handle(context.CreateChild(), default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            parent.Children.Should().HaveCount(2);
            parent.Children[0].Should().BeSameAs(existingChild);
            parent.Children[1].ParentId.Should().Be(42);
            parent.Children[1].Slug.Value.Should().Be("updated-category");
            await context.Categories.Received(1).Save(default);
            await context.Categories.DidNotReceiveWithAnyArgs().AddAsync(Arg.Any<Category>(), default);
        }
    }
}