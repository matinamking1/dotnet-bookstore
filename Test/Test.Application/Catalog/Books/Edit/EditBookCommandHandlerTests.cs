using Common.Application;
using Common.Application.Files;
using Common.Application.Validation;
using FluentAssertions;
using NSubstitute;
using Shop.Application.Shared.Files;
using Shop.Domain.Catalog.Books;
using Shop.Domain.Shared.ValueObject;
using Test.Application.Catalog.Books.Support;

namespace Test.Application.Catalog.Books.Edit
{
    public class EditBookCommandHandlerTests
    {
        [Fact]
        public async Task Handle_WhenCommandIsValid_PersistsImageAndBookWithRequestToken()
        {
            //Arrange
            var context = new BookCommandTestContext();
            var book = context.ExistingBook();
            using var source = new CancellationTokenSource();


            //Acct
            var result = await context.EditHandler().Handle(context.Edit(), source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            book.Title.Should().Be("Updated Book");
            book.ImageName.Should().Be("new.jpg");
            book.Authors.Select(author => author.AuthorId).Should().Equal(10, 11);
            book.Specifications.Should().ContainSingle(specification => specification.Key == "Age");
            await context.Files.Received(1).DeleteAsync(StorageAreas.BookCovers, "old.jpg", CancellationToken.None);
            await context.Content.Received(1).IsImageAsync(context.Image, source.Token);
            await context.Files.Received(1).SaveAsync(context.Image, StorageAreas.BookCovers, source.Token);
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
            Func<Task> action = () => context.EditHandler().Handle(context.Edit(), default);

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
            Func<Task> action = () => context.EditHandler().Handle(context.Edit(), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<IOException>();
            error.Which.Should().BeSameAs(failure);
            await context.Files.Received(1).DeleteAsync(StorageAreas.BookCovers, "new.jpg", CancellationToken.None);
            await context.Files.DidNotReceive()
                .DeleteAsync(StorageAreas.BookCovers, "old.jpg", Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenUploadFails_DoesNotSaveOrDeleteExistingImage()
        {
            //Arrange
            var context = new BookCommandTestContext();
            var book = context.ExistingBook();
            var failure = new IOException("Test upload failure");
            context.Files.SaveAsync(context.Image, StorageAreas.BookCovers, Arg.Any<CancellationToken>())
                .Returns(Task.FromException<string>(failure));

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(context.Edit(), default);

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
            context.Files.DeleteAsync(StorageAreas.BookCovers, "new.jpg", CancellationToken.None)
                .Returns(Task.FromException(cleanupError));

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(context.Edit(), default);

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
            Func<Task> action = () => context.EditHandler().Handle(context.Edit(), token);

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
            context.Files.SaveAsync(context.Image, StorageAreas.BookCovers, source.Token).Returns(_ =>
            {
                source.Cancel();
                return Task.FromResult("new.jpg");
            });

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(context.Edit(), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            await context.Books.DidNotReceiveWithAnyArgs().Save(default);
            await context.Files.Received(1).DeleteAsync(StorageAreas.BookCovers, "new.jpg", CancellationToken.None);
        }

        [Fact]
        public async Task Handle_WhenAuthorsDoNotExist_DoesNotMutateOrUpload()
        {
            //Arrange
            var context = new BookCommandTestContext();
            var book = context.ExistingBook();
            context.Authors.AllExistAsync(Arg.Any<IReadOnlyCollection<long>>(), Arg.Any<CancellationToken>())
                .Returns(false);

            //Acct
            var result = await context.EditHandler().Handle(context.Edit(), default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Error);
            context.Books.ReceivedCalls().Should().BeEmpty();
            context.Files.ReceivedCalls().Should().BeEmpty();
            context.Domain.ReceivedCalls().Should().BeEmpty();
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task Handle_WhenSlugOrHierarchyIsInvalid_DoesNotSaveOrUpload(bool duplicateSlug)
        {
            //Arrange
            var context = new BookCommandTestContext();
            var book = context.ExistingBook();
            if (duplicateSlug) context.Domain.SlugIsExist(Arg.Any<Slug>()).Returns(true);
            else context.Domain.CategoryHierarchyIsValid(1, 2, 3).Returns(false);

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(context.Edit(), default);

            //Assert
            await action.Should().ThrowAsync<Common.Domain.Exceptions.BaseDomainException>();
            context.Files.ReceivedCalls().Should().BeEmpty();
            await context.Books.DidNotReceiveWithAnyArgs().Save(default);
        }

        [Fact]
        public async Task Handle_WhenBookDoesNotExist_ReturnsNotFoundWithoutFileOperations()
        {
            //Arrange
            var context = new BookCommandTestContext();

            //Acct
            var result = await context.EditHandler().Handle(context.Edit(), default);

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
            Func<Task> action = () => context.EditHandler().Handle(context.Edit(), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            book.Title.Should().Be("Original");
            book.Images.Should().BeEmpty();
            context.Files.ReceivedCalls().Should().BeEmpty();
            context.Domain.ReceivedCalls().Should().BeEmpty();
            await context.Books.DidNotReceiveWithAnyArgs().Save(default);
        }

        [Fact]
        public async Task Handle_WhenNoReplacementImageIsProvided_PreservesCoverWithoutFileOperations()
        {
            //Arrange
            var context = new BookCommandTestContext();
            var book = context.ExistingBook();

            //Acct
            var result = await context.EditHandler().Handle(context.Edit(false), default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            book.Title.Should().Be("Updated Book");
            book.ImageName.Should().Be("old.jpg");
            await context.Books.Received(1).Save(default);
            context.Files.ReceivedCalls().Should().BeEmpty();
            context.Content.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public async Task Handle_WhenKeepingOwnSlug_DoesNotCheckItAsAnotherBooksSlug()
        {
            //Arrange
            var context = new BookCommandTestContext();
            var book = context.ExistingBook();
            context.Domain.SlugIsExist(Arg.Any<Slug>()).Returns(true);
            var command = new BookCommandInput { Slug = "original" }.Edit(null);

            //Acct
            var result = await context.EditHandler().Handle(command, default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            book.Slug.Value.Should().Be("original");
            context.Domain.DidNotReceive().SlugIsExist(Arg.Any<Slug>());
            await context.Books.Received(1).Save(default);
        }

        [Fact]
        public async Task Handle_WhenOldCoverCleanupFails_PreservesNewCoverAndReportsSavedData()
        {
            //Arrange
            var context = new BookCommandTestContext();
            var book = context.ExistingBook();
            var failure = new IOException("Test old cover cleanup failure");
            context.Files.DeleteAsync(StorageAreas.BookCovers, "old.jpg", CancellationToken.None)
                .Returns(Task.FromException(failure));

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(context.Edit(), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<FileCleanupException>();
            error.Which.DataWasSaved.Should().BeTrue();
            error.Which.InnerException.Should().BeSameAs(failure);
            book.ImageName.Should().Be("new.jpg");
            await context.Books.Received(1).Save(default);
            await context.Files.DidNotReceive()
                .DeleteAsync(StorageAreas.BookCovers, "new.jpg", Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenReplacingCover_DeletesOldFileOnlyAfterSuccessfulSave()
        {
            //Arrange
            var context = new BookCommandTestContext();
            var book = context.ExistingBook();
            var saved = false;
            context.Books.Save(default).Returns(_ =>
            {
                book.ImageName.Should().Be("new.jpg");
                saved = true;
                return Task.FromResult(1L);
            });
            context.Files.DeleteAsync(StorageAreas.BookCovers, "old.jpg", CancellationToken.None).Returns(_ =>
            {
                saved.Should().BeTrue();
                return Task.CompletedTask;
            });

            //Acct
            var result = await context.EditHandler().Handle(context.Edit(), default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            await context.Files.Received(1).DeleteAsync(StorageAreas.BookCovers, "old.jpg", CancellationToken.None);
        }
    }
}