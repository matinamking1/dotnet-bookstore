using Common.Application;
using Common.Application.Validation;
using Common.Domain.Exceptions;
using FluentAssertions;
using NSubstitute;
using Shop.Application.Content.Banners.Create;
using Shop.Application.Shared.Files;
using Shop.Domain.Content;
using Test.Application.Content.Banners.Support;

namespace Test.Application.Content.Banners.Create
{
    public class CreateBannerCommandHandlerTests
    {
        [Theory]
        [MemberData(nameof(CreateBannerCommandValidatorTests.ValidCommands),
            MemberType = typeof(CreateBannerCommandValidatorTests))]
        public async Task Handle_WhenCommandIsValid_PersistsBannerAndImageWithRequestToken(CreateBannerCommand command)
        {
            //Arrange
            var context = new BannerCommandTestContext();

            using var source = new CancellationTokenSource();
            Banner? added = null;
            context.Banners.When(repository => repository.Add(Arg.Any<Banner>()))
                .Do(call => added = call.Arg<Banner>());
            var image = command.ImageName ?? throw new InvalidOperationException("Valid test data requires an image.");

            //Acct
            var result = await context.CreateHandler().Handle(command, source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            var banner = added ?? throw new InvalidOperationException("No banner was added.");
            context.Banners.Received(1).Add(banner);
            banner.Link.Should().Be(command.Link.Trim());
            banner.ImageName.Should().Be("new.jpg");
            banner.BannerPosition.Should().Be(command.BannerPosition);
            await context.Content.Received(1).IsImageAsync(image, source.Token);
            await context.Files.Received(1).SaveAsync(image, StorageAreas.Banners, source.Token);
            await context.Banners.Received(1).Save(source.Token);
        }

        public static IEnumerable<object[]> InvalidDomainCommands() => CreateBannerCommandValidatorTests
            .InvalidCommands()
            .Where(row => (string)row[1] is "Link" or "BannerPosition");

        [Theory]
        [MemberData(nameof(InvalidDomainCommands))]
        public async Task Handle_WhenDomainInputIsInvalid_CompensatesUploadedFileWithoutSaving(
            CreateBannerCommand command, string property)
        {
            //Arrange
            var context = new BannerCommandTestContext();


            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(command, default);

            //Assert
            await action.Should().ThrowAsync<InvalidDomainException>("{0} is invalid", property);
            await context.Files.Received(1).DeleteAsync(StorageAreas.Banners, "new.jpg", CancellationToken.None);
            await context.Files.DidNotReceive()
                .DeleteAsync(StorageAreas.Banners, "old.jpg", Arg.Any<CancellationToken>());
            await context.Banners.DidNotReceiveWithAnyArgs().Save(default);
        }

        [Fact]
        public async Task Handle_WhenImageIsInvalid_DoesNotUploadOrSave()
        {
            //Arrange
            var context = new BannerCommandTestContext();

            context.Content.IsImageAsync(context.Image, Arg.Any<CancellationToken>()).Returns(false);

            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(context.Create(), default);

            //Assert
            await action.Should().ThrowExactlyAsync<InvalidCommandException>();
            context.Files.ReceivedCalls().Should().BeEmpty();
            await context.Banners.DidNotReceiveWithAnyArgs().Save(default);
        }

        [Fact]
        public async Task Handle_WhenUploadFails_DoesNotSaveOrDeleteOldImage()
        {
            //Arrange
            var context = new BannerCommandTestContext();

            var failure = new IOException("Test upload failure");
            context.Files.SaveAsync(context.Image, StorageAreas.Banners, Arg.Any<CancellationToken>())
                .Returns(Task.FromException<string>(failure));

            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(context.Create(), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<IOException>();
            error.Which.Should().BeSameAs(failure);
            await context.Banners.DidNotReceiveWithAnyArgs().Save(default);
            await context.Files.DidNotReceiveWithAnyArgs().DeleteAsync(string.Empty, string.Empty, default);
        }

        [Fact]
        public async Task Handle_WhenSaveFails_CompensatesOnlyNewFileAndPropagatesError()
        {
            //Arrange
            var context = new BannerCommandTestContext();

            var failure = new IOException("Test save failure");
            context.Banners.Save(Arg.Any<CancellationToken>()).Returns(Task.FromException<long>(failure));

            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(context.Create(), default);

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

            var saveError = new IOException("Test save failure");
            var cleanupError = new IOException("Test cleanup failure");
            context.Banners.Save(Arg.Any<CancellationToken>()).Returns(Task.FromException<long>(saveError));
            context.Files.DeleteAsync(StorageAreas.Banners, "new.jpg", CancellationToken.None)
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
            var context = new BannerCommandTestContext();

            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(context.Create(), new CancellationToken(true));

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

            using var source = new CancellationTokenSource();
            context.Files.SaveAsync(context.Image, StorageAreas.Banners, source.Token).Returns(_ =>
            {
                source.Cancel();
                return Task.FromResult("new.jpg");
            });

            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(context.Create(), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            await context.Banners.DidNotReceiveWithAnyArgs().Save(default);
            await context.Files.Received(1).DeleteAsync(StorageAreas.Banners, "new.jpg", CancellationToken.None);
        }

        [Fact]
        public async Task Handle_WhenImageIsNull_DoesNotUploadOrAddBanner()
        {
            //Arrange
            var context = new BannerCommandTestContext();
            var command = new BannerCommandInput().Create(null);

            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(command, default);

            //Assert
            await action.Should().ThrowExactlyAsync<InvalidCommandException>();
            context.Files.ReceivedCalls().Should().BeEmpty();
            context.Banners.ReceivedCalls().Should().BeEmpty();
            context.Content.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public async Task Handle_WhenAddFails_CompensatesNewFileWithoutSaving()
        {
            //Arrange
            var context = new BannerCommandTestContext();
            var failure = new IOException("Test add failure");
            context.Banners.When(repository => repository.Add(Arg.Any<Banner>())).Do(_ => throw failure);

            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(context.Create(), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<IOException>();
            error.Which.Should().BeSameAs(failure);
            await context.Files.Received(1).DeleteAsync(StorageAreas.Banners, "new.jpg", CancellationToken.None);
            await context.Banners.DidNotReceiveWithAnyArgs().Save(default);
        }

        [Fact]
        public async Task Handle_WhenCanceledDuringAdd_CompensatesNewFileWithoutSaving()
        {
            //Arrange
            var context = new BannerCommandTestContext();
            using var source = new CancellationTokenSource();
            context.Banners.When(repository => repository.Add(Arg.Any<Banner>())).Do(_ => source.Cancel());

            //Acct
            Func<Task> action = () => context.CreateHandler().Handle(context.Create(), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            context.Banners.Received(1).Add(Arg.Any<Banner>());
            await context.Banners.DidNotReceiveWithAnyArgs().Save(default);
            await context.Files.Received(1).DeleteAsync(StorageAreas.Banners, "new.jpg", CancellationToken.None);
        }
    }
}