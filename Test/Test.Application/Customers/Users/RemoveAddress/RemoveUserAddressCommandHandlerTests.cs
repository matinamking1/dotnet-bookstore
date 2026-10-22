using Common.Application;
using Common.Domain.Exceptions;
using FluentAssertions;
using NSubstitute;
using Shop.Application.Customers.Users.RemoveAddress;
using Shop.Domain.Customers.Users;
using Test.Application.Customers.Users.Support;

namespace Test.Application.Customers.Users.RemoveAddress
{
    public class RemoveUserAddressCommandHandlerTests
    {
        [Theory]
        [MemberData(nameof(RemoveUserAddressCommandValidatorTests.ValidCommands),
            MemberType = typeof(RemoveUserAddressCommandValidatorTests))]
        public async Task Handle_WhenValid_UpdatesOnlyRequestedStateAndSaves(RemoveUserAddressCommand command)
        {
            //Arrange
            var context = new UserCommandTestContext();
            var user = context.ExistingUser(true);
            var version = user.Version;
            using var source = new CancellationTokenSource();

            //Acct
            var result = await context.RemoveAddressHandler().Handle(command, source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            user.Addresses.Should().ContainSingle(address => address.Id == 8);
            user.Addresses.Should().NotContain(address => address.Id == 7);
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
            var result = await context.RemoveAddressHandler().Handle(context.RemoveAddress(), default);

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
            Func<Task> action = () =>
                context.RemoveAddressHandler().Handle(context.RemoveAddress(), new CancellationToken(true));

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
            var user = context.ExistingUser(true);
            var version = user.Version;
            var addressCount = user.Addresses.Count;
            using var source = new CancellationTokenSource();
            context.Users.GetTracking(42, source.Token).Returns(_ =>
            {
                source.Cancel();
                return Task.FromResult<User?>(user);
            });

            //Acct
            Func<Task> action = () => context.RemoveAddressHandler().Handle(context.RemoveAddress(), source.Token);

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
            context.ExistingUser(true);
            var failure = new IOException("Test persistence failure");
            if (failSave) context.Users.Save(default).Returns(Task.FromException<long>(failure));
            else
                context.Users.GetTracking(42, Arg.Any<CancellationToken>()).Returns(Task.FromException<User?>(failure));

            //Acct
            Func<Task> action = () => context.RemoveAddressHandler().Handle(context.RemoveAddress(), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<IOException>();
            error.Which.Should().BeSameAs(failure);
            await context.Users.Received(failSave ? 1 : 0).Save(default);
        }

        [Fact]
        public async Task Handle_WhenAddressIsOutsideUserRoot_DoesNotMutateOrSave()
        {
            //Arrange
            var context = new UserCommandTestContext();
            var user = context.ExistingUser(true);
            var version = user.Version;
            var command = new AddressCommandInput { Id = 99 }.RemoveAddress();

            //Acct
            Func<Task> action = () => context.RemoveAddressHandler().Handle(command, default);

            //Assert
            await action.Should().ThrowExactlyAsync<NullOrEmptyDomainException>();
            user.Version.Should().Be(version);
            user.Addresses.Should().HaveCount(2);
            user.Addresses[0].PostalAddress.Should().Be("Original address");
            user.Addresses[1].PostalAddress.Should().Be("Other address");
            await context.Users.DidNotReceiveWithAnyArgs().Save(default);
        }


        [Fact]
        public async Task Handle_WhenRemovingOtherAddress_PreservesSelectedAddress()
        {
            //Arrange
            var context = new UserCommandTestContext();
            var user = context.ExistingUser(true);
            var selected = user.Addresses[0];
            var command = new AddressCommandInput { Id = 8 }.RemoveAddress();

            //Acct
            var result = await context.RemoveAddressHandler().Handle(command, default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            user.Addresses.Should().ContainSingle().Which.Should().BeSameAs(selected);
            selected.ActiveAddress.Should().BeTrue();
            await context.Users.Received(1).Save(default);
        }
    }
}