using Common.Application;
using Common.Application.Validation;
using FluentAssertions;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Shop.Application.Catalog.Reviews.Create;
using Shop.Domain.Catalog.Reviews;
using Shop.Domain.Catalog.Reviews.Enums;
using Test.Application.Catalog.Reviews.Support;

namespace Test.Application.Catalog.Reviews.Create
{
    public class CreateCommentCommandPipelineTests
    {
        [Theory]
        [MemberData(nameof(CreateCommentCommandValidatorTests.ValidCommands),
            MemberType = typeof(CreateCommentCommandValidatorTests))]
        public async Task Send_WhenCommandPassesValidation_PersistsExpectedState(CreateCommentCommand command)
        {
            //Arrange
            var context = new ReviewCommandTestContext();

            using var source = new CancellationTokenSource();
            Comment? added = null;
            context.Comments.AddAsync(Arg.Do<Comment>(value => added = value), source.Token)
                .Returns(Task.CompletedTask);
            using var provider = context.Provider();
            using var scope = provider.CreateScope();

            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>().Send(command, source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            added.Should().NotBeNull();
            added.Should().Match<Comment>(comment => comment.Text == command.Text.Trim() &&
                                                     comment.UserId == command.UserId
                                                     && comment.BookId == command.BookId &&
                                                     comment.CommentStatus == CommentStatus.Pending);
            await context.Comments.Received(1).AddAsync(Arg.Any<Comment>(), source.Token);
            await context.Comments.Received(1).Save(source.Token);
        }

        [Theory]
        [MemberData(nameof(CreateCommentCommandValidatorTests.InvalidCommands),
            MemberType = typeof(CreateCommentCommandValidatorTests))]
        public async Task Send_WhenValidationFails_DoesNotReadOrWriteComments(CreateCommentCommand command,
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
    }
}