using Microsoft.Extensions.DependencyInjection;
using Common.Application;
using Common.Application.Validation;
using FluentAssertions;
using MediatR;
using NSubstitute;
using Shop.Application.Catalog.Books.Edit;
using Shop.Application.Shared.Files;
using Test.Application.Catalog.Books.Support;

namespace Test.Application.Catalog.Books.Edit
{
    public class EditBookCommandPipelineTests
    {
        [Theory]
        [MemberData(nameof(EditBookCommandValidatorTests.InvalidCommands),
            MemberType = typeof(EditBookCommandValidatorTests))]
        public async Task Send_WhenValidationFails_DoesNotReadOrWriteRepositories(EditBookCommand command,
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
            error.Which.Errors.Should()
                .Contain(failure => failure.PropertyName.StartsWith(property, StringComparison.Ordinal));
            context.Books.ReceivedCalls().Should().BeEmpty();
            context.Authors.ReceivedCalls().Should().BeEmpty();
            context.Domain.ReceivedCalls().Should().BeEmpty();
            context.Files.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public async Task Send_WhenCommandIsValid_ExecutesValidatedHandlerAndSaves()
        {
            //Arrange
            var context = new BookCommandTestContext();
            var book = context.ExistingBook();
            using var source = new CancellationTokenSource();
            using var provider = context.Provider();
            using var scope = provider.CreateScope();

            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>().Send(context.Edit(), source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            book.Title.Should().Be("Updated Book");
            await context.Books.Received(1).Save(source.Token);
            await context.Files.Received(1).SaveAsync(context.Image, StorageAreas.BookCovers, source.Token);
        }

        [Fact]
        public async Task Send_WhenImageIsInvalid_RejectsBeforeRepositoryCalls()
        {
            //Arrange
            var context = new BookCommandTestContext();
            context.Content.IsImageAsync(context.Image, Arg.Any<CancellationToken>()).Returns(false);
            using var provider = context.Provider();
            using var scope = provider.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            //Acct
            Func<Task> action = () => mediator.Send(context.Edit());

            //Assert
            await action.Should().ThrowExactlyAsync<InvalidCommandException>();
            context.Books.ReceivedCalls().Should().BeEmpty();
            context.Authors.ReceivedCalls().Should().BeEmpty();
            context.Files.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public async Task Send_WhenSelectedAuthorsDoNotExist_ReturnsErrorWithoutUploadOrSave()
        {
            //Arrange
            var context = new BookCommandTestContext();
            context.Authors.AllExistAsync(Arg.Any<IReadOnlyCollection<long>>(), Arg.Any<CancellationToken>())
                .Returns(false);
            using var provider = context.Provider();
            using var scope = provider.CreateScope();

            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>().Send(context.Edit());

            //Assert
            result.Status.Should().Be(OperationResultStatus.Error);
            context.Files.ReceivedCalls().Should().BeEmpty();
            await context.Books.DidNotReceiveWithAnyArgs().Save(default);
        }

        [Fact]
        public async Task Send_WhenCoverIsOmitted_ValidatesAndEditsWithoutFileOperations()
        {
            //Arrange
            var context = new BookCommandTestContext();
            var book = context.ExistingBook();
            using var provider = context.Provider();
            using var scope = provider.CreateScope();

            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>().Send(context.Edit(false));

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            book.Title.Should().Be("Updated Book");
            book.ImageName.Should().Be("old.jpg");
            context.Files.ReceivedCalls().Should().BeEmpty();
            context.Content.ReceivedCalls().Should().BeEmpty();
            await context.Books.Received(1).Save(default);
        }
    }
}