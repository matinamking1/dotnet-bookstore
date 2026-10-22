using Common.Application;
using Common.Application.Validation;
using FluentAssertions;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Shop.Application.Catalog.Books.RemoveImage;
using Test.Application.Catalog.Books.Support;

namespace Test.Application.Catalog.Books.RemoveImage
{
    public class RemoveBookImageCommandPipelineTests
    {
        [Theory]
        [MemberData(nameof(RemoveBookImageCommandValidatorTests.InvalidCommands),
            MemberType = typeof(RemoveBookImageCommandValidatorTests))]
        public async Task Send_WhenValidationFails_DoesNotReadOrWriteBooks(RemoveBookImageCommand command,
            string property)
        {
            //Arrange
            var context = new BookCommandTestContext();
            using var provider = context.Provider();
            using var scope = provider.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            //Acct
            Func<Task> action = () => mediator.Send(command);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<InvalidCommandException>();
            error.Which.Errors.Should().Contain(failure => failure.PropertyName == property);
            context.Books.ReceivedCalls().Should().BeEmpty();
            context.Files.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public async Task Send_WhenCommandIsValid_ExecutesHandlerAndSaves()
        {
            //Arrange
            var context = new BookCommandTestContext();
            var book = context.ExistingBook(true);
            using var source = new CancellationTokenSource();
            using var provider = context.Provider();
            using var scope = provider.CreateScope();

            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>()
                .Send(new RemoveBookImageCommand(42, 7), source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            book.Images.Should().BeEmpty();
            await context.Books.Received(1).Save(source.Token);
        }
    }
}