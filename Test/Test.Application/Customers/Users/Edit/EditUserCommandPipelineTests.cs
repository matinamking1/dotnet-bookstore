using Common.Application;
using Common.Application.Validation;
using FluentAssertions;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Shop.Application.Customers.Users.Edit;
using Test.Application.Customers.Users.Support;

namespace Test.Application.Customers.Users.Edit
{
    public class EditUserCommandPipelineTests
    {
        [Theory]
        [MemberData(nameof(EditUserCommandValidatorTests.ValidCommands),
            MemberType = typeof(EditUserCommandValidatorTests))]
        public async Task Send_WhenValid_ExecutesValidatedHandlerAndSaves(EditUserCommand command)
        {
            //Arrange
            var context = new UserCommandTestContext();
            var user = context.ExistingUser(false);
            var version = user.Version;
            using var source = new CancellationTokenSource();
            using var provider = context.Provider();
            using var scope = provider.CreateScope();

            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>().Send(command, source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            user.Version.Should().Be(version + 1);
            await context.Users.Received(1).Save(source.Token);
        }

        [Theory]
        [MemberData(nameof(EditUserCommandValidatorTests.InvalidCommands),
            MemberType = typeof(EditUserCommandValidatorTests))]
        public async Task Send_WhenValidationFails_DoesNotHashReadOrWrite(EditUserCommand command, string property)
        {
            //Arrange
            var context = new UserCommandTestContext();
            using var provider = context.Provider();
            using var scope = provider.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            //Acct
            Func<Task> action = () => mediator.Send(command);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<InvalidCommandException>();
            error.Which.Errors.Should().Contain(failure => failure.PropertyName == property);
            context.Users.ReceivedCalls().Should().BeEmpty();
            context.Hasher.ReceivedCalls().Should().BeEmpty();
            context.Domain.ReceivedCalls().Should().BeEmpty();
            context.Files.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public async Task Send_WhenUserIsMissing_ReturnsNotFoundWithoutSaving()
        {
            //Arrange
            var context = new UserCommandTestContext();
            using var provider = context.Provider();
            using var scope = provider.CreateScope();

            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>().Send(context.Edit());

            //Assert
            result.Status.Should().Be(OperationResultStatus.NotFound);
            await context.Users.DidNotReceiveWithAnyArgs().Save(default);
        }

        [Fact]
        public async Task Send_WhenAvatarIsValid_SavesProfileAndAvatar()
        {
            //Arrange
            var context = new UserCommandTestContext();
            var user = context.ExistingUser();
            var version = user.Version;
            using var provider = context.Provider();
            using var scope = provider.CreateScope();

            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>().Send(context.Edit(true));

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            user.AvatarName.Should().Be("new.jpg");
            user.Version.Should().Be(version + 2);
            await context.Users.Received(1).Save(default);
            await context.Files.DidNotReceive().DeleteAsync(Shop.Application.Shared.Files.StorageAreas.Avatars,
                "avatar.png", Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Send_WhenAvatarIsInvalid_DoesNotReadUserOrStoreFile()
        {
            //Arrange
            var context = new UserCommandTestContext();
            context.Content.IsImageAsync(context.Image, Arg.Any<CancellationToken>()).Returns(false);
            using var provider = context.Provider();
            using var scope = provider.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            //Acct
            Func<Task> action = () => mediator.Send(context.Edit(true));

            //Assert
            var error = await action.Should().ThrowExactlyAsync<InvalidCommandException>();
            error.Which.Errors.Should().Contain(failure => failure.PropertyName == "AvatarName");
            context.Users.ReceivedCalls().Should().BeEmpty();
            context.Files.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public async Task Send_WhenAvatarFailsRevalidation_DoesNotMutateProfile()
        {
            //Arrange
            var context = new UserCommandTestContext();
            var user = context.ExistingUser();
            var version = user.Version;
            context.Content.IsImageAsync(context.Image, Arg.Any<CancellationToken>()).Returns(true, false);
            using var provider = context.Provider();
            using var scope = provider.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            //Acct
            Func<Task> action = () => mediator.Send(context.Edit(true));

            //Assert
            await action.Should().ThrowExactlyAsync<InvalidCommandException>();
            user.Version.Should().Be(version);
            user.Name.Should().Be("Original");
            user.Email.Should().Be("original@example.test");
            context.Files.ReceivedCalls().Should().BeEmpty();
            await context.Users.DidNotReceiveWithAnyArgs().Save(default);
        }
    }
}