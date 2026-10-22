using Common.Application;
using Common.Application.Validation;
using FluentAssertions;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Shop.Application.Catalog.Reviews.ChangeStatus;
using Test.Application.Catalog.Reviews.Support;

namespace Test.Application.Catalog.Reviews.ChangeStatus
{
    public class ChangeCommentStatusCommandPipelineTests
    {
        [Theory]
        [MemberData(nameof(ChangeCommentStatusCommandValidatorTests.ValidCommands),
            MemberType = typeof(ChangeCommentStatusCommandValidatorTests))]
        public async Task Send_WhenCommandPassesValidation_PersistsExpectedState(ChangeCommentStatusCommand command)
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
            comment.CommentStatus.Should().Be(command.CommentStatus);
            comment.Text.Should().Be("Original review");
            await context.Comments.Received(1).GetTracking(84, source.Token);
            await context.Comments.Received(1).Save(source.Token);
        }

        [Theory]
        [MemberData(nameof(ChangeCommentStatusCommandValidatorTests.InvalidCommands),
            MemberType = typeof(ChangeCommentStatusCommandValidatorTests))]
        public async Task Send_WhenValidationFails_DoesNotReadOrWriteComments(ChangeCommentStatusCommand command,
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
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>().Send(context.ChangeStatus());

            //Assert
            result.Status.Should().Be(OperationResultStatus.NotFound);
            await context.Comments.Received(1).GetTracking(84, default);
            await context.Comments.DidNotReceiveWithAnyArgs().Save(default);
        }
    }
}