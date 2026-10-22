using Microsoft.Extensions.DependencyInjection;
using Common.Application;
using Common.Application.Validation;
using FluentAssertions;
using MediatR;
using NSubstitute;
using Shop.Application.Catalog.Books.Create;
using Shop.Application.Shared.Files;
using Test.Application.Catalog.Books.Support;

namespace Test.Application.Catalog.Books.Create
{
    public class CreateBookCommandPipelineTests
    {
        [Theory]
        [MemberData(nameof(CreateBookCommandValidatorTests.InvalidCommands),
            MemberType = typeof(CreateBookCommandValidatorTests))]
        public async Task Send_WhenValidationFails_DoesNotReadOrWriteRepositories(CreateBookCommand command,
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

            using var source = new CancellationTokenSource();
            using var provider = context.Provider();
            using var scope = provider.CreateScope();

            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>()
                .Send(context.Create(), source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            await context.Books.Received(1).AddAsync(Arg.Any<Shop.Domain.Catalog.Books.Book>(), source.Token);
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
            Func<Task> action = () => mediator.Send(context.Create());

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
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>().Send(context.Create());

            //Assert
            result.Status.Should().Be(OperationResultStatus.Error);
            context.Files.ReceivedCalls().Should().BeEmpty();
            await context.Books.DidNotReceiveWithAnyArgs().Save(default);
        }
    }
}