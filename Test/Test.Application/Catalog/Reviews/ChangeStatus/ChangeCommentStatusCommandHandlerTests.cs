using Common.Application;
using Common.Domain.Exceptions;
using FluentAssertions;
using NSubstitute;
using Shop.Application.Catalog.Reviews.ChangeStatus;
using Shop.Domain.Catalog.Reviews;
using Shop.Domain.Catalog.Reviews.Enums;
using Test.Application.Catalog.Reviews.Support;

namespace Test.Application.Catalog.Reviews.ChangeStatus
{
    public class ChangeCommentStatusCommandHandlerTests
    {
        [Theory]
        [MemberData(nameof(ChangeCommentStatusCommandValidatorTests.ValidCommands),
            MemberType = typeof(ChangeCommentStatusCommandValidatorTests))]
        public async Task Handle_WhenCommandIsValid_PersistsExpectedStateWithRequestToken(
            ChangeCommentStatusCommand command)
        {
            //Arrange
            var context = new ReviewCommandTestContext();
            var comment = context.ExistingComment();
            using var source = new CancellationTokenSource();

            var before = DateTime.UtcNow;

            //Acct
            var result = await context.ChangeStatusHandler().Handle(command, source.Token);

            //Assert
            result.Should().BeEquivalentTo(OperationResult.Success());
            comment.CommentStatus.Should().Be(command.CommentStatus);
            comment.Text.Should().Be("Original review");
            comment.UserId.Should().Be(10);
            comment.BookId.Should().Be(42);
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
            Func<Task> action = () =>
                context.ChangeStatusHandler().Handle(context.ChangeStatus(), new CancellationToken(true));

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
            Func<Task> action = () => context.ChangeStatusHandler().Handle(context.ChangeStatus(), default);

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
            var result = await context.ChangeStatusHandler().Handle(context.ChangeStatus(), default);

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
            Func<Task> action = () => context.ChangeStatusHandler().Handle(context.ChangeStatus(), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            comment.Text.Should().Be("Original review");
            comment.CommentStatus.Should().Be(CommentStatus.Accepted);
            comment.UpdatedAt.Should().Be(updatedAt);
            await context.Comments.DidNotReceiveWithAnyArgs().Save(default);
        }

        public static IEnumerable<object[]> StatusTransitions()
        {
            foreach (var initial in Enum.GetValues<CommentStatus>())
            foreach (var target in Enum.GetValues<CommentStatus>())
                yield return new object[] { initial, target };
        }

        [Theory]
        [MemberData(nameof(StatusTransitions))]
        public async Task Handle_WhenTransitionUsesDefinedStatuses_PersistsRequestedStatus(CommentStatus initial,
            CommentStatus target)
        {
            //Arrange
            var context = new ReviewCommandTestContext();
            var comment = context.ExistingComment(initial);
            var command = new ChangeCommentStatusCommand(84, target);

            //Acct
            var result = await context.ChangeStatusHandler().Handle(command, default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            comment.CommentStatus.Should().Be(target);
            comment.Text.Should().Be("Original review");
            await context.Comments.Received(1).Save(default);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(int.MaxValue)]
        public async Task Handle_WhenStatusIsUndefined_DoesNotMutateOrSave(int invalidStatus)
        {
            //Arrange
            var context = new ReviewCommandTestContext();
            var comment = context.ExistingComment();
            var updatedAt = comment.UpdatedAt;

            //Acct
            Func<Task> action = () =>
                context.ChangeStatusHandler().Handle(new ChangeCommentStatusCommand(84, (CommentStatus)invalidStatus),
                    default);

            //Assert
            await action.Should().ThrowAsync<InvalidDomainException>();
            comment.CommentStatus.Should().Be(CommentStatus.Accepted);
            comment.UpdatedAt.Should().Be(updatedAt);
            await context.Comments.DidNotReceiveWithAnyArgs().Save(default);
        }
    }
}