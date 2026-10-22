using Common.Application;
using Common.Domain.Exceptions;
using FluentAssertions;
using NSubstitute;
using Shop.Application.Catalog.Reviews.Create;
using Shop.Domain.Catalog.Reviews;
using Shop.Domain.Catalog.Reviews.Enums;
using Test.Application.Catalog.Reviews.Support;

namespace Test.Application.Catalog.Reviews.Create
{
    public class CreateCommentCommandHandlerTests
    {
        [Theory]
        [MemberData(nameof(CreateCommentCommandValidatorTests.ValidCommands),
            MemberType = typeof(CreateCommentCommandValidatorTests))]
        public async Task Handle_WhenCommandIsValid_PersistsExpectedStateWithRequestToken(CreateCommentCommand command)
        {
            //Arrange
            var context = new ReviewCommandTestContext();

            using var source = new CancellationTokenSource();
            Comment? added = null;
            context.Comments.AddAsync(Arg.Do<Comment>(value => added = value), source.Token)
                .Returns(Task.CompletedTask);


            //Acct
            var result = await context.CreateHandler().Handle(command, source.Token);

            //Assert
            result.Should().BeEquivalentTo(OperationResult.Success());
            var comment = added ?? throw new InvalidOperationException("No comment was added.");
            comment.UserId.Should().Be(command.UserId);
            comment.BookId.Should().Be(command.BookId);
            comment.Text.Should().Be(command.Text.Trim());
            comment.CommentStatus.Should().Be(CommentStatus.Pending);
            await context.Comments.Received(1).AddAsync(Arg.Any<Comment>(), source.Token);
            await context.Comments.Received(1).Save(source.Token);
        }

        [Fact]
        public async Task Handle_WhenAlreadyCanceled_DoesNotCallRepository()
        {
            //Arrange
            var context = new ReviewCommandTestContext();

            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(context.Create(), new CancellationToken(true));

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            context.Comments.ReceivedCalls().Should().BeEmpty();
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task Handle_WhenRepositoryFails_PropagatesOriginalError(bool failDuringSave)
        {
            //Arrange
            var context = new ReviewCommandTestContext();

            var failure = new IOException("Test persistence failure");
            if (failDuringSave)
                context.Comments.Save(Arg.Any<CancellationToken>()).Returns(Task.FromException<long>(failure));
            else
                context.Comments.AddAsync(Arg.Any<Comment>(), Arg.Any<CancellationToken>())
                    .Returns(Task.FromException(failure));

            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(context.Create(), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<IOException>();
            error.Which.Should().BeSameAs(failure);
            await context.Comments.Received(failDuringSave ? 1 : 0).Save(default);
        }

        [Fact]
        public async Task Handle_WhenCanceledDuringAdd_DoesNotSave()
        {
            //Arrange
            var context = new ReviewCommandTestContext();
            using var source = new CancellationTokenSource();
            context.Comments.AddAsync(Arg.Any<Comment>(), source.Token).Returns(_ =>
            {
                source.Cancel();
                return Task.CompletedTask;
            });

            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(context.Create(), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            await context.Comments.Received(1).AddAsync(Arg.Any<Comment>(), source.Token);
            await context.Comments.DidNotReceiveWithAnyArgs().Save(default);
        }

        public static IEnumerable<object[]> InvalidDomainCommands() => CreateCommentCommandValidatorTests
            .InvalidCommands()
            .Where(row => ((string)row[1] != "Text" || string.IsNullOrWhiteSpace(((CreateCommentCommand)row[0]).Text) ||
                           ((CreateCommentCommand)row[0]).Text.Trim().Length > 4000));

        [Theory]
        [MemberData(nameof(InvalidDomainCommands))]
        public async Task Handle_WhenDomainInputIsInvalid_ThrowsWithoutSaving(CreateCommentCommand command,
            string property)
        {
            //Arrange
            var context = new ReviewCommandTestContext();


            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(command, default);

            //Assert
            await action.Should().ThrowAsync<InvalidDomainException>("{0} is invalid", property);
            await context.Comments.DidNotReceiveWithAnyArgs().Save(default);
            await context.Comments.DidNotReceiveWithAnyArgs().AddAsync(Arg.Any<Comment>(), default);
        }
    }
}