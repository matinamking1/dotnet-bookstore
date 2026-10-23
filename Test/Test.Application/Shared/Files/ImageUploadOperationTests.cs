using Common.Application.Files;
using Common.Application.Validation;
using FluentAssertions;
using NSubstitute;
using Test.Application.Shared.Files.Support;

namespace Test.Application.Shared.Files
{
    public class ImageUploadOperationTests
    {
        [Fact]
        public async Task ExecuteImageAsync_WhenPersistenceThrowsSynchronously_CompensatesAndPreservesError()
        {
            //Arrange
            var context = new ImageUploadTestContext();
            var failure = new InvalidOperationException("Persistence failed synchronously");
            Task Persist(string name) => throw failure;

            //Acct
            Func<Task> action = () => ImageUploadOperation.ExecuteImageAsync(context.Files, context.Content,
                context.File, ImageUploadTestContext.Area, Persist, "old.jpg", default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<InvalidOperationException>();
            error.Which.Should().BeSameAs(failure);
            await context.Files.Received(1).DeleteAsync(ImageUploadTestContext.Area,
                ImageUploadTestContext.NewName, CancellationToken.None);
            await context.Files.DidNotReceive().DeleteAsync(ImageUploadTestContext.Area,
                "old.jpg", Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task DeleteAfterSaveAsync_WhenDeletionCanceled_ReportsSavedDataAndPreservesError()
        {
            //Arrange
            var context = new ImageUploadTestContext();
            var failure = new OperationCanceledException();
            context.Files.DeleteAsync(ImageUploadTestContext.Area, "old.jpg", CancellationToken.None)
                .Returns(Task.FromException(failure));

            //Acct
            Func<Task> action = () => ImageUploadOperation.DeleteAfterSaveAsync(context.Files,
                ImageUploadTestContext.Area, "old.jpg");

            //Assert
            var error = await action.Should().ThrowExactlyAsync<FileCleanupException>();
            error.Which.DataWasSaved.Should().BeTrue();
            error.Which.InnerException.Should().BeSameAs(failure);
            await context.Files.Received(1).DeleteAsync(ImageUploadTestContext.Area,
                "old.jpg", CancellationToken.None);
        }

        [Fact]
        public async Task ExecuteImageAsync_WhenSuccessful_ValidatesUploadsPersistsThenDeletesOldFile()
        {
            //Arrange
            var context = new ImageUploadTestContext();
            var events = new List<string>();
            using var source = new CancellationTokenSource();
            context.Content.IsImageAsync(context.File, source.Token).Returns(_ =>
            {
                events.Add("validate");
                return Task.FromResult(true);
            });
            context.Files.SaveAsync(context.File, ImageUploadTestContext.Area, source.Token).Returns(_ =>
            {
                events.Add("upload");
                return Task.FromResult(ImageUploadTestContext.NewName);
            });
            context.Persist(ImageUploadTestContext.NewName).Returns(_ =>
            {
                events.Add("persist");
                return Task.CompletedTask;
            });
            context.Files.DeleteAsync(ImageUploadTestContext.Area, "old.jpg", CancellationToken.None).Returns(_ =>
            {
                events.Add("delete-old");
                return Task.CompletedTask;
            });

            //Acct
            await context.Execute(source.Token);

            //Assert
            events.Should().Equal("validate", "upload", "persist", "delete-old");
            await context.Content.Received(1).IsImageAsync(context.File, source.Token);
            await context.Files.Received(1).SaveAsync(context.File, ImageUploadTestContext.Area, source.Token);
            await context.Persist.Received(1)(ImageUploadTestContext.NewName);
            await context.Files.Received(1).DeleteAsync(ImageUploadTestContext.Area, "old.jpg", CancellationToken.None);
            await context.Files.DidNotReceive().DeleteAsync(ImageUploadTestContext.Area, ImageUploadTestContext.NewName,
                Arg.Any<CancellationToken>());
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("new.jpg")]
        public async Task ExecuteImageAsync_WhenOldNameMissingOrSame_DoesNotDelete(string? oldName)
        {
            //Arrange
            var context = new ImageUploadTestContext();

            //Acct
            await context.Execute(oldName: oldName);

            //Assert
            await context.Persist.Received(1)(ImageUploadTestContext.NewName);
            await context.Files.DidNotReceive()
                .DeleteAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task ExecuteImageAsync_WhenFileMissing_RejectsBeforePorts()
        {
            //Arrange
            var context = new ImageUploadTestContext();

            //Acct
            Func<Task> action = () => ImageUploadOperation.ExecuteImageAsync(context.Files, context.Content, null,
                ImageUploadTestContext.Area, context.Persist, "old.jpg", default);

            //Assert
            await action.Should().ThrowExactlyAsync<InvalidCommandException>();
            context.Content.ReceivedCalls().Should().BeEmpty();
            context.Files.ReceivedCalls().Should().BeEmpty();
            context.Persist.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public async Task ExecuteImageAsync_WhenContentInvalid_DoesNotUploadOrPersist()
        {
            //Arrange
            var context = new ImageUploadTestContext();
            context.Content.IsImageAsync(context.File, Arg.Any<CancellationToken>()).Returns(false);

            //Acct
            Func<Task> action = () => context.Execute();

            //Assert
            await action.Should().ThrowExactlyAsync<InvalidCommandException>();
            context.Files.ReceivedCalls().Should().BeEmpty();
            context.Persist.ReceivedCalls().Should().BeEmpty();
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task ExecuteImageAsync_WhenValidationOrUploadFails_PropagatesWithoutCleanup(bool upload)
        {
            //Arrange
            var context = new ImageUploadTestContext();
            var failure = new InvalidOperationException("Port failure");
            if (upload)
                context.Files.SaveAsync(context.File, ImageUploadTestContext.Area, Arg.Any<CancellationToken>())
                    .Returns(Task.FromException<string>(failure));
            else
                context.Content.IsImageAsync(context.File, Arg.Any<CancellationToken>())
                    .Returns(Task.FromException<bool>(failure));

            //Acct
            Func<Task> action = () => context.Execute();

            //Assert
            var error = await action.Should().ThrowExactlyAsync<InvalidOperationException>();
            error.Which.Should().BeSameAs(failure);
            context.Persist.ReceivedCalls().Should().BeEmpty();
            await context.Files.DidNotReceive()
                .DeleteAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>());
            if (!upload) context.Files.ReceivedCalls().Should().BeEmpty();
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task ExecuteImageAsync_WhenPersistenceFails_DeletesOnlyNewFileAndPreservesOriginalException(
            bool cancel)
        {
            //Arrange
            var context = new ImageUploadTestContext();
            using var source = new CancellationTokenSource();
            Exception failure = cancel
                ? new OperationCanceledException(source.Token)
                : new InvalidOperationException("Save failed");
            context.Persist(ImageUploadTestContext.NewName).Returns(_ =>
            {
                source.Cancel();
                return Task.FromException(failure);
            });

            //Acct
            Func<Task> action = () => context.Execute(source.Token);

            //Assert
            var error = await action.Should().ThrowAsync<Exception>();
            error.Which.Should().BeSameAs(failure);
            await context.Files.Received(1).DeleteAsync(ImageUploadTestContext.Area, ImageUploadTestContext.NewName,
                CancellationToken.None);
            await context.Files.DidNotReceive()
                .DeleteAsync(ImageUploadTestContext.Area, "old.jpg", Arg.Any<CancellationToken>());
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task ExecuteImageAsync_WhenCompensationFails_PreservesBothErrorsInOrder(bool cancel)
        {
            //Arrange
            var context = new ImageUploadTestContext();
            Exception original =
                cancel ? new OperationCanceledException() : new InvalidOperationException("Save failed");
            var cleanup = new IOException("Cleanup failed");
            context.Persist(ImageUploadTestContext.NewName).Returns(Task.FromException(original));
            context.Files
                .DeleteAsync(ImageUploadTestContext.Area, ImageUploadTestContext.NewName, CancellationToken.None)
                .Returns(Task.FromException(cleanup));

            //Acct
            Func<Task> action = () => context.Execute();

            //Assert
            var error = await action.Should().ThrowExactlyAsync<AggregateException>();
            error.Which.InnerExceptions.Should().Equal(original, cleanup);
            await context.Files.DidNotReceive()
                .DeleteAsync(ImageUploadTestContext.Area, "old.jpg", Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task ExecuteImageAsync_WhenCanceledInitially_DoesNotCallPorts()
        {
            //Arrange
            var context = new ImageUploadTestContext();
            using var source = new CancellationTokenSource();
            source.Cancel();

            //Acct
            Func<Task> action = () => context.Execute(source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            context.Content.ReceivedCalls().Should().BeEmpty();
            context.Files.ReceivedCalls().Should().BeEmpty();
            context.Persist.ReceivedCalls().Should().BeEmpty();
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task ExecuteImageAsync_WhenCanceledDuringValidation_DoesNotUploadOrPersist(bool valid)
        {
            //Arrange
            var context = new ImageUploadTestContext();
            using var source = new CancellationTokenSource();
            context.Content.IsImageAsync(context.File, source.Token).Returns(_ =>
            {
                source.Cancel();
                return Task.FromResult(valid);
            });

            //Acct
            Func<Task> action = () => context.Execute(source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            context.Files.ReceivedCalls().Should().BeEmpty();
            context.Persist.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public async Task ExecuteImageAsync_WhenCanceledAfterUpload_CompensatesWithoutPersisting()
        {
            //Arrange
            var context = new ImageUploadTestContext();
            using var source = new CancellationTokenSource();
            context.Files.SaveAsync(context.File, ImageUploadTestContext.Area, source.Token)
                .Returns(_ =>
                {
                    source.Cancel();
                    return Task.FromResult(ImageUploadTestContext.NewName);
                });

            //Acct
            Func<Task> action = () => context.Execute(source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            context.Persist.ReceivedCalls().Should().BeEmpty();
            await context.Files.Received(1).DeleteAsync(ImageUploadTestContext.Area, ImageUploadTestContext.NewName,
                CancellationToken.None);
            await context.Files.DidNotReceive()
                .DeleteAsync(ImageUploadTestContext.Area, "old.jpg", Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task ExecuteImageAsync_WhenOldFileCleanupFails_ReportsDataSavedWithoutDeletingNewFile()
        {
            //Arrange
            var context = new ImageUploadTestContext();
            var failure = new IOException("Delete failed");
            context.Files.DeleteAsync(ImageUploadTestContext.Area, "old.jpg", CancellationToken.None)
                .Returns(Task.FromException(failure));

            //Acct
            Func<Task> action = () => context.Execute();

            //Assert
            var error = await action.Should().ThrowExactlyAsync<FileCleanupException>();
            error.Which.DataWasSaved.Should().BeTrue();
            error.Which.InnerException.Should().BeSameAs(failure);
            await context.Persist.Received(1)(ImageUploadTestContext.NewName);
            await context.Files.DidNotReceive().DeleteAsync(ImageUploadTestContext.Area, ImageUploadTestContext.NewName,
                Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task ExecuteImageAsync_WhenRequestCanceledAfterPersistence_StillCleansOldFile()
        {
            //Arrange
            var context = new ImageUploadTestContext();
            using var source = new CancellationTokenSource();
            context.Persist(ImageUploadTestContext.NewName).Returns(_ =>
            {
                source.Cancel();
                return Task.CompletedTask;
            });

            //Acct
            await context.Execute(source.Token);

            //Assert
            await context.Files.Received(1).DeleteAsync(ImageUploadTestContext.Area, "old.jpg", CancellationToken.None);
        }

        [Fact]
        public async Task DeleteAfterSaveAsync_WhenSuccessful_UsesIndependentToken()
        {
            //Arrange
            var context = new ImageUploadTestContext();

            //Acct
            await ImageUploadOperation.DeleteAfterSaveAsync(context.Files, ImageUploadTestContext.Area, "old.jpg");

            //Assert
            await context.Files.Received(1).DeleteAsync(ImageUploadTestContext.Area, "old.jpg", CancellationToken.None);
        }

        [Fact]
        public async Task DeleteAfterSaveAsync_WhenDeletionFails_WrapsFailureAsDataSaved()
        {
            //Arrange
            var context = new ImageUploadTestContext();
            var failure = new IOException("Delete failed");
            context.Files.DeleteAsync(ImageUploadTestContext.Area, "old.jpg", CancellationToken.None)
                .Returns(Task.FromException(failure));

            //Acct
            Func<Task> action = () =>
                ImageUploadOperation.DeleteAfterSaveAsync(context.Files, ImageUploadTestContext.Area, "old.jpg");

            //Assert
            var error = await action.Should().ThrowExactlyAsync<FileCleanupException>();
            error.Which.DataWasSaved.Should().BeTrue();
            error.Which.InnerException.Should().BeSameAs(failure);
            context.Persist.ReceivedCalls().Should().BeEmpty();
        }
    }
}