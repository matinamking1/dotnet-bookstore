using Common.Application;
using Common.Application.Validation;
using Common.Domain.Exceptions;
using FluentAssertions;
using NSubstitute;
using Shop.Application.Catalog.Books.AddImage;
using Shop.Application.Shared.Files;
using Shop.Domain.Catalog.Books;
using Test.Application.Catalog.Books.Support;

namespace Test.Application.Catalog.Books.AddImage
{
    public class AddBookImageCommandHandlerTests
    {
        [Fact]
        public async Task Handle_WhenCommandIsValid_PersistsImageAndBookWithRequestToken()
        {
            //Arrange
            var context = new BookCommandTestContext();
            var book = context.ExistingBook();
            using var source = new CancellationTokenSource();


            //Acct
            var result = await context.AddImageHandler()
                .Handle(new AddBookImageCommand(42, context.Image, 0), source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            book.Images.Should().ContainSingle(image =>
                image.ImageName == "new.jpg" && image.Sequence == 0 && image.BookId == 42);
            await context.Content.Received(1).IsImageAsync(context.Image, source.Token);
            await context.Files.Received(1).SaveAsync(context.Image, StorageAreas.BookGallery, source.Token);
            await context.Books.Received(1).Save(source.Token);
        }

        [Fact]
        public async Task Handle_WhenImageIsInvalid_DoesNotUploadOrSave()
        {
            //Arrange
            var context = new BookCommandTestContext();
            var book = context.ExistingBook();
            context.Content.IsImageAsync(context.Image, Arg.Any<CancellationToken>()).Returns(false);

            //Acct
            Func<Task> action = () =>
                context.AddImageHandler().Handle(new AddBookImageCommand(42, context.Image, 0), default);

            //Assert
            await action.Should().ThrowExactlyAsync<InvalidCommandException>();
            context.Files.ReceivedCalls().Should().BeEmpty();
            await context.Books.DidNotReceiveWithAnyArgs().Save(default);
        }

        [Fact]
        public async Task Handle_WhenSaveFails_RemovesNewFileAndPropagatesOriginalFailure()
        {
            //Arrange
            var context = new BookCommandTestContext();
            var book = context.ExistingBook();
            var failure = new IOException("Test database failure");
            context.Books.Save(Arg.Any<CancellationToken>()).Returns(Task.FromException<long>(failure));

            //Acct
            Func<Task> action = () =>
                context.AddImageHandler().Handle(new AddBookImageCommand(42, context.Image, 0), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<IOException>();
            error.Which.Should().BeSameAs(failure);
            await context.Files.Received(1).DeleteAsync(StorageAreas.BookGallery, "new.jpg", CancellationToken.None);
            await context.Files.DidNotReceive()
                .DeleteAsync(StorageAreas.BookGallery, "old.jpg", Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenUploadFails_DoesNotSaveOrDeleteExistingImage()
        {
            //Arrange
            var context = new BookCommandTestContext();
            var book = context.ExistingBook();
            var failure = new IOException("Test upload failure");
            context.Files.SaveAsync(context.Image, StorageAreas.BookGallery, Arg.Any<CancellationToken>())
                .Returns(Task.FromException<string>(failure));

            //Acct
            Func<Task> action = () =>
                context.AddImageHandler().Handle(new AddBookImageCommand(42, context.Image, 0), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<IOException>();
            error.Which.Should().BeSameAs(failure);
            await context.Books.DidNotReceiveWithAnyArgs().Save(default);
            await context.Files.DidNotReceiveWithAnyArgs().DeleteAsync(string.Empty, string.Empty, default);
        }

        [Fact]
        public async Task Handle_WhenCompensationAlsoFails_PreservesBothFailures()
        {
            //Arrange
            var context = new BookCommandTestContext();
            var book = context.ExistingBook();
            var databaseError = new IOException("Test database failure");
            var cleanupError = new IOException("Test cleanup failure");
            context.Books.Save(Arg.Any<CancellationToken>()).Returns(Task.FromException<long>(databaseError));
            context.Files.DeleteAsync(StorageAreas.BookGallery, "new.jpg", CancellationToken.None)
                .Returns(Task.FromException(cleanupError));

            //Acct
            Func<Task> action = () =>
                context.AddImageHandler().Handle(new AddBookImageCommand(42, context.Image, 0), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<AggregateException>();
            error.Which.InnerExceptions.Should().Equal(databaseError, cleanupError);
        }

        [Fact]
        public async Task Handle_WhenAlreadyCanceled_DoesNotCallPorts()
        {
            //Arrange
            var context = new BookCommandTestContext();
            var token = new CancellationToken(true);

            //Acct
            Func<Task> action = () =>
                context.AddImageHandler().Handle(new AddBookImageCommand(42, context.Image, 0), token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            context.Books.ReceivedCalls().Should().BeEmpty();
            context.Authors.ReceivedCalls().Should().BeEmpty();
            context.Files.ReceivedCalls().Should().BeEmpty();
            context.Domain.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public async Task Handle_WhenCanceledAfterUpload_CompensatesWithIndependentToken()
        {
            //Arrange
            var context = new BookCommandTestContext();
            var book = context.ExistingBook();
            using var source = new CancellationTokenSource();
            context.Files.SaveAsync(context.Image, StorageAreas.BookGallery, source.Token).Returns(_ =>
            {
                source.Cancel();
                return Task.FromResult("new.jpg");
            });

            //Acct
            Func<Task> action = () =>
                context.AddImageHandler().Handle(new AddBookImageCommand(42, context.Image, 0), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            await context.Books.DidNotReceiveWithAnyArgs().Save(default);
            await context.Files.Received(1).DeleteAsync(StorageAreas.BookGallery, "new.jpg", CancellationToken.None);
        }

        [Fact]
        public async Task Handle_WhenBookDoesNotExist_ReturnsNotFoundWithoutFileOperations()
        {
            //Arrange
            var context = new BookCommandTestContext();

            //Acct
            var result = await context.AddImageHandler().Handle(new AddBookImageCommand(42, context.Image, 0), default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.NotFound);
            context.Files.ReceivedCalls().Should().BeEmpty();
            await context.Books.DidNotReceiveWithAnyArgs().Save(default);
        }

        [Fact]
        public async Task Handle_WhenCanceledDuringRead_DoesNotMutateOrUpload()
        {
            //Arrange
            var context = new BookCommandTestContext();
            var book = context.ExistingBook();
            using var source = new CancellationTokenSource();
            context.Books.GetTracking(42, source.Token).Returns(_ =>
            {
                source.Cancel();
                return Task.FromResult<Book?>(book);
            });

            //Acct
            Func<Task> action = () =>
                context.AddImageHandler().Handle(new AddBookImageCommand(42, context.Image, 0), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            book.Title.Should().Be("Original");
            book.Images.Should().BeEmpty();
            context.Files.ReceivedCalls().Should().BeEmpty();
            context.Domain.ReceivedCalls().Should().BeEmpty();
            await context.Books.DidNotReceiveWithAnyArgs().Save(default);
        }

        [Fact]
        public async Task Handle_WhenSequenceIsAlreadyUsed_CompensatesNewFileWithoutChangingGallery()
        {
            //Arrange
            var context = new BookCommandTestContext();
            var book = context.ExistingBook(true);

            //Acct
            Func<Task> action = () =>
                context.AddImageHandler().Handle(new AddBookImageCommand(42, context.Image, 0), default);

            //Assert
            await action.Should().ThrowAsync<InvalidDomainException>();
            book.Images.Should().ContainSingle(image => image.ImageName == "gallery.jpg" && image.Sequence == 0);
            await context.Books.DidNotReceiveWithAnyArgs().Save(default);
            await context.Files.Received(1).DeleteAsync(StorageAreas.BookGallery, "new.jpg", CancellationToken.None);
            await context.Files.DidNotReceive()
                .DeleteAsync(StorageAreas.BookGallery, "gallery.jpg", Arg.Any<CancellationToken>());
        }
    }
}