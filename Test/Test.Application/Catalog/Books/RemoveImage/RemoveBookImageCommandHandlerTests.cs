using Common.Application;
using Common.Application.Files;
using Common.Domain.Exceptions;
using FluentAssertions;
using NSubstitute;
using Shop.Application.Catalog.Books.RemoveImage;
using Shop.Application.Shared.Files;
using Shop.Domain.Catalog.Books;
using Test.Application.Catalog.Books.Support;

namespace Test.Application.Catalog.Books.RemoveImage
{
    public class RemoveBookImageCommandHandlerTests
    {
        [Fact]
        public async Task Handle_WhenImageExists_SavesBeforeDeletingPhysicalFile()
        {
            //Arrange
            var context = new BookCommandTestContext();
            var book = context.ExistingBook(true);
            using var source = new CancellationTokenSource();
            var saved = false;
            context.Books.Save(source.Token).Returns(_ =>
            {
                book.Images.Should().BeEmpty();
                saved = true;
                return Task.FromResult(1L);
            });
            context.Files.DeleteAsync(StorageAreas.BookGallery, "gallery.jpg", CancellationToken.None).Returns(_ =>
            {
                saved.Should().BeTrue();
                return Task.CompletedTask;
            });

            //Acct
            var result = await context.RemoveImageHandler().Handle(new RemoveBookImageCommand(42, 7), source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            await context.Books.Received(1).GetTracking(42, source.Token);
            await context.Books.Received(1).Save(source.Token);
            await context.Files.Received(1)
                .DeleteAsync(StorageAreas.BookGallery, "gallery.jpg", CancellationToken.None);
        }

        [Fact]
        public async Task Handle_WhenBookDoesNotExist_ReturnsNotFoundWithoutDeleting()
        {
            //Arrange
            var context = new BookCommandTestContext();

            //Acct
            var result = await context.RemoveImageHandler().Handle(new RemoveBookImageCommand(42, 7), default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.NotFound);
            context.Files.ReceivedCalls().Should().BeEmpty();
            await context.Books.DidNotReceiveWithAnyArgs().Save(default);
        }

        [Fact]
        public async Task Handle_WhenImageDoesNotBelongToBook_DoesNotSaveOrDelete()
        {
            //Arrange
            var context = new BookCommandTestContext();
            var book = context.ExistingBook(true);

            //Acct
            Func<Task> action = () => context.RemoveImageHandler().Handle(new RemoveBookImageCommand(42, 99), default);

            //Assert
            await action.Should().ThrowAsync<InvalidDomainException>();
            book.Images.Should().ContainSingle();
            context.Files.ReceivedCalls().Should().BeEmpty();
            await context.Books.DidNotReceiveWithAnyArgs().Save(default);
        }

        [Fact]
        public async Task Handle_WhenSaveFails_DoesNotDeletePhysicalFile()
        {
            //Arrange
            var context = new BookCommandTestContext();
            context.ExistingBook(true);
            var failure = new IOException("Test database failure");
            context.Books.Save(Arg.Any<CancellationToken>()).Returns(Task.FromException<long>(failure));

            //Acct
            Func<Task> action = () => context.RemoveImageHandler().Handle(new RemoveBookImageCommand(42, 7), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<IOException>();
            error.Which.Should().BeSameAs(failure);
            context.Files.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public async Task Handle_WhenDeletionFails_ReportsThatDataWasAlreadySaved()
        {
            //Arrange
            var context = new BookCommandTestContext();
            var book = context.ExistingBook(true);
            var failure = new IOException("Test deletion failure");
            context.Files.DeleteAsync(StorageAreas.BookGallery, "gallery.jpg", CancellationToken.None)
                .Returns(Task.FromException(failure));

            //Acct
            Func<Task> action = () => context.RemoveImageHandler().Handle(new RemoveBookImageCommand(42, 7), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<FileCleanupException>();
            error.Which.DataWasSaved.Should().BeTrue();
            error.Which.InnerException.Should().BeSameAs(failure);
            book.Images.Should().BeEmpty();
            await context.Books.Received(1).Save(default);
        }

        [Fact]
        public async Task Handle_WhenAlreadyCanceled_DoesNotCallPorts()
        {
            //Arrange
            var context = new BookCommandTestContext();

            //Acct
            Func<Task> action = () =>
                context.RemoveImageHandler().Handle(new RemoveBookImageCommand(42, 7), new CancellationToken(true));

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            context.Books.ReceivedCalls().Should().BeEmpty();
            context.Files.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public async Task Handle_WhenCanceledDuringRead_DoesNotRemoveImage()
        {
            //Arrange
            var context = new BookCommandTestContext();
            var book = context.ExistingBook(true);
            using var source = new CancellationTokenSource();
            context.Books.GetTracking(42, source.Token).Returns(_ =>
            {
                source.Cancel();
                return Task.FromResult<Book?>(book);
            });

            //Acct
            Func<Task> action = () =>
                context.RemoveImageHandler().Handle(new RemoveBookImageCommand(42, 7), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            book.Images.Should().ContainSingle();
            context.Files.ReceivedCalls().Should().BeEmpty();
            await context.Books.DidNotReceiveWithAnyArgs().Save(default);
        }
    }
}