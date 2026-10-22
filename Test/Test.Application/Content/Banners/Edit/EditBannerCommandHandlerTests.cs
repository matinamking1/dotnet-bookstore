using Common.Application;
using Common.Application.Files;
using Common.Application.Validation;
using Common.Domain.Exceptions;
using FluentAssertions;
using NSubstitute;
using Shop.Application.Content.Banners.Edit;
using Shop.Application.Shared.Files;
using Shop.Domain.Content;
using Test.Application.Content.Banners.Support;

namespace Test.Application.Content.Banners.Edit
{
    public class EditBannerCommandHandlerTests
    {
        [Theory]
        [MemberData(nameof(EditBannerCommandValidatorTests.ValidCommands),
            MemberType = typeof(EditBannerCommandValidatorTests))]
        public async Task Handle_WhenCommandIsValid_PersistsBannerAndImageWithRequestToken(EditBannerCommand command)
        {
            //Arrange
            var context = new BannerCommandTestContext();
            var banner = context.ExistingBanner();
            using var source = new CancellationTokenSource();

            var image = command.ImageName ?? throw new InvalidOperationException("Valid test data requires an image.");

            //Acct
            var result = await context.EditHandler().Handle(command, source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            await context.Banners.Received(1).GetTracking(42, source.Token);
            await context.Files.Received(1).DeleteAsync(StorageAreas.Banners, "old.jpg", CancellationToken.None);
            banner.Link.Should().Be(command.Link.Trim());
            banner.ImageName.Should().Be("new.jpg");
            banner.BannerPosition.Should().Be(command.BannerPosition);
            await context.Content.Received(1).IsImageAsync(image, source.Token);
            await context.Files.Received(1).SaveAsync(image, StorageAreas.Banners, source.Token);
            await context.Banners.Received(1).Save(source.Token);
        }

        public static IEnumerable<object[]> InvalidDomainCommands() => EditBannerCommandValidatorTests.InvalidCommands()
            .Where(row => (string)row[1] is "Link" or "BannerPosition");

        [Theory]
        [MemberData(nameof(InvalidDomainCommands))]
        public async Task Handle_WhenDomainInputIsInvalid_CompensatesUploadedFileWithoutSaving(
            EditBannerCommand command, string property)
        {
            //Arrange
            var context = new BannerCommandTestContext();
            var banner = context.ExistingBanner();

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(command, default);

            //Assert
            await action.Should().ThrowAsync<InvalidDomainException>("{0} is invalid", property);
            await context.Files.Received(1).DeleteAsync(StorageAreas.Banners, "new.jpg", CancellationToken.None);
            await context.Files.DidNotReceive()
                .DeleteAsync(StorageAreas.Banners, "old.jpg", Arg.Any<CancellationToken>());
            await context.Banners.DidNotReceiveWithAnyArgs().Save(default);
            banner.Link.Should().Be("/original");
            banner.ImageName.Should().Be("old.jpg");
            banner.BannerPosition.Should().Be((Shop.Domain.Content.Enums.BannerPosition)0);
        }

        [Fact]
        public async Task Handle_WhenImageIsInvalid_DoesNotUploadOrSave()
        {
            //Arrange
            var context = new BannerCommandTestContext();
            var banner = context.ExistingBanner();
            context.Content.IsImageAsync(context.Image, Arg.Any<CancellationToken>()).Returns(false);

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(context.Edit(), default);

            //Assert
            await action.Should().ThrowExactlyAsync<InvalidCommandException>();
            context.Files.ReceivedCalls().Should().BeEmpty();
            await context.Banners.DidNotReceiveWithAnyArgs().Save(default);
            banner.Link.Should().Be("/original");
            banner.ImageName.Should().Be("old.jpg");
            banner.BannerPosition.Should().Be((Shop.Domain.Content.Enums.BannerPosition)0);
        }

        [Fact]
        public async Task Handle_WhenUploadFails_DoesNotSaveOrDeleteOldImage()
        {
            //Arrange
            var context = new BannerCommandTestContext();
            var banner = context.ExistingBanner();
            var failure = new IOException("Test upload failure");
            context.Files.SaveAsync(context.Image, StorageAreas.Banners, Arg.Any<CancellationToken>())
                .Returns(Task.FromException<string>(failure));

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(context.Edit(), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<IOException>();
            error.Which.Should().BeSameAs(failure);
            await context.Banners.DidNotReceiveWithAnyArgs().Save(default);
            await context.Files.DidNotReceiveWithAnyArgs().DeleteAsync(string.Empty, string.Empty, default);
            banner.Link.Should().Be("/original");
            banner.ImageName.Should().Be("old.jpg");
            banner.BannerPosition.Should().Be((Shop.Domain.Content.Enums.BannerPosition)0);
        }

        [Fact]
        public async Task Handle_WhenSaveFails_CompensatesOnlyNewFileAndPropagatesError()
        {
            //Arrange
            var context = new BannerCommandTestContext();
            var banner = context.ExistingBanner();
            var failure = new IOException("Test save failure");
            context.Banners.Save(Arg.Any<CancellationToken>()).Returns(Task.FromException<long>(failure));

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(context.Edit(), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<IOException>();
            error.Which.Should().BeSameAs(failure);
            await context.Files.Received(1).DeleteAsync(StorageAreas.Banners, "new.jpg", CancellationToken.None);
            await context.Files.DidNotReceive()
                .DeleteAsync(StorageAreas.Banners, "old.jpg", Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenCompensationAlsoFails_PreservesBothErrors()
        {
            //Arrange
            var context = new BannerCommandTestContext();
            var banner = context.ExistingBanner();
            var saveError = new IOException("Test save failure");
            var cleanupError = new IOException("Test cleanup failure");
            context.Banners.Save(Arg.Any<CancellationToken>()).Returns(Task.FromException<long>(saveError));
            context.Files.DeleteAsync(StorageAreas.Banners, "new.jpg", CancellationToken.None)
                .Returns(Task.FromException(cleanupError));

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(context.Edit(), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<AggregateException>();
            error.Which.InnerExceptions.Should().Equal(saveError, cleanupError);
        }

        [Fact]
        public async Task Handle_WhenAlreadyCanceled_DoesNotCallPorts()
        {
            //Arrange
            var context = new BannerCommandTestContext();

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(context.Edit(), new CancellationToken(true));

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            context.Banners.ReceivedCalls().Should().BeEmpty();
            context.Files.ReceivedCalls().Should().BeEmpty();
            context.Content.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public async Task Handle_WhenCanceledAfterUpload_CompensatesNewFileWithoutPersisting()
        {
            //Arrange
            var context = new BannerCommandTestContext();
            var banner = context.ExistingBanner();
            using var source = new CancellationTokenSource();
            context.Files.SaveAsync(context.Image, StorageAreas.Banners, source.Token).Returns(_ =>
            {
                source.Cancel();
                return Task.FromResult("new.jpg");
            });

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(context.Edit(), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            await context.Banners.DidNotReceiveWithAnyArgs().Save(default);
            await context.Files.Received(1).DeleteAsync(StorageAreas.Banners, "new.jpg", CancellationToken.None);
            banner.Link.Should().Be("/original");
            banner.ImageName.Should().Be("old.jpg");
            banner.BannerPosition.Should().Be((Shop.Domain.Content.Enums.BannerPosition)0);
        }

        [Fact]
        public async Task Handle_WhenBannerIsMissing_ReturnsNotFoundWithoutFileOperations()
        {
            //Arrange
            var context = new BannerCommandTestContext();

            //Acct
            var result = await context.EditHandler().Handle(context.Edit(), default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.NotFound);
            context.Files.ReceivedCalls().Should().BeEmpty();
            context.Content.ReceivedCalls().Should().BeEmpty();
            await context.Banners.DidNotReceiveWithAnyArgs().Save(default);
        }

        [Fact]
        public async Task Handle_WhenImageIsOmitted_PreservesOldImageWithoutCallingFilePorts()
        {
            //Arrange
            var context = new BannerCommandTestContext();
            var banner = context.ExistingBanner();

            //Acct
            var result = await context.EditHandler().Handle(context.Edit(false), default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            banner.Link.Should().Be("/books");
            banner.ImageName.Should().Be("old.jpg");
            banner.BannerPosition.Should().Be((Shop.Domain.Content.Enums.BannerPosition)1);
            await context.Banners.Received(1).Save(default);
            context.Files.ReceivedCalls().Should().BeEmpty();
            context.Content.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public async Task Handle_WhenOldFileDeletionFails_ReportsSavedDataWithoutDeletingNewImage()
        {
            //Arrange
            var context = new BannerCommandTestContext();
            var banner = context.ExistingBanner();
            var failure = new IOException("Test old file deletion failure");
            context.Files.DeleteAsync(StorageAreas.Banners, "old.jpg", CancellationToken.None)
                .Returns(Task.FromException(failure));

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(context.Edit(), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<FileCleanupException>();
            error.Which.DataWasSaved.Should().BeTrue();
            error.Which.InnerException.Should().BeSameAs(failure);
            banner.ImageName.Should().Be("new.jpg");
            await context.Banners.Received(1).Save(default);
            await context.Files.DidNotReceive()
                .DeleteAsync(StorageAreas.Banners, "new.jpg", Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenReplacingImage_DeletesOldFileOnlyAfterSave()
        {
            //Arrange
            var context = new BannerCommandTestContext();
            var banner = context.ExistingBanner();
            var saved = false;
            context.Banners.Save(default).Returns(_ =>
            {
                banner.ImageName.Should().Be("new.jpg");
                saved = true;
                return Task.FromResult(1L);
            });
            context.Files.DeleteAsync(StorageAreas.Banners, "old.jpg", CancellationToken.None).Returns(_ =>
            {
                saved.Should().BeTrue();
                return Task.CompletedTask;
            });

            //Acct
            var result = await context.EditHandler().Handle(context.Edit(), default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            await context.Files.Received(1).DeleteAsync(StorageAreas.Banners, "old.jpg", CancellationToken.None);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task Handle_WhenCanceledDuringRead_DoesNotMutateOrStoreFiles(bool withImage)
        {
            //Arrange
            var context = new BannerCommandTestContext();
            var banner = context.ExistingBanner();
            using var source = new CancellationTokenSource();
            context.Banners.GetTracking(42, source.Token).Returns(_ =>
            {
                source.Cancel();
                return Task.FromResult<Banner?>(banner);
            });

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(context.Edit(withImage), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            banner.Link.Should().Be("/original");
            banner.ImageName.Should().Be("old.jpg");
            context.Files.ReceivedCalls().Should().BeEmpty();
            context.Content.ReceivedCalls().Should().BeEmpty();
            await context.Banners.DidNotReceiveWithAnyArgs().Save(default);
        }

        [Fact]
        public async Task Handle_WhenReadFails_PropagatesErrorWithoutFileOperations()
        {
            //Arrange
            var context = new BannerCommandTestContext();
            var failure = new IOException("Test read failure");
            context.Banners.GetTracking(42, Arg.Any<CancellationToken>()).Returns(Task.FromException<Banner?>(failure));

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(context.Edit(), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<IOException>();
            error.Which.Should().BeSameAs(failure);
            context.Files.ReceivedCalls().Should().BeEmpty();
            await context.Banners.DidNotReceiveWithAnyArgs().Save(default);
        }

        [Fact]
        public async Task Handle_WhenSaveFailsWithoutNewImage_DoesNotTouchFiles()
        {
            //Arrange
            var context = new BannerCommandTestContext();
            context.ExistingBanner();
            var failure = new IOException("Test save failure");
            context.Banners.Save(default).Returns(Task.FromException<long>(failure));

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(context.Edit(false), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<IOException>();
            error.Which.Should().BeSameAs(failure);
            context.Files.ReceivedCalls().Should().BeEmpty();
            context.Content.ReceivedCalls().Should().BeEmpty();
        }
    }
}