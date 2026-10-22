using Common.Application;
using Common.Application.Validation;
using FluentAssertions;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Shop.Application.Content.Banners.Edit;
using Shop.Application.Shared.Files;
using Test.Application.Content.Banners.Support;

namespace Test.Application.Content.Banners.Edit
{
    public class EditBannerCommandPipelineTests
    {
        [Theory]
        [MemberData(nameof(EditBannerCommandValidatorTests.ValidCommands),
            MemberType = typeof(EditBannerCommandValidatorTests))]
        public async Task Send_WhenCommandPassesValidation_PersistsBannerAndImage(EditBannerCommand command)
        {
            //Arrange
            var context = new BannerCommandTestContext();
            var banner = context.ExistingBanner();

            using var source = new CancellationTokenSource();
            using var provider = context.Provider();
            using var scope = provider.CreateScope();
            var image = command.ImageName ?? throw new InvalidOperationException("Valid test data requires an image.");

            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>().Send(command, source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            banner.Link.Should().Be(command.Link.Trim());
            banner.ImageName.Should().Be("new.jpg");
            banner.BannerPosition.Should().Be(command.BannerPosition);
            await context.Banners.Received(1).Save(source.Token);
            await context.Files.Received(1).SaveAsync(image, StorageAreas.Banners, source.Token);
        }

        [Theory]
        [MemberData(nameof(EditBannerCommandValidatorTests.InvalidCommands),
            MemberType = typeof(EditBannerCommandValidatorTests))]
        public async Task Send_WhenValidationFails_DoesNotReadOrWriteBanners(EditBannerCommand command, string property)
        {
            //Arrange
            var context = new BannerCommandTestContext();
            using var provider = context.Provider();
            using var scope = provider.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            //Acct
            Func<Task> action = () => mediator.Send(command);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<InvalidCommandException>();
            error.Which.Errors.Should().Contain(failure => failure.PropertyName == property);
            context.Banners.ReceivedCalls().Should().BeEmpty();
            context.Files.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public async Task Send_WhenImageContentIsInvalid_RejectsBeforeFileOrRepositoryOperations()
        {
            //Arrange
            var context = new BannerCommandTestContext();
            context.Content.IsImageAsync(context.Image, Arg.Any<CancellationToken>()).Returns(false);
            using var provider = context.Provider();
            using var scope = provider.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            //Acct
            Func<Task> action = () => mediator.Send(context.Edit());

            //Assert
            var error = await action.Should().ThrowExactlyAsync<InvalidCommandException>();
            error.Which.Errors.Should().Contain(failure => failure.PropertyName == "ImageName");
            context.Banners.ReceivedCalls().Should().BeEmpty();
            context.Files.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public async Task Send_WhenImageFailsHandlerRevalidation_DoesNotUploadOrSave()
        {
            //Arrange
            var context = new BannerCommandTestContext();
            var banner = context.ExistingBanner();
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
            await context.Banners.DidNotReceiveWithAnyArgs().Save(default);
            banner.Link.Should().Be("/original");
            banner.ImageName.Should().Be("old.jpg");
        }

        [Fact]
        public async Task Send_WhenBannerDoesNotExist_ReturnsNotFoundWithoutFileOperations()
        {
            //Arrange
            var context = new BannerCommandTestContext();
            using var provider = context.Provider();
            using var scope = provider.CreateScope();

            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>().Send(context.Edit());

            //Assert
            result.Status.Should().Be(OperationResultStatus.NotFound);
            await context.Banners.DidNotReceiveWithAnyArgs().Save(default);
            context.Files.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public async Task Send_WhenImageIsOmitted_PreservesOldImageWithoutFileOperations()
        {
            //Arrange
            var context = new BannerCommandTestContext();
            var banner = context.ExistingBanner();
            using var provider = context.Provider();
            using var scope = provider.CreateScope();

            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>().Send(context.Edit(false));

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            banner.Link.Should().Be("/books");
            banner.ImageName.Should().Be("old.jpg");
            await context.Banners.Received(1).Save(default);
            context.Files.ReceivedCalls().Should().BeEmpty();
            context.Content.ReceivedCalls().Should().BeEmpty();
        }
    }
}