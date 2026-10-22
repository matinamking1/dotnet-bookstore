using Common.Application;
using Common.Application.Validation;
using FluentAssertions;
using NSubstitute;
using Shop.Application.Shared.Files;
using Shop.Domain.Catalog.Books;
using Shop.Domain.Shared.ValueObject;
using Test.Application.Catalog.Books.Support;

namespace Test.Application.Catalog.Books.Create
{
    public class CreateBookCommandHandlerTests
    {
        [Fact]
        public async Task Handle_WhenCommandIsValid_PersistsImageAndBookWithRequestToken()
        {
            //Arrange
            var context = new BookCommandTestContext();

            using var source = new CancellationTokenSource();
            Book? added = null;
            context.Books.AddAsync(Arg.Do<Book>(book => added = book), source.Token).Returns(Task.CompletedTask);

            //Acct
            var result = await context.CreateHandler().Handle(context.Create(), source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            added.Should().NotBeNull();
            added.Should().Match<Book>(book => book.Title == "Updated Book" && book.ImageName == "new.jpg"
                                                                            && book.Authors.Count == 2 &&
                                                                            book.Specifications.Count == 1 &&
                                                                            book.Slug.Value == "updated-book");
            await context.Books.Received(1).AddAsync(Arg.Any<Book>(), source.Token);
            await context.Content.Received(1).IsImageAsync(context.Image, source.Token);
            await context.Files.Received(1).SaveAsync(context.Image, StorageAreas.BookCovers, source.Token);
            await context.Books.Received(1).Save(source.Token);
        }

        [Fact]
        public async Task Handle_WhenImageIsInvalid_DoesNotUploadOrSave()
        {
            //Arrange
            var context = new BookCommandTestContext();

            context.Content.IsImageAsync(context.Image, Arg.Any<CancellationToken>()).Returns(false);

            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(context.Create(), default);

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

            var failure = new IOException("Test database failure");
            context.Books.Save(Arg.Any<CancellationToken>()).Returns(Task.FromException<long>(failure));

            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(context.Create(), default);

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

            var failure = new IOException("Test upload failure");
            context.Files.SaveAsync(context.Image, StorageAreas.BookCovers, Arg.Any<CancellationToken>())
                .Returns(Task.FromException<string>(failure));

            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(context.Create(), default);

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

            var databaseError = new IOException("Test database failure");
            var cleanupError = new IOException("Test cleanup failure");
            context.Books.Save(Arg.Any<CancellationToken>()).Returns(Task.FromException<long>(databaseError));
            context.Files.DeleteAsync(StorageAreas.BookCovers, "new.jpg", CancellationToken.None)
                .Returns(Task.FromException(cleanupError));

            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(context.Create(), default);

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
            Func<Task> action = () => context.CreateHandler().Handle(context.Create(), token);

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

            using var source = new CancellationTokenSource();
            context.Files.SaveAsync(context.Image, StorageAreas.BookCovers, source.Token).Returns(_ =>
            {
                source.Cancel();
                return Task.FromResult("new.jpg");
            });

            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(context.Create(), source.Token);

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

            context.Authors.AllExistAsync(Arg.Any<IReadOnlyCollection<long>>(), Arg.Any<CancellationToken>())
                .Returns(false);

            //Acct
            var result = await context.CreateHandler().Handle(context.Create(), default);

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

            if (duplicateSlug) context.Domain.SlugIsExist(Arg.Any<Slug>()).Returns(true);
            else context.Domain.CategoryHierarchyIsValid(1, 2, 3).Returns(false);

            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(context.Create(), default);

            //Assert
            await action.Should().ThrowAsync<Common.Domain.Exceptions.BaseDomainException>();
            context.Files.ReceivedCalls().Should().BeEmpty();
            await context.Books.DidNotReceiveWithAnyArgs().Save(default);
        }

        [Fact]
        public async Task Handle_WhenAddFails_CompensatesNewCoverWithoutSaving()
        {
            //Arrange
            var context = new BookCommandTestContext();
            var failure = new IOException("Test add failure");
            context.Books.AddAsync(Arg.Any<Book>(), Arg.Any<CancellationToken>()).Returns(Task.FromException(failure));

            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(context.Create(), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<IOException>();
            error.Which.Should().BeSameAs(failure);
            await context.Books.DidNotReceiveWithAnyArgs().Save(default);
            await context.Files.Received(1).DeleteAsync(StorageAreas.BookCovers, "new.jpg", CancellationToken.None);
        }

        [Fact]
        public async Task Handle_WhenCanceledDuringAuthorLookup_DoesNotConstructBookOrUpload()
        {
            //Arrange
            var context = new BookCommandTestContext();
            using var source = new CancellationTokenSource();
            context.Authors.AllExistAsync(Arg.Any<IReadOnlyCollection<long>>(), source.Token).Returns(_ =>
            {
                source.Cancel();
                return Task.FromResult(true);
            });

            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(context.Create(), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            context.Domain.ReceivedCalls().Should().BeEmpty();
            context.Files.ReceivedCalls().Should().BeEmpty();
            context.Books.ReceivedCalls().Should().BeEmpty();
        }
    }
}