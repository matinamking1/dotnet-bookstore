using Common.Application.Files;
using Common.Application.Validation;
using NSubstitute;

namespace Test.Application.Common
{
    public class ImageUploadOperationTests
    {
        [Fact]
        public async Task Cancellation_after_upload_skips_persistence_and_removes_the_new_file()
        {
            var files = Substitute.For<IFileStorage>();
            var image = ImageFixture.Create();
            using var source = new CancellationTokenSource();
            files.SaveAsync(image, "images", source.Token).Returns(_ =>
            {
                source.Cancel();
                return Task.FromResult("new.gif");
            });
            var persisted = false;
            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => ImageUploadOperation.ExecuteImageAsync(files,
                ImageFixture.Validator(), image, "images", _ => { persisted = true; return Task.CompletedTask; }, "old.gif", source.Token));
            Assert.False(persisted);
            await files.Received(1).DeleteAsync("images", "new.gif", CancellationToken.None);
            await files.DidNotReceive().DeleteAsync("images", "old.gif", Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Failed_persistence_removes_only_the_new_upload_and_preserves_original_error()
        {
            var files = Substitute.For<IFileStorage>();
            var content = ImageFixture.Validator();
            var image = ImageFixture.Create();
            files.SaveAsync(image, "images", Arg.Any<CancellationToken>()).Returns("new.gif");
            var failure = new InvalidOperationException("database error");
            var error = await Assert.ThrowsAsync<InvalidOperationException>(() => ImageUploadOperation.ExecuteImageAsync(files, content,
                image, "images", _ => Task.FromException(failure), "old.gif", default));
            Assert.Same(failure, error);
            await files.Received(1).DeleteAsync("images", "new.gif");
            await files.DidNotReceive().DeleteAsync("images", "old.gif");
        }

        [Fact]
        public async Task Old_file_is_deleted_only_after_persistence_and_token_reaches_upload()
        {
            var files = Substitute.For<IFileStorage>();
            var content = ImageFixture.Validator();
            var image = ImageFixture.Create();
            using var source = new CancellationTokenSource();
            files.SaveAsync(image, "images", source.Token).Returns("new.gif");
            var saved = false;
            files.When(x => x.DeleteAsync("images", "old.gif")).Do(_ => Assert.True(saved));
            await ImageUploadOperation.ExecuteImageAsync(files, content, image, "images", name =>
            {
                Assert.Equal("new.gif", name); saved = true; return Task.CompletedTask;
            }, "old.gif", source.Token);
            await files.Received(1).SaveAsync(image, "images", source.Token);
            await files.Received(1).DeleteAsync("images", "old.gif");
            await files.DidNotReceive().DeleteAsync("images", "new.gif");
        }

        [Fact]
        public async Task Cleanup_failure_after_commit_is_distinguished_from_failed_persistence()
        {
            var files = Substitute.For<IFileStorage>();
            var content = ImageFixture.Validator();
            var image = ImageFixture.Create();
            files.SaveAsync(image, "images", Arg.Any<CancellationToken>()).Returns("new.gif");
            files.When(x => x.DeleteAsync("images", "old.gif")).Do(_ => throw new IOException("storage"));
            var error = await Assert.ThrowsAsync<FileCleanupException>(() => ImageUploadOperation.ExecuteImageAsync(files, content,
                image, "images", _ => Task.CompletedTask, "old.gif", default));
            Assert.True(error.DataWasSaved);
            await files.DidNotReceive().DeleteAsync("images", "new.gif");
        }

        [Fact]
        public async Task Invalid_image_is_rejected_before_upload_or_persistence()
        {
            var files = Substitute.For<IFileStorage>();
            var content = ImageFixture.Validator();
            var image = Substitute.For<IUploadedFile>();
            image.FileName.Returns("script.svg"); image.Length.Returns(10);
            content.IsImageAsync(image, Arg.Any<CancellationToken>()).Returns(false);
            var saved = false;
            await Assert.ThrowsAsync<InvalidCommandException>(() => ImageUploadOperation.ExecuteImageAsync(files, content,
                image, "images", _ => { saved = true; return Task.CompletedTask; }, null, default));
            Assert.False(saved);
            await files.DidNotReceive().SaveAsync(Arg.Any<IUploadedFile>(), Arg.Any<string>(), Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Canceled_persistence_still_attempts_cleanup_with_a_non_canceled_token()
        {
            var files = Substitute.For<IFileStorage>();
            var content = ImageFixture.Validator();
            var image = ImageFixture.Create();
            using var source = new CancellationTokenSource();
            files.SaveAsync(image, "images", source.Token).Returns("new.gif");
            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => ImageUploadOperation.ExecuteImageAsync(files, content,
                image, "images", _ =>
                {
                    source.Cancel();
                    return Task.FromCanceled(source.Token);
                }, "old.gif", source.Token));
            await files.Received(1).DeleteAsync("images", "new.gif", CancellationToken.None);
            await files.DidNotReceive().DeleteAsync("images", "old.gif", Arg.Any<CancellationToken>());
        }
    }
}
