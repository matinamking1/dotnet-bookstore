using Common.Application;
using Common.Application.Validation;
using Common.Domain.Exceptions;
using FluentAssertions;
using NSubstitute;
using Shop.Application.Catalog.Categories.Create;
using Shop.Domain.Catalog.Categories;
using Shop.Domain.Shared.ValueObject;
using Test.Application.Catalog.Categories.Support;

namespace Test.Application.Catalog.Categories.Create
{
    public class CreateCategoryCommandHandlerTests
    {
        [Theory]
        [MemberData(nameof(CreateCategoryCommandValidatorTests.ValidCommands),
            MemberType = typeof(CreateCategoryCommandValidatorTests))]
        public async Task Handle_WhenCommandIsValid_PersistsExpectedStateWithRequestToken(CreateCategoryCommand command)
        {
            //Arrange
            var context = new CategoryCommandTestContext();

            using var source = new CancellationTokenSource();
            Category? added = null;
            context.Categories.AddAsync(Arg.Do<Category>(category => added = category), source.Token)
                .Returns(Task.CompletedTask);

            //Acct
            var result = await context.CreateHandler().Handle(command, source.Token);

            //Assert
            result.Should().BeEquivalentTo(OperationResult.Success());
            added.Should().NotBeNull();
            added.Should().Match<Category>(category => category.Title == command.Title.Trim()
                                                       && category.Slug.Value == new Slug(command.Slug).Value &&
                                                       category.ParentId == null && category.Children.Count == 0);
            added.Should().Match<Category>(category => category.SeoData == command.SeoData);
            await context.Categories.Received(1).AddAsync(Arg.Any<Category>(), source.Token);
            await context.Categories.Received(1).Save(source.Token);
        }

        public static IEnumerable<object[]> InvalidDomainCommands() =>
            CreateCategoryCommandValidatorTests.InvalidCommands().Where(row => (string)row[1] != "Id");

        [Theory]
        [MemberData(nameof(InvalidDomainCommands))]
        public async Task Handle_WhenInputIsInvalid_DoesNotSave(CreateCategoryCommand command, string property)
        {
            //Arrange
            var context = new CategoryCommandTestContext();


            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(command, default);

            //Assert
            if (command.SeoData == null)
                await action.Should().ThrowExactlyAsync<InvalidCommandException>();
            else
                await action.Should().ThrowAsync<BaseDomainException>("{0} is invalid", property);
            await context.Categories.DidNotReceiveWithAnyArgs().Save(default);
            await context.Categories.DidNotReceiveWithAnyArgs().AddAsync(Arg.Any<Category>(), default);
        }

        [Fact]
        public async Task Handle_WhenSlugIsAlreadyUsed_RejectsWithoutSaving()
        {
            //Arrange
            var context = new CategoryCommandTestContext();

            context.Domain.SlugIsExist(Arg.Any<Slug>()).Returns(true);

            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(context.Create(), default);

            //Assert
            await action.Should().ThrowExactlyAsync<SlugIsDuplicateDomainException>();
            await context.Categories.DidNotReceiveWithAnyArgs().Save(default);
            await context.Categories.DidNotReceiveWithAnyArgs().AddAsync(Arg.Any<Category>(), default);
        }

        [Fact]
        public async Task Handle_WhenRequestIsAlreadyCanceled_DoesNotCallPorts()
        {
            //Arrange
            var context = new CategoryCommandTestContext();
            var token = new CancellationToken(true);

            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(context.Create(), token);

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

            var failure = new IOException("Test persistence failure");
            if (failDuringSave)
                context.Categories.Save(Arg.Any<CancellationToken>()).Returns(Task.FromException<long>(failure));
            else
                context.Categories.AddAsync(Arg.Any<Category>(), Arg.Any<CancellationToken>())
                    .Returns(Task.FromException(failure));

            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(context.Create(), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<IOException>();
            error.Which.Should().BeSameAs(failure);
            await context.Categories.Received(failDuringSave ? 1 : 0).Save(default);
        }

        [Fact]
        public async Task Handle_WhenCanceledDuringAdd_DoesNotSave()
        {
            //Arrange
            var context = new CategoryCommandTestContext();
            using var source = new CancellationTokenSource();
            context.Categories.AddAsync(Arg.Any<Category>(), source.Token).Returns(_ =>
            {
                source.Cancel();
                return Task.CompletedTask;
            });

            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(context.Create(), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            await context.Categories.Received(1).AddAsync(Arg.Any<Category>(), source.Token);
            await context.Categories.DidNotReceiveWithAnyArgs().Save(default);
        }
    }
}