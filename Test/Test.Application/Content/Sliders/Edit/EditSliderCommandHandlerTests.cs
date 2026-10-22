using Common.Application;
using Common.Application.Files;
using Common.Application.Validation;
using Common.Domain.Exceptions;
using FluentAssertions;
using NSubstitute;
using Shop.Application.Content.Sliders.Edit;
using Shop.Application.Shared.Files;
using Shop.Domain.Content;
using Test.Application.Content.Sliders.Support;

namespace Test.Application.Content.Sliders.Edit
{
    public class EditSliderCommandHandlerTests
    {
        [Theory]
        [MemberData(nameof(EditSliderCommandValidatorTests.ValidCommands),
            MemberType = typeof(EditSliderCommandValidatorTests))]
        public async Task Handle_WhenCommandIsValid_PersistsSliderAndImageWithRequestToken(EditSliderCommand command)
        {
            //Arrange
            var context = new SliderCommandTestContext();
            var slider = context.ExistingSlider();
            using var source = new CancellationTokenSource();

            var image = command.ImageName ?? throw new InvalidOperationException("Valid test data requires an image.");

            //Acct
            var result = await context.EditHandler().Handle(command, source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            await context.Sliders.Received(1).GetTracking(42, source.Token);
            await context.Files.Received(1).DeleteAsync(StorageAreas.Sliders, "old.jpg", CancellationToken.None);
            slider.Link.Should().Be(command.Link.Trim());
            slider.Title.Should().Be(command.Title.Trim());
            slider.ImageName.Should().Be("new.jpg");

            await context.Content.Received(1).IsImageAsync(image, source.Token);
            await context.Files.Received(1).SaveAsync(image, StorageAreas.Sliders, source.Token);
            await context.Sliders.Received(1).Save(source.Token);
        }

        public static IEnumerable<object[]> InvalidDomainCommands() => EditSliderCommandValidatorTests.InvalidCommands()
            .Where(row => (string)row[1] is "Link" or "Title");

        [Theory]
        [MemberData(nameof(InvalidDomainCommands))]
        public async Task Handle_WhenDomainInputIsInvalid_CompensatesUploadedFileWithoutSaving(
            EditSliderCommand command, string property)
        {
            //Arrange
            var context = new SliderCommandTestContext();
            var slider = context.ExistingSlider();

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(command, default);

            //Assert
            await action.Should().ThrowAsync<InvalidDomainException>("{0} is invalid", property);
            await context.Files.Received(1).DeleteAsync(StorageAreas.Sliders, "new.jpg", CancellationToken.None);
            await context.Files.DidNotReceive()
                .DeleteAsync(StorageAreas.Sliders, "old.jpg", Arg.Any<CancellationToken>());
            await context.Sliders.DidNotReceiveWithAnyArgs().Save(default);
            slider.Link.Should().Be("/original");
            slider.Title.Should().Be("Original title");
            slider.ImageName.Should().Be("old.jpg");
        }

        [Fact]
        public async Task Handle_WhenImageIsInvalid_DoesNotUploadOrSave()
        {
            //Arrange
            var context = new SliderCommandTestContext();
            var slider = context.ExistingSlider();
            context.Content.IsImageAsync(context.Image, Arg.Any<CancellationToken>()).Returns(false);

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(context.Edit(), default);

            //Assert
            await action.Should().ThrowExactlyAsync<InvalidCommandException>();
            context.Files.ReceivedCalls().Should().BeEmpty();
            await context.Sliders.DidNotReceiveWithAnyArgs().Save(default);
            slider.Link.Should().Be("/original");
            slider.Title.Should().Be("Original title");
            slider.ImageName.Should().Be("old.jpg");
        }

        [Fact]
        public async Task Handle_WhenUploadFails_DoesNotSaveOrDeleteOldImage()
        {
            //Arrange
            var context = new SliderCommandTestContext();
            var slider = context.ExistingSlider();
            var failure = new IOException("Test upload failure");
            context.Files.SaveAsync(context.Image, StorageAreas.Sliders, Arg.Any<CancellationToken>())
                .Returns(Task.FromException<string>(failure));

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(context.Edit(), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<IOException>();
            error.Which.Should().BeSameAs(failure);
            await context.Sliders.DidNotReceiveWithAnyArgs().Save(default);
            await context.Files.DidNotReceiveWithAnyArgs().DeleteAsync(string.Empty, string.Empty, default);
            slider.Link.Should().Be("/original");
            slider.Title.Should().Be("Original title");
            slider.ImageName.Should().Be("old.jpg");
        }

        [Fact]
        public async Task Handle_WhenSaveFails_CompensatesOnlyNewFileAndPropagatesError()
        {
            //Arrange
            var context = new SliderCommandTestContext();
            var slider = context.ExistingSlider();
            var failure = new IOException("Test save failure");
            context.Sliders.Save(Arg.Any<CancellationToken>()).Returns(Task.FromException<long>(failure));

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(context.Edit(), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<IOException>();
            error.Which.Should().BeSameAs(failure);
            await context.Files.Received(1).DeleteAsync(StorageAreas.Sliders, "new.jpg", CancellationToken.None);
            await context.Files.DidNotReceive()
                .DeleteAsync(StorageAreas.Sliders, "old.jpg", Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenCompensationAlsoFails_PreservesBothErrors()
        {
            //Arrange
            var context = new SliderCommandTestContext();
            var slider = context.ExistingSlider();
            var saveError = new IOException("Test save failure");
            var cleanupError = new IOException("Test cleanup failure");
            context.Sliders.Save(Arg.Any<CancellationToken>()).Returns(Task.FromException<long>(saveError));
            context.Files.DeleteAsync(StorageAreas.Sliders, "new.jpg", CancellationToken.None)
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
            var context = new SliderCommandTestContext();

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(context.Edit(), new CancellationToken(true));

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            context.Sliders.ReceivedCalls().Should().BeEmpty();
            context.Files.ReceivedCalls().Should().BeEmpty();
            context.Content.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public async Task Handle_WhenCanceledAfterUpload_CompensatesNewFileWithoutPersisting()
        {
            //Arrange
            var context = new SliderCommandTestContext();
            var slider = context.ExistingSlider();
            using var source = new CancellationTokenSource();
            context.Files.SaveAsync(context.Image, StorageAreas.Sliders, source.Token).Returns(_ =>
            {
                source.Cancel();
                return Task.FromResult("new.jpg");
            });

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(context.Edit(), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            await context.Sliders.DidNotReceiveWithAnyArgs().Save(default);
            await context.Files.Received(1).DeleteAsync(StorageAreas.Sliders, "new.jpg", CancellationToken.None);
            slider.Link.Should().Be("/original");
            slider.Title.Should().Be("Original title");
            slider.ImageName.Should().Be("old.jpg");
        }

        [Fact]
        public async Task Handle_WhenSliderIsMissing_ReturnsNotFoundWithoutFileOperations()
        {
            //Arrange
            var context = new SliderCommandTestContext();

            //Acct
            var result = await context.EditHandler().Handle(context.Edit(), default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.NotFound);
            context.Files.ReceivedCalls().Should().BeEmpty();
            context.Content.ReceivedCalls().Should().BeEmpty();
            await context.Sliders.DidNotReceiveWithAnyArgs().Save(default);
        }

        [Fact]
        public async Task Handle_WhenImageIsOmitted_PreservesOldImageWithoutCallingFilePorts()
        {
            //Arrange
            var context = new SliderCommandTestContext();
            var slider = context.ExistingSlider();

            //Acct
            var result = await context.EditHandler().Handle(context.Edit(false), default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            slider.Link.Should().Be("/books");
            slider.Title.Should().Be("Updated title");
            slider.ImageName.Should().Be("old.jpg");

            await context.Sliders.Received(1).Save(default);
            context.Files.ReceivedCalls().Should().BeEmpty();
            context.Content.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public async Task Handle_WhenOldFileDeletionFails_ReportsSavedDataWithoutDeletingNewImage()
        {
            //Arrange
            var context = new SliderCommandTestContext();
            var slider = context.ExistingSlider();
            var failure = new IOException("Test old file deletion failure");
            context.Files.DeleteAsync(StorageAreas.Sliders, "old.jpg", CancellationToken.None)
                .Returns(Task.FromException(failure));

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(context.Edit(), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<FileCleanupException>();
            error.Which.DataWasSaved.Should().BeTrue();
            error.Which.InnerException.Should().BeSameAs(failure);
            slider.ImageName.Should().Be("new.jpg");
            await context.Sliders.Received(1).Save(default);
            await context.Files.DidNotReceive()
                .DeleteAsync(StorageAreas.Sliders, "new.jpg", Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenReplacingImage_DeletesOldFileOnlyAfterSave()
        {
            //Arrange
            var context = new SliderCommandTestContext();
            var slider = context.ExistingSlider();
            var saved = false;
            context.Sliders.Save(default).Returns(_ =>
            {
                slider.ImageName.Should().Be("new.jpg");
                saved = true;
                return Task.FromResult(1L);
            });
            context.Files.DeleteAsync(StorageAreas.Sliders, "old.jpg", CancellationToken.None).Returns(_ =>
            {
                saved.Should().BeTrue();
                return Task.CompletedTask;
            });

            //Acct
            var result = await context.EditHandler().Handle(context.Edit(), default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            await context.Files.Received(1).DeleteAsync(StorageAreas.Sliders, "old.jpg", CancellationToken.None);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task Handle_WhenCanceledDuringRead_DoesNotMutateOrStoreFiles(bool withImage)
        {
            //Arrange
            var context = new SliderCommandTestContext();
            var slider = context.ExistingSlider();
            using var source = new CancellationTokenSource();
            context.Sliders.GetTracking(42, source.Token).Returns(_ =>
            {
                source.Cancel();
                return Task.FromResult<Slider?>(slider);
            });

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(context.Edit(withImage), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            slider.Link.Should().Be("/original");
            slider.Title.Should().Be("Original title");
            slider.ImageName.Should().Be("old.jpg");
            context.Files.ReceivedCalls().Should().BeEmpty();
            context.Content.ReceivedCalls().Should().BeEmpty();
            await context.Sliders.DidNotReceiveWithAnyArgs().Save(default);
        }

        [Fact]
        public async Task Handle_WhenReadFails_PropagatesErrorWithoutFileOperations()
        {
            //Arrange
            var context = new SliderCommandTestContext();
            var failure = new IOException("Test read failure");
            context.Sliders.GetTracking(42, Arg.Any<CancellationToken>()).Returns(Task.FromException<Slider?>(failure));

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(context.Edit(), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<IOException>();
            error.Which.Should().BeSameAs(failure);
            context.Files.ReceivedCalls().Should().BeEmpty();
            await context.Sliders.DidNotReceiveWithAnyArgs().Save(default);
        }

        [Fact]
        public async Task Handle_WhenSaveFailsWithoutNewImage_DoesNotTouchFiles()
        {
            //Arrange
            var context = new SliderCommandTestContext();
            context.ExistingSlider();
            var failure = new IOException("Test save failure");
            context.Sliders.Save(default).Returns(Task.FromException<long>(failure));

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(context.Edit(false), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<IOException>();
            error.Which.Should().BeSameAs(failure);
            context.Files.ReceivedCalls().Should().BeEmpty();
            context.Content.ReceivedCalls().Should().BeEmpty();
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task Handle_WhenTextIsInvalidWithoutNewImage_DoesNotMutateOrSave(bool invalidTitle)
        {
            //Arrange
            var context = new SliderCommandTestContext();
            var slider = context.ExistingSlider();
            var input = new SliderCommandInput();
            if (invalidTitle) input.Title = new string('t', 121);
            else input.Link = new string('l', 501);

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(input.Edit(null), default);

            //Assert
            await action.Should().ThrowAsync<InvalidDomainException>();
            slider.Title.Should().Be("Original title");
            slider.Link.Should().Be("/original");
            slider.ImageName.Should().Be("old.jpg");
            await context.Sliders.DidNotReceiveWithAnyArgs().Save(default);
            context.Files.ReceivedCalls().Should().BeEmpty();
            context.Content.ReceivedCalls().Should().BeEmpty();
        }


        [Fact]
        public async Task Handle_WhenImageContentValidationFails_PropagatesErrorWithoutWriting()
        {
            //Arrange
            var context = new SliderCommandTestContext();
            var slider = context.ExistingSlider();
            var failure = new IOException("Test image validation failure");
            context.Content.IsImageAsync(context.Image, Arg.Any<CancellationToken>())
                .Returns(Task.FromException<bool>(failure));

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(context.Edit(), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<IOException>();
            error.Which.Should().BeSameAs(failure);
            context.Files.ReceivedCalls().Should().BeEmpty();
            await context.Sliders.DidNotReceiveWithAnyArgs().Save(default);
            slider.Title.Should().Be("Original title");
            slider.Link.Should().Be("/original");
            slider.ImageName.Should().Be("old.jpg");
        }
    }
}