using Common.Application;
using Common.Application.Validation;
using Common.Domain.Exceptions;
using FluentAssertions;
using NSubstitute;
using Shop.Application.Content.Sliders.Create;
using Shop.Application.Shared.Files;
using Shop.Domain.Content;
using Test.Application.Content.Sliders.Support;

namespace Test.Application.Content.Sliders.Create
{
    public class CreateSliderCommandHandlerTests
    {
        [Theory]
        [MemberData(nameof(CreateSliderCommandValidatorTests.ValidCommands),
            MemberType = typeof(CreateSliderCommandValidatorTests))]
        public async Task Handle_WhenCommandIsValid_PersistsSliderAndImageWithRequestToken(CreateSliderCommand command)
        {
            //Arrange
            var context = new SliderCommandTestContext();

            using var source = new CancellationTokenSource();
            Slider? added = null;
            context.Sliders.When(repository => repository.Add(Arg.Any<Slider>()))
                .Do(call => added = call.Arg<Slider>());
            var image = command.ImageName ?? throw new InvalidOperationException("Valid test data requires an image.");

            //Acct
            var result = await context.CreateHandler().Handle(command, source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            var slider = added ?? throw new InvalidOperationException("No slider was added.");
            context.Sliders.Received(1).Add(slider);
            slider.Link.Should().Be(command.Link.Trim());
            slider.Title.Should().Be(command.Title.Trim());
            slider.ImageName.Should().Be("new.jpg");

            await context.Content.Received(1).IsImageAsync(image, source.Token);
            await context.Files.Received(1).SaveAsync(image, StorageAreas.Sliders, source.Token);
            await context.Sliders.Received(1).Save(source.Token);
        }

        public static IEnumerable<object[]> InvalidDomainCommands() => CreateSliderCommandValidatorTests
            .InvalidCommands()
            .Where(row => (string)row[1] is "Link" or "Title");

        [Theory]
        [MemberData(nameof(InvalidDomainCommands))]
        public async Task Handle_WhenDomainInputIsInvalid_CompensatesUploadedFileWithoutSaving(
            CreateSliderCommand command, string property)
        {
            //Arrange
            var context = new SliderCommandTestContext();


            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(command, default);

            //Assert
            await action.Should().ThrowAsync<InvalidDomainException>("{0} is invalid", property);
            await context.Files.Received(1).DeleteAsync(StorageAreas.Sliders, "new.jpg", CancellationToken.None);
            await context.Files.DidNotReceive()
                .DeleteAsync(StorageAreas.Sliders, "old.jpg", Arg.Any<CancellationToken>());
            await context.Sliders.DidNotReceiveWithAnyArgs().Save(default);
        }

        [Fact]
        public async Task Handle_WhenImageIsInvalid_DoesNotUploadOrSave()
        {
            //Arrange
            var context = new SliderCommandTestContext();

            context.Content.IsImageAsync(context.Image, Arg.Any<CancellationToken>()).Returns(false);

            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(context.Create(), default);

            //Assert
            await action.Should().ThrowExactlyAsync<InvalidCommandException>();
            context.Files.ReceivedCalls().Should().BeEmpty();
            await context.Sliders.DidNotReceiveWithAnyArgs().Save(default);
        }

        [Fact]
        public async Task Handle_WhenUploadFails_DoesNotSaveOrDeleteOldImage()
        {
            //Arrange
            var context = new SliderCommandTestContext();

            var failure = new IOException("Test upload failure");
            context.Files.SaveAsync(context.Image, StorageAreas.Sliders, Arg.Any<CancellationToken>())
                .Returns(Task.FromException<string>(failure));

            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(context.Create(), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<IOException>();
            error.Which.Should().BeSameAs(failure);
            await context.Sliders.DidNotReceiveWithAnyArgs().Save(default);
            await context.Files.DidNotReceiveWithAnyArgs().DeleteAsync(string.Empty, string.Empty, default);
        }

        [Fact]
        public async Task Handle_WhenSaveFails_CompensatesOnlyNewFileAndPropagatesError()
        {
            //Arrange
            var context = new SliderCommandTestContext();

            var failure = new IOException("Test save failure");
            context.Sliders.Save(Arg.Any<CancellationToken>()).Returns(Task.FromException<long>(failure));

            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(context.Create(), default);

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

            var saveError = new IOException("Test save failure");
            var cleanupError = new IOException("Test cleanup failure");
            context.Sliders.Save(Arg.Any<CancellationToken>()).Returns(Task.FromException<long>(saveError));
            context.Files.DeleteAsync(StorageAreas.Sliders, "new.jpg", CancellationToken.None)
                .Returns(Task.FromException(cleanupError));

            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(context.Create(), default);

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
            Func<Task> action = () => context.CreateHandler().Handle(context.Create(), new CancellationToken(true));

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

            using var source = new CancellationTokenSource();
            context.Files.SaveAsync(context.Image, StorageAreas.Sliders, source.Token).Returns(_ =>
            {
                source.Cancel();
                return Task.FromResult("new.jpg");
            });

            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(context.Create(), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            await context.Sliders.DidNotReceiveWithAnyArgs().Save(default);
            await context.Files.Received(1).DeleteAsync(StorageAreas.Sliders, "new.jpg", CancellationToken.None);
        }

        [Fact]
        public async Task Handle_WhenImageIsNull_DoesNotUploadOrAddSlider()
        {
            //Arrange
            var context = new SliderCommandTestContext();
            var command = new SliderCommandInput().Create(null);

            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(command, default);

            //Assert
            await action.Should().ThrowExactlyAsync<InvalidCommandException>();
            context.Files.ReceivedCalls().Should().BeEmpty();
            context.Sliders.ReceivedCalls().Should().BeEmpty();
            context.Content.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public async Task Handle_WhenAddFails_CompensatesNewFileWithoutSaving()
        {
            //Arrange
            var context = new SliderCommandTestContext();
            var failure = new IOException("Test add failure");
            context.Sliders.When(repository => repository.Add(Arg.Any<Slider>())).Do(_ => throw failure);

            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(context.Create(), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<IOException>();
            error.Which.Should().BeSameAs(failure);
            await context.Files.Received(1).DeleteAsync(StorageAreas.Sliders, "new.jpg", CancellationToken.None);
            await context.Sliders.DidNotReceiveWithAnyArgs().Save(default);
        }

        [Fact]
        public async Task Handle_WhenCanceledDuringAdd_CompensatesNewFileWithoutSaving()
        {
            //Arrange
            var context = new SliderCommandTestContext();
            using var source = new CancellationTokenSource();
            context.Sliders.When(repository => repository.Add(Arg.Any<Slider>())).Do(_ => source.Cancel());

            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(context.Create(), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            context.Sliders.Received(1).Add(Arg.Any<Slider>());
            await context.Sliders.DidNotReceiveWithAnyArgs().Save(default);
            await context.Files.Received(1).DeleteAsync(StorageAreas.Sliders, "new.jpg", CancellationToken.None);
        }

        [Fact]
        public async Task Handle_WhenImageContentValidationFails_PropagatesErrorWithoutWriting()
        {
            //Arrange
            var context = new SliderCommandTestContext();

            var failure = new IOException("Test image validation failure");
            context.Content.IsImageAsync(context.Image, Arg.Any<CancellationToken>())
                .Returns(Task.FromException<bool>(failure));

            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(context.Create(), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<IOException>();
            error.Which.Should().BeSameAs(failure);
            context.Files.ReceivedCalls().Should().BeEmpty();
            await context.Sliders.DidNotReceiveWithAnyArgs().Save(default);
        }
    }
}