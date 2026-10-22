using Common.Application;
using Common.Domain.Exceptions;
using FluentAssertions;
using NSubstitute;
using Shop.Application.Catalog.Reviews.Edit;
using Shop.Domain.Catalog.Reviews;
using Shop.Domain.Catalog.Reviews.Enums;
using Test.Application.Catalog.Reviews.Support;

namespace Test.Application.Catalog.Reviews.Edit
{
    public class EditCommentCommandHandlerTests
    {
        [Theory]
        [MemberData(nameof(EditCommentCommandValidatorTests.ValidCommands),
            MemberType = typeof(EditCommentCommandValidatorTests))]
        public async Task Handle_WhenCommandIsValid_PersistsExpectedStateWithRequestToken(EditCommentCommand command)
        {
            //Arrange
            var context = new ReviewCommandTestContext();
            var comment = context.ExistingComment();
            using var source = new CancellationTokenSource();

            var before = DateTime.UtcNow;

            //Acct
            var result = await context.EditHandler().Handle(command, source.Token);

            //Assert
            result.Should().BeEquivalentTo(OperationResult.Success());
            comment.UserId.Should().Be(10);
            comment.BookId.Should().Be(42);
            comment.Text.Should().Be(command.Text.Trim());
            comment.CommentStatus.Should().Be(CommentStatus.Pending);
            comment.UpdatedAt.Should().BeOnOrAfter(before);
            comment.UpdatedAt.Should().BeOnOrBefore(DateTime.UtcNow);
            await context.Comments.Received(1).GetTracking(84, source.Token);
            await context.Comments.DidNotReceiveWithAnyArgs().AddAsync(Arg.Any<Comment>(), default);
            await context.Comments.Received(1).Save(source.Token);
        }

        [Fact]
        public async Task Handle_WhenAlreadyCanceled_DoesNotCallRepository()
        {
            //Arrange
            var context = new ReviewCommandTestContext();

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(context.Edit(), new CancellationToken(true));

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
            var comment = context.ExistingComment();
            var failure = new IOException("Test persistence failure");
            if (failDuringSave)
                context.Comments.Save(Arg.Any<CancellationToken>()).Returns(Task.FromException<long>(failure));
            else
                context.Comments.GetTracking(84, Arg.Any<CancellationToken>())
                    .Returns(Task.FromException<Comment?>(failure));

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(context.Edit(), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<IOException>();
            error.Which.Should().BeSameAs(failure);
            await context.Comments.Received(failDuringSave ? 1 : 0).Save(default);
        }

        [Fact]
        public async Task Handle_WhenCommentDoesNotExist_ReturnsNotFoundWithoutSaving()
        {
            //Arrange
            var context = new ReviewCommandTestContext();

            //Acct
            var result = await context.EditHandler().Handle(context.Edit(), default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.NotFound);
            await context.Comments.Received(1).GetTracking(84, default);
            context.Comments.ReceivedCalls().Should().HaveCount(1);
        }

        [Fact]
        public async Task Handle_WhenCanceledDuringRead_DoesNotMutateOrSave()
        {
            //Arrange
            var context = new ReviewCommandTestContext();
            var comment = context.ExistingComment();
            var updatedAt = comment.UpdatedAt;
            using var source = new CancellationTokenSource();
            context.Comments.GetTracking(84, source.Token).Returns(_ =>
            {
                source.Cancel();
                return Task.FromResult<Comment?>(comment);
            });

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(context.Edit(), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            comment.Text.Should().Be("Original review");
            comment.CommentStatus.Should().Be(CommentStatus.Accepted);
            comment.UpdatedAt.Should().Be(updatedAt);
            await context.Comments.DidNotReceiveWithAnyArgs().Save(default);
        }

        public static IEnumerable<object[]> InvalidDomainCommands() => EditCommentCommandValidatorTests
            .InvalidCommands()
            .Where(row => ((string)row[1] == "Text" && (string.IsNullOrWhiteSpace(((EditCommentCommand)row[0]).Text) ||
                                                        ((EditCommentCommand)row[0]).Text.Trim().Length > 4000)));

        [Theory]
        [MemberData(nameof(InvalidDomainCommands))]
        public async Task Handle_WhenDomainInputIsInvalid_ThrowsWithoutSaving(EditCommentCommand command,
            string property)
        {
            //Arrange
            var context = new ReviewCommandTestContext();
            var comment = context.ExistingComment();
            var updatedAt = comment.UpdatedAt;

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(command, default);

            //Assert
            await action.Should().ThrowAsync<InvalidDomainException>("{0} is invalid", property);
            await context.Comments.DidNotReceiveWithAnyArgs().Save(default);
            await context.Comments.DidNotReceiveWithAnyArgs().AddAsync(Arg.Any<Comment>(), default);
            comment.Text.Should().Be("Original review");
            comment.CommentStatus.Should().Be(CommentStatus.Accepted);
            comment.UpdatedAt.Should().Be(updatedAt);
        }

        [Theory]
        [InlineData(11L, 42L)]
        [InlineData(10L, 43L)]
        [InlineData(11L, 43L)]
        public async Task Handle_WhenOwnerOrBookDoesNotMatch_ReturnsNotFoundWithoutMutation(long userId, long bookId)
        {
            //Arrange
            var context = new ReviewCommandTestContext();
            var comment = context.ExistingComment();
            var updatedAt = comment.UpdatedAt;
            var command = new ReviewCommandInput { UserId = userId, BookId = bookId }.Edit();

            //Acct
            var result = await context.EditHandler().Handle(command, default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.NotFound);
            comment.Text.Should().Be("Original review");
            comment.UserId.Should().Be(10);
            comment.BookId.Should().Be(42);
            comment.CommentStatus.Should().Be(CommentStatus.Accepted);
            comment.UpdatedAt.Should().Be(updatedAt);
            await context.Comments.DidNotReceiveWithAnyArgs().Save(default);
        }

        [Theory]
        [InlineData(CommentStatus.Pending)]
        [InlineData(CommentStatus.Accepted)]
        [InlineData(CommentStatus.Rejected)]
        public async Task Handle_WhenOwnerEditsAnyExistingStatus_ResetsModerationToPending(CommentStatus initialStatus)
        {
            //Arrange
            var context = new ReviewCommandTestContext();
            var comment = context.ExistingComment(initialStatus);

            //Acct
            var result = await context.EditHandler().Handle(context.Edit(), default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            comment.Text.Should().Be("Updated review");
            comment.CommentStatus.Should().Be(CommentStatus.Pending);
            await context.Comments.Received(1).Save(default);
        }
    }
}