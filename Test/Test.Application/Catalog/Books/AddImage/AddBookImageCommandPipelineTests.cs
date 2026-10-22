using Common.Application;
using Common.Application.Validation;
using FluentAssertions;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Shop.Application.Catalog.Books.AddImage;
using Test.Application.Catalog.Books.Support;

namespace Test.Application.Catalog.Books.AddImage
{
    public class AddBookImageCommandPipelineTests
    {
        [Theory]
        [MemberData(nameof(AddBookImageCommandValidatorTests.InvalidCommands),
            MemberType = typeof(AddBookImageCommandValidatorTests))]
        public async Task Send_WhenValidationFails_DoesNotReadOrWriteBooks(AddBookImageCommand command, string property)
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
            var book = context.ExistingBook(false);
            using var source = new CancellationTokenSource();
            using var provider = context.Provider();
            using var scope = provider.CreateScope();

            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>()
                .Send(new AddBookImageCommand(42, context.Image, 0), source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            book.Images.Should().ContainSingle(image => image.ImageName == "new.jpg");
            await context.Books.Received(1).Save(source.Token);
        }

        [Fact]
        public async Task Send_WhenImageContentIsInvalid_DoesNotLoadBookOrStoreFile()
        {
            //Arrange
            var context = new BookCommandTestContext();
            context.Content.IsImageAsync(context.Image, Arg.Any<CancellationToken>()).Returns(false);
            using var provider = context.Provider();
            using var scope = provider.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            //Acct
            Func<Task> action = () => mediator.Send(new AddBookImageCommand(42, context.Image, 0));

            //Assert
            await action.Should().ThrowExactlyAsync<InvalidCommandException>();
            context.Books.ReceivedCalls().Should().BeEmpty();
            context.Files.ReceivedCalls().Should().BeEmpty();
        }
    }
}