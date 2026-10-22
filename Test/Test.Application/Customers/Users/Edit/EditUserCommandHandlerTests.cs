using Common.Application.Files;
using Common.Application.Validation;
using Shop.Application.Shared.Files;
using Common.Application;
using Common.Domain.Exceptions;
using FluentAssertions;
using NSubstitute;
using Shop.Application.Customers.Users.Edit;
using Shop.Domain.Customers.Users;
using Test.Application.Customers.Users.Support;

namespace Test.Application.Customers.Users.Edit
{
    public class EditUserCommandHandlerTests
    {
        [Theory]
        [MemberData(nameof(EditUserCommandValidatorTests.ValidCommands),
            MemberType = typeof(EditUserCommandValidatorTests))]
        public async Task Handle_WhenValid_UpdatesOnlyRequestedStateAndSaves(EditUserCommand command)
        {
            //Arrange
            var context = new UserCommandTestContext();
            var user = context.ExistingUser(false);
            var version = user.Version;
            using var source = new CancellationTokenSource();

            //Acct
            var result = await context.EditHandler().Handle(command, source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            user.Name.Should().Be(command.Name.Trim());
            user.Family.Should().Be(command.Family.Trim());
            user.PhoneNumber.Should().Be(command.PhoneNumber.Trim());
            user.Email.Should().Be(command.Email.Trim().ToLowerInvariant());
            user.Gender.Should().Be(command.Gender);
            user.Password.Should().Be("stored-test-hash");
            user.AvatarName.Should().Be("avatar.png");
            user.Version.Should().Be(version + 1);
            await context.Users.Received(1).GetTracking(42, source.Token);
            await context.Users.Received(1).Save(source.Token);
            context.Files.ReceivedCalls().Should().BeEmpty();
            context.Hasher.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public async Task Handle_WhenUserIsMissing_ReturnsNotFoundWithoutSaving()
        {
            //Arrange
            var context = new UserCommandTestContext();

            //Acct
            var result = await context.EditHandler().Handle(context.Edit(), default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.NotFound);
            await context.Users.DidNotReceiveWithAnyArgs().Save(default);
            context.Files.ReceivedCalls().Should().BeEmpty();
            context.Domain.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public async Task Handle_WhenAlreadyCanceled_DoesNotReadOrWrite()
        {
            //Arrange
            var context = new UserCommandTestContext();

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(context.Edit(), new CancellationToken(true));

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            context.Users.ReceivedCalls().Should().BeEmpty();
            context.Files.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public async Task Handle_WhenCanceledDuringRead_DoesNotMutateOrSave()
        {
            //Arrange
            var context = new UserCommandTestContext();
            var user = context.ExistingUser(false);
            var version = user.Version;
            var addressCount = user.Addresses.Count;
            using var source = new CancellationTokenSource();
            context.Users.GetTracking(42, source.Token).Returns(_ =>
            {
                source.Cancel();
                return Task.FromResult<User?>(user);
            });

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(context.Edit(), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            user.Version.Should().Be(version);
            user.Name.Should().Be("Original");
            user.Addresses.Should().HaveCount(addressCount);
            await context.Users.DidNotReceiveWithAnyArgs().Save(default);
            context.Files.ReceivedCalls().Should().BeEmpty();
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task Handle_WhenReadOrSaveFails_PropagatesError(bool failSave)
        {
            //Arrange
            var context = new UserCommandTestContext();
            context.ExistingUser(false);
            var failure = new IOException("Test persistence failure");
            if (failSave) context.Users.Save(default).Returns(Task.FromException<long>(failure));
            else
                context.Users.GetTracking(42, Arg.Any<CancellationToken>()).Returns(Task.FromException<User?>(failure));

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(context.Edit(), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<IOException>();
            error.Which.Should().BeSameAs(failure);
            await context.Users.Received(failSave ? 1 : 0).Save(default);
        }

        public static IEnumerable<object[]> InvalidDomainCommands() => EditUserCommandValidatorTests.InvalidCommands()
            .Where(row => (string)row[1] != "UserId");

        [Theory]
        [MemberData(nameof(InvalidDomainCommands))]
        public async Task Handle_WhenDomainInputIsInvalid_DoesNotMutateOrSave(EditUserCommand command, string property)
        {
            //Arrange
            var context = new UserCommandTestContext();
            var user = context.ExistingUser(false);
            var version = user.Version;
            var addresses = user.Addresses.Select(address => address.PostalAddress).ToArray();

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(command, default);

            //Assert
            await action.Should().ThrowAsync<InvalidDomainException>("{0} is invalid", property);
            user.Version.Should().Be(version);
            user.Name.Should().Be("Original");
            user.Addresses.Select(address => address.PostalAddress).Should().Equal(addresses);
            await context.Users.DidNotReceiveWithAnyArgs().Save(default);
        }

        [Fact]
        public async Task Handle_WhenImageIsInvalid_DoesNotUploadOrSave()
        {
            //Arrange
            var context = new UserCommandTestContext();
            var user = context.ExistingUser(customAvatar: true);
            context.Content.IsImageAsync(context.Image, Arg.Any<CancellationToken>()).Returns(false);

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(context.Edit(true), default);

            //Assert
            await action.Should().ThrowExactlyAsync<InvalidCommandException>();
            context.Files.ReceivedCalls().Should().BeEmpty();
            await context.Users.DidNotReceiveWithAnyArgs().Save(default);
            user.Email.Should().Be("original@example.test");
            user.Name.Should().Be("Original");
            user.AvatarName.Should().Be("old.jpg");
        }

        [Fact]
        public async Task Handle_WhenUploadFails_DoesNotSaveOrDeleteOldImage()
        {
            //Arrange
            var context = new UserCommandTestContext();
            var user = context.ExistingUser(customAvatar: true);
            var failure = new IOException("Test upload failure");
            context.Files.SaveAsync(context.Image, StorageAreas.Avatars, Arg.Any<CancellationToken>())
                .Returns(Task.FromException<string>(failure));

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(context.Edit(true), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<IOException>();
            error.Which.Should().BeSameAs(failure);
            await context.Users.DidNotReceiveWithAnyArgs().Save(default);
            await context.Files.DidNotReceiveWithAnyArgs().DeleteAsync(string.Empty, string.Empty, default);
            user.Email.Should().Be("original@example.test");
            user.Name.Should().Be("Original");
            user.AvatarName.Should().Be("old.jpg");
        }

        [Fact]
        public async Task Handle_WhenSaveFails_CompensatesOnlyNewFileAndPropagatesError()
        {
            //Arrange
            var context = new UserCommandTestContext();
            var user = context.ExistingUser(customAvatar: true);
            var failure = new IOException("Test save failure");
            context.Users.Save(Arg.Any<CancellationToken>()).Returns(Task.FromException<long>(failure));

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(context.Edit(true), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<IOException>();
            error.Which.Should().BeSameAs(failure);
            await context.Files.Received(1).DeleteAsync(StorageAreas.Avatars, "new.jpg", CancellationToken.None);
            await context.Files.DidNotReceive()
                .DeleteAsync(StorageAreas.Avatars, "old.jpg", Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenCompensationAlsoFails_PreservesBothErrors()
        {
            //Arrange
            var context = new UserCommandTestContext();
            var user = context.ExistingUser(customAvatar: true);
            var saveError = new IOException("Test save failure");
            var cleanupError = new IOException("Test cleanup failure");
            context.Users.Save(Arg.Any<CancellationToken>()).Returns(Task.FromException<long>(saveError));
            context.Files.DeleteAsync(StorageAreas.Avatars, "new.jpg", CancellationToken.None)
                .Returns(Task.FromException(cleanupError));

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(context.Edit(true), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<AggregateException>();
            error.Which.InnerExceptions.Should().Equal(saveError, cleanupError);
        }

        [Fact]
        public async Task Handle_WhenCanceledAfterUpload_CompensatesNewFileWithoutPersisting()
        {
            //Arrange
            var context = new UserCommandTestContext();
            var user = context.ExistingUser(customAvatar: true);
            using var source = new CancellationTokenSource();
            context.Files.SaveAsync(context.Image, StorageAreas.Avatars, source.Token).Returns(_ =>
            {
                source.Cancel();
                return Task.FromResult("new.jpg");
            });

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(context.Edit(true), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            await context.Users.DidNotReceiveWithAnyArgs().Save(default);
            await context.Files.Received(1).DeleteAsync(StorageAreas.Avatars, "new.jpg", CancellationToken.None);
            user.Email.Should().Be("original@example.test");
            user.Name.Should().Be("Original");
            user.AvatarName.Should().Be("old.jpg");
        }

        [Fact]
        public async Task Handle_WhenOldFileDeletionFails_ReportsSavedDataWithoutDeletingNewImage()
        {
            //Arrange
            var context = new UserCommandTestContext();
            var user = context.ExistingUser(customAvatar: true);
            var failure = new IOException("Test old file deletion failure");
            context.Files.DeleteAsync(StorageAreas.Avatars, "old.jpg", CancellationToken.None)
                .Returns(Task.FromException(failure));

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(context.Edit(true), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<FileCleanupException>();
            error.Which.DataWasSaved.Should().BeTrue();
            error.Which.InnerException.Should().BeSameAs(failure);
            user.AvatarName.Should().Be("new.jpg");
            await context.Users.Received(1).Save(default);
            await context.Files.DidNotReceive()
                .DeleteAsync(StorageAreas.Avatars, "new.jpg", Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Handle_WhenReplacingImage_DeletesOldFileOnlyAfterSave()
        {
            //Arrange
            var context = new UserCommandTestContext();
            var user = context.ExistingUser(customAvatar: true);
            var saved = false;
            context.Users.Save(default).Returns(_ =>
            {
                user.AvatarName.Should().Be("new.jpg");
                saved = true;
                return Task.FromResult(1L);
            });
            context.Files.DeleteAsync(StorageAreas.Avatars, "old.jpg", CancellationToken.None).Returns(_ =>
            {
                saved.Should().BeTrue();
                return Task.CompletedTask;
            });

            //Acct
            var result = await context.EditHandler().Handle(context.Edit(true), default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            await context.Files.Received(1).DeleteAsync(StorageAreas.Avatars, "old.jpg", CancellationToken.None);
        }

        [Fact]
        public async Task Handle_WhenImageContentValidationFails_PropagatesErrorWithoutWriting()
        {
            //Arrange
            var context = new UserCommandTestContext();
            var user = context.ExistingUser(customAvatar: true);
            var failure = new IOException("Test image validation failure");
            context.Content.IsImageAsync(context.Image, Arg.Any<CancellationToken>())
                .Returns(Task.FromException<bool>(failure));

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(context.Edit(true), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<IOException>();
            error.Which.Should().BeSameAs(failure);
            context.Files.ReceivedCalls().Should().BeEmpty();
            await context.Users.DidNotReceiveWithAnyArgs().Save(default);
            user.Name.Should().Be("Original");
            user.Email.Should().Be("original@example.test");
            user.AvatarName.Should().Be("old.jpg");
        }


        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task Handle_WhenAvatarIsReplaced_UpdatesVersionAndProtectsSharedDefault(bool customAvatar)
        {
            //Arrange
            var context = new UserCommandTestContext();
            var user = context.ExistingUser(customAvatar: customAvatar);
            var version = user.Version;
            using var source = new CancellationTokenSource();

            //Acct
            var result = await context.EditHandler().Handle(context.Edit(true), source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            user.Name.Should().Be("Updated");
            user.AvatarName.Should().Be("new.jpg");
            user.Password.Should().Be("stored-test-hash");
            user.Version.Should().Be(version + 2);
            await context.Files.Received(1).SaveAsync(context.Image, StorageAreas.Avatars, source.Token);
            await context.Files.Received(customAvatar ? 1 : 0)
                .DeleteAsync(StorageAreas.Avatars, "old.jpg", CancellationToken.None);
            await context.Files.DidNotReceive()
                .DeleteAsync(StorageAreas.Avatars, "avatar.png", Arg.Any<CancellationToken>());
            await context.Users.Received(1).Save(source.Token);
            context.Hasher.ReceivedCalls().Should().BeEmpty();
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task Handle_WhenEmailOrPhoneIsDuplicate_DoesNotMutateOrSave(bool duplicateEmail)
        {
            //Arrange
            var context = new UserCommandTestContext();
            var user = context.ExistingUser();
            var version = user.Version;
            if (duplicateEmail) context.Domain.IsEmailExist("updated@example.test").Returns(true);
            else context.Domain.IsPhoneNumberExist("09987654321").Returns(true);

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(context.Edit(), default);

            //Assert
            await action.Should().ThrowAsync<InvalidDomainException>();
            user.Version.Should().Be(version);
            user.Email.Should().Be("original@example.test");
            user.PhoneNumber.Should().Be("09123456789");
            await context.Users.DidNotReceiveWithAnyArgs().Save(default);
            context.Files.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public async Task Handle_WhenKeepingOwnEmailAndPhone_DoesNotCheckThemAsOtherUsersValues()
        {
            //Arrange
            var context = new UserCommandTestContext();
            var user = context.ExistingUser();
            context.Domain.IsEmailExist("original@example.test").Returns(true);
            context.Domain.IsPhoneNumberExist("09123456789").Returns(true);
            var command = new UserCommandInput { Email = " ORIGINAL@example.test ", Phone = " 09123456789 " }.Edit();

            //Acct
            var result = await context.EditHandler().Handle(command, default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            context.Domain.DidNotReceive().IsEmailExist(Arg.Any<string>());
            context.Domain.DidNotReceive().IsPhoneNumberExist(Arg.Any<string>());
            await context.Users.Received(1).Save(default);
        }


        [Fact]
        public async Task Handle_WhenEmailIsDuplicateAfterAvatarUpload_CompensatesFileWithoutMutation()
        {
            //Arrange
            var context = new UserCommandTestContext();
            var user = context.ExistingUser(customAvatar: true);
            var version = user.Version;
            context.Domain.IsEmailExist("updated@example.test").Returns(true);

            //Acct
            Func<Task> action = () => context.EditHandler().Handle(context.Edit(true), default);

            //Assert
            await action.Should().ThrowAsync<InvalidDomainException>();
            user.Version.Should().Be(version);
            user.Email.Should().Be("original@example.test");
            user.AvatarName.Should().Be("old.jpg");
            await context.Files.Received(1).DeleteAsync(StorageAreas.Avatars, "new.jpg", CancellationToken.None);
            await context.Files.DidNotReceive()
                .DeleteAsync(StorageAreas.Avatars, "old.jpg", Arg.Any<CancellationToken>());
            await context.Users.DidNotReceiveWithAnyArgs().Save(default);
        }
    }
}