using Common.Application;
using Common.Application.Validation;
using FluentAssertions;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Shop.Application.Content.Sliders.Edit;
using Shop.Application.Shared.Files;
using Test.Application.Content.Sliders.Support;

namespace Test.Application.Content.Sliders.Edit
{
    public class EditSliderCommandPipelineTests
    {
        [Theory]
        [MemberData(nameof(EditSliderCommandValidatorTests.ValidCommands),
            MemberType = typeof(EditSliderCommandValidatorTests))]
        public async Task Send_WhenCommandPassesValidation_PersistsSliderAndImage(EditSliderCommand command)
        {
            //Arrange
            var context = new SliderCommandTestContext();
            var slider = context.ExistingSlider();

            using var source = new CancellationTokenSource();
            using var provider = context.Provider();
            using var scope = provider.CreateScope();
            var image = command.ImageName ?? throw new InvalidOperationException("Valid test data requires an image.");

            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>().Send(command, source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            slider.Link.Should().Be(command.Link.Trim());
            slider.Title.Should().Be(command.Title.Trim());
            slider.ImageName.Should().Be("new.jpg");

            await context.Sliders.Received(1).Save(source.Token);
            await context.Files.Received(1).SaveAsync(image, StorageAreas.Sliders, source.Token);
        }

        [Theory]
        [MemberData(nameof(EditSliderCommandValidatorTests.InvalidCommands),
            MemberType = typeof(EditSliderCommandValidatorTests))]
        public async Task Send_WhenValidationFails_DoesNotReadOrWriteSliders(EditSliderCommand command, string property)
        {
            //Arrange
            var context = new SliderCommandTestContext();
            using var provider = context.Provider();
            using var scope = provider.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            //Acct
            Func<Task> action = () => mediator.Send(command);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<InvalidCommandException>();
            error.Which.Errors.Should().Contain(failure => failure.PropertyName == property);
            context.Sliders.ReceivedCalls().Should().BeEmpty();
            context.Files.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public async Task Send_WhenImageContentIsInvalid_RejectsBeforeFileOrRepositoryOperations()
        {
            //Arrange
            var context = new SliderCommandTestContext();
            context.Content.IsImageAsync(context.Image, Arg.Any<CancellationToken>()).Returns(false);
            using var provider = context.Provider();
            using var scope = provider.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            //Acct
            Func<Task> action = () => mediator.Send(context.Edit());

            //Assert
            var error = await action.Should().ThrowExactlyAsync<InvalidCommandException>();
            error.Which.Errors.Should().Contain(failure => failure.PropertyName == "ImageName");
            context.Sliders.ReceivedCalls().Should().BeEmpty();
            context.Files.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public async Task Send_WhenImageFailsHandlerRevalidation_DoesNotUploadOrSave()
        {
            //Arrange
            var context = new SliderCommandTestContext();
            var slider = context.ExistingSlider();
            context.Content.IsImageAsync(context.Image, Arg.Any<CancellationToken>()).Returns(true, false);
            using var provider = context.Provider();
            using var scope = provider.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            //Acct
            Func<Task> action = () => mediator.Send(context.Edit());

            //Assert
            await action.Should().ThrowExactlyAsync<InvalidCommandException>();
            await context.Content.Received(2).IsImageAsync(context.Image, Arg.Any<CancellationToken>());
            context.Files.ReceivedCalls().Should().BeEmpty();
            await context.Sliders.DidNotReceiveWithAnyArgs().Save(default);
            slider.Link.Should().Be("/original");
            slider.Title.Should().Be("Original title");
            slider.ImageName.Should().Be("old.jpg");
        }

        [Fact]
        public async Task Send_WhenSliderDoesNotExist_ReturnsNotFoundWithoutFileOperations()
        {
            //Arrange
            var context = new SliderCommandTestContext();
            using var provider = context.Provider();
            using var scope = provider.CreateScope();

            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>().Send(context.Edit());

            //Assert
            result.Status.Should().Be(OperationResultStatus.NotFound);
            await context.Sliders.DidNotReceiveWithAnyArgs().Save(default);
            context.Files.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public async Task Send_WhenImageIsOmitted_PreservesOldImageWithoutFileOperations()
        {
            //Arrange
            var context = new SliderCommandTestContext();
            var slider = context.ExistingSlider();
            using var provider = context.Provider();
            using var scope = provider.CreateScope();

            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>().Send(context.Edit(false));

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            slider.Link.Should().Be("/books");
            slider.Title.Should().Be("Updated title");
            slider.ImageName.Should().Be("old.jpg");
            await context.Sliders.Received(1).Save(default);
            context.Files.ReceivedCalls().Should().BeEmpty();
            context.Content.ReceivedCalls().Should().BeEmpty();
        }
    }
}