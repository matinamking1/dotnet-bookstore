using Common.Application;
using Common.Application.Validation;
using FluentAssertions;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Shop.Application.Catalog.Reviews.Edit;
using Shop.Domain.Catalog.Reviews.Enums;
using Test.Application.Catalog.Reviews.Support;

namespace Test.Application.Catalog.Reviews.Edit
{
    public class EditCommentCommandPipelineTests
    {
        [Theory]
        [MemberData(nameof(EditCommentCommandValidatorTests.ValidCommands),
            MemberType = typeof(EditCommentCommandValidatorTests))]
        public async Task Send_WhenCommandPassesValidation_PersistsExpectedState(EditCommentCommand command)
        {
            //Arrange
            var context = new ReviewCommandTestContext();
            var comment = context.ExistingComment();
            using var source = new CancellationTokenSource();

            using var provider = context.Provider();
            using var scope = provider.CreateScope();

            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>().Send(command, source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            comment.Text.Should().Be(command.Text.Trim());
            comment.CommentStatus.Should().Be(CommentStatus.Pending);
            comment.UserId.Should().Be(10);
            comment.BookId.Should().Be(42);
            await context.Comments.Received(1).GetTracking(84, source.Token);
            await context.Comments.Received(1).Save(source.Token);
        }

        [Theory]
        [MemberData(nameof(EditCommentCommandValidatorTests.InvalidCommands),
            MemberType = typeof(EditCommentCommandValidatorTests))]
        public async Task Send_WhenValidationFails_DoesNotReadOrWriteComments(EditCommentCommand command,
            string property)
        {
            //Arrange
            var context = new ReviewCommandTestContext();
            using var provider = context.Provider();
            using var scope = provider.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            //Acct
            Func<Task> action = () => mediator.Send(command);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<InvalidCommandException>();
            error.Which.Errors.Should().Contain(failure => failure.PropertyName == property);
            context.Comments.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public async Task Send_WhenCommentDoesNotExist_ReturnsNotFoundWithoutSaving()
        {
            //Arrange
            var context = new ReviewCommandTestContext();
            using var provider = context.Provider();
            using var scope = provider.CreateScope();

            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>().Send(context.Edit());

            //Assert
            result.Status.Should().Be(OperationResultStatus.NotFound);
            await context.Comments.Received(1).GetTracking(84, default);
            await context.Comments.DidNotReceiveWithAnyArgs().Save(default);
        }

        [Theory]
        [InlineData(11L, 42L)]
        [InlineData(10L, 43L)]
        [InlineData(11L, 43L)]
        public async Task Send_WhenOwnerOrBookDoesNotMatch_ReturnsNotFoundWithoutMutation(long userId, long bookId)
        {
            //Arrange
            var context = new ReviewCommandTestContext();
            var comment = context.ExistingComment();
            var updatedAt = comment.UpdatedAt;
            using var provider = context.Provider();
            using var scope = provider.CreateScope();
            var command = new ReviewCommandInput { UserId = userId, BookId = bookId }.Edit();

            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>().Send(command);

            //Assert
            result.Status.Should().Be(OperationResultStatus.NotFound);
            comment.Text.Should().Be("Original review");
            comment.CommentStatus.Should().Be(CommentStatus.Accepted);
            comment.UpdatedAt.Should().Be(updatedAt);
            await context.Comments.DidNotReceiveWithAnyArgs().Save(default);
        }
    }
}