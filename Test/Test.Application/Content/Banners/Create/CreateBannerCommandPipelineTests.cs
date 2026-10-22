using Common.Application;
using Common.Application.Validation;
using FluentAssertions;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Shop.Application.Content.Banners.Create;
using Shop.Application.Shared.Files;
using Shop.Domain.Content;
using Test.Application.Content.Banners.Support;

namespace Test.Application.Content.Banners.Create
{
    public class CreateBannerCommandPipelineTests
    {
        [Theory]
        [MemberData(nameof(CreateBannerCommandValidatorTests.ValidCommands),
            MemberType = typeof(CreateBannerCommandValidatorTests))]
        public async Task Send_WhenCommandPassesValidation_PersistsBannerAndImage(CreateBannerCommand command)
        {
            //Arrange
            var context = new BannerCommandTestContext();

            Banner? added = null;
            context.Banners.When(repository => repository.Add(Arg.Any<Banner>()))
                .Do(call => added = call.Arg<Banner>());
            using var source = new CancellationTokenSource();
            using var provider = context.Provider();
            using var scope = provider.CreateScope();
            var image = command.ImageName ?? throw new InvalidOperationException("Valid test data requires an image.");

            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>().Send(command, source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            added.Should().NotBeNull();
            added.Should().Match<Banner>(banner => banner.Link == command.Link.Trim() && banner.ImageName == "new.jpg"
                && banner.BannerPosition == command.BannerPosition);
            await context.Banners.Received(1).Save(source.Token);
            await context.Files.Received(1).SaveAsync(image, StorageAreas.Banners, source.Token);
        }

        [Theory]
        [MemberData(nameof(CreateBannerCommandValidatorTests.InvalidCommands),
            MemberType = typeof(CreateBannerCommandValidatorTests))]
        public async Task Send_WhenValidationFails_DoesNotReadOrWriteBanners(CreateBannerCommand command,
            string property)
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
            Func<Task> action = () => mediator.Send(context.Create());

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
            await context.Banners.DidNotReceiveWithAnyArgs().Save(default);
        }
    }
}