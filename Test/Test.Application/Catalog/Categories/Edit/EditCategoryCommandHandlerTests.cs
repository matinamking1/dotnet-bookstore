using Common.Application;
using Common.Application.Validation;
using Common.Domain.Exceptions;
using FluentAssertions;
using NSubstitute;
using Shop.Application.Catalog.Categories.Edit;
using Shop.Domain.Catalog.Categories;
using Shop.Domain.Shared.ValueObject;
using Test.Application.Catalog.Categories.Support;

namespace Test.Application.Catalog.Categories.Edit
{
    public class EditCategoryCommandHandlerTests
    {
        [Theory]
        [MemberData(nameof(EditCategoryCommandValidatorTests.ValidCommands),
            MemberType = typeof(EditCategoryCommandValidatorTests))]
        public async Task Handle_WhenCommandIsValid_PersistsExpectedStateWithRequestToken(EditCategoryCommand command)
        {
            //Arrange
            var context = new CategoryCommandTestContext();
            var category = context.ExistingCategory();
            using var source = new CancellationTokenSource();


            //Acct
            var result = await context.EditHandler().Handle(command, source.Token);

            //Assert
            result.Should().BeEquivalentTo(OperationResult.Success());
            category.Title.Should().Be(command.Title.Trim());
            category.Slug.Should().Be(new Slug(command.Slug));
            category.SeoData.Should().BeSameAs(command.SeoData);
            category.ParentId.Should().BeNull();
            await context.Categories.Received(1).GetTracking(42, source.Token);
            await context.Categories.DidNotReceiveWithAnyArgs().AddAsync(Arg.Any<Category>(), default);
            await context.Categories.Received(1).Save(source.Token);
        }

        public static IEnumerable<object[]> InvalidDomainCommands() =>
            EditCategoryCommandValidatorTests.InvalidCommands().Where(row => (string)row[1] != "Id");

        [Theory]
        [MemberData(nameof(InvalidDomainCommands))]
        public async Task Handle_WhenInputIsInvalid_DoesNotSave(EditCategoryCommand command, string property)
        {
            //Arrange
            var context = new CategoryCommandTestContext();
            var category = context.ExistingCategory();

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(command, default);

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
            Func<Task> action = () => context.EditHandler().Handle(context.Edit(), default);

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
            Func<Task> action = () => context.EditHandler().Handle(context.Edit(), token);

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
            Func<Task> action = () => context.EditHandler().Handle(context.Edit(), default);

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
            var result = await context.EditHandler().Handle(context.Edit(), default);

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
            Func<Task> action = () => context.EditHandler().Handle(context.Edit(), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            category.Title.Should().Be("Original");
            category.Children.Should().BeEmpty();
            context.Domain.ReceivedCalls().Should().BeEmpty();
            await context.Categories.DidNotReceiveWithAnyArgs().Save(default);
        }

        [Fact]
        public async Task Handle_WhenKeepingOwnSlug_DoesNotTreatItAsDuplicate()
        {
            //Arrange
            var context = new CategoryCommandTestContext();
            var category = context.ExistingCategory();
            context.Domain.SlugIsExist(Arg.Any<Slug>()).Returns(true);
            var command = new CategoryCommandInput { Slug = "Original" }.Edit();

            //Acct
            var result = await context.EditHandler().Handle(command, default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            category.Slug.Value.Should().Be("original");
            context.Domain.DidNotReceive().SlugIsExist(Arg.Any<Slug>());
            await context.Categories.Received(1).Save(default);
        }

        [Fact]
        public async Task Handle_WhenEditingParent_PreservesExistingChildrenAndTheirParent()
        {
            //Arrange
            var context = new CategoryCommandTestContext();
            var category = context.ExistingCategory(true);
            var child = category.Children[0];

            //Acct
            var result = await context.EditHandler().Handle(context.Edit(), default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            category.Children.Should().ContainSingle().Which.Should().BeSameAs(child);
            child.Id.Should().Be(7);
            child.ParentId.Should().Be(42);
            child.Title.Should().Be("Existing child");
            category.ParentId.Should().BeNull();
        }

        [Fact]
        public async Task Handle_WhenEditingChild_DoesNotChangeItsParent()
        {
            //Arrange
            var context = new CategoryCommandTestContext();
            var parent = context.ExistingCategory(true);
            var child = parent.Children[0];
            context.Categories.GetTracking(7, Arg.Any<CancellationToken>()).Returns(child);
            var command = new CategoryCommandInput { Id = 7 }.Edit();

            //Acct
            var result = await context.EditHandler().Handle(command, default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            child.Title.Should().Be("Updated Category");
            child.ParentId.Should().Be(42);
            parent.Title.Should().Be("Original");
            await context.Categories.Received(1).Save(default);
        }
    }
}