using Common.Application;
using Common.Application.Validation;
using FluentAssertions;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Shop.Application.Content.Sliders.Create;
using Shop.Application.Shared.Files;
using Shop.Domain.Content;
using Test.Application.Content.Sliders.Support;

namespace Test.Application.Content.Sliders.Create
{
    public class CreateSliderCommandPipelineTests
    {
        [Theory]
        [MemberData(nameof(CreateSliderCommandValidatorTests.ValidCommands),
            MemberType = typeof(CreateSliderCommandValidatorTests))]
        public async Task Send_WhenCommandPassesValidation_PersistsSliderAndImage(CreateSliderCommand command)
        {
            //Arrange
            var context = new SliderCommandTestContext();

            Slider? added = null;
            context.Sliders.When(repository => repository.Add(Arg.Any<Slider>()))
                .Do(call => added = call.Arg<Slider>());
            using var source = new CancellationTokenSource();
            using var provider = context.Provider();
            using var scope = provider.CreateScope();
            var image = command.ImageName ?? throw new InvalidOperationException("Valid test data requires an image.");

            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>().Send(command, source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            added.Should().NotBeNull();
            added.Should().Match<Slider>(slider => slider.Link == command.Link.Trim() && slider.ImageName == "new.jpg"
                && slider.Title == command.Title.Trim());
            await context.Sliders.Received(1).Save(source.Token);
            await context.Files.Received(1).SaveAsync(image, StorageAreas.Sliders, source.Token);
        }

        [Theory]
        [MemberData(nameof(CreateSliderCommandValidatorTests.InvalidCommands),
            MemberType = typeof(CreateSliderCommandValidatorTests))]
        public async Task Send_WhenValidationFails_DoesNotReadOrWriteSliders(CreateSliderCommand command,
            string property)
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
            Func<Task> action = () => mediator.Send(context.Create());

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

            context.Content.IsImageAsync(context.Image, Arg.Any<CancellationToken>()).Returns(true, false);
            using var provider = context.Provider();
            using var scope = provider.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            //Acct
            Func<Task> action = () => mediator.Send(context.Create());

            //Assert
            await action.Should().ThrowExactlyAsync<InvalidCommandException>();
            await context.Content.Received(2).IsImageAsync(context.Image, Arg.Any<CancellationToken>());
            context.Files.ReceivedCalls().Should().BeEmpty();
            await context.Sliders.DidNotReceiveWithAnyArgs().Save(default);
        }
    }
}