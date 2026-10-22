using Common.Application;
using Common.Domain.Exceptions;
using FluentAssertions;
using NSubstitute;
using Shop.Application.Customers.Users.EditAddress;
using Shop.Domain.Customers.Users;
using Test.Application.Customers.Users.Support;

namespace Test.Application.Customers.Users.EditAddress
{
    public class EditUserAddressCommandHandlerTests
    {
        [Theory]
        [MemberData(nameof(EditUserAddressCommandValidatorTests.ValidCommands),
            MemberType = typeof(EditUserAddressCommandValidatorTests))]
        public async Task Handle_WhenValid_UpdatesOnlyRequestedStateAndSaves(EditUserAddressCommand command)
        {
            //Arrange
            var context = new UserCommandTestContext();
            var user = context.ExistingUser(true);
            var version = user.Version;
            using var source = new CancellationTokenSource();

            //Acct
            var result = await context.EditAddressHandler().Handle(command, source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            var address = user.Addresses.Single(address => address.Id == 7);
            user.Addresses.Should().HaveCount(2);
            address.ActiveAddress.Should().BeTrue();
            address.UserId.Should().Be(42);
            address.CityId.Should().Be(command.CityId);
            address.Name.Should().Be(command.Name.Trim());
            address.Family.Should().Be(command.Family.Trim());
            address.PostalAddress.Should().Be(command.PostalAddress.Trim());
            address.PostalCode.Should().Be(command.PostalCode);
            address.NationalCode.Should().Be(command.NationalCode);
            address.PhoneNumber.Should().Be(command.PhoneNumber.Trim());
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
            var result = await context.EditAddressHandler().Handle(context.EditAddress(), default);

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
                context.EditAddressHandler().Handle(context.EditAddress(), new CancellationToken(true));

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
            Func<Task> action = () => context.EditAddressHandler().Handle(context.EditAddress(), source.Token);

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
            Func<Task> action = () => context.EditAddressHandler().Handle(context.EditAddress(), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<IOException>();
            error.Which.Should().BeSameAs(failure);
            await context.Users.Received(failSave ? 1 : 0).Save(default);
        }

        public static IEnumerable<object[]> InvalidDomainCommands() => EditUserAddressCommandValidatorTests
            .InvalidCommands()
            .Where(row => (string)row[1] is not "UserId" and not "UserGeneralInformationId" &&
                          !((string)row[1] is "Name" or "Family" &&
                            (((EditUserAddressCommand)row[0]).Name?.Trim().Length == 1 ||
                             ((EditUserAddressCommand)row[0]).Family?.Trim().Length == 1)));

        [Theory]
        [MemberData(nameof(InvalidDomainCommands))]
        public async Task Handle_WhenDomainInputIsInvalid_DoesNotMutateOrSave(EditUserAddressCommand command,
            string property)
        {
            //Arrange
            var context = new UserCommandTestContext();
            var user = context.ExistingUser(true);
            var version = user.Version;
            var addresses = user.Addresses.Select(address => address.PostalAddress).ToArray();

            //Acct
            Func<Task> action = () => context.EditAddressHandler().Handle(command, default);

            //Assert
            await action.Should().ThrowAsync<InvalidDomainException>("{0} is invalid", property);
            user.Version.Should().Be(version);
            user.Name.Should().Be("Original");
            user.Addresses.Select(address => address.PostalAddress).Should().Equal(addresses);
            await context.Users.DidNotReceiveWithAnyArgs().Save(default);
        }


        [Fact]
        public async Task Handle_WhenAddressIsOutsideUserRoot_DoesNotMutateOrSave()
        {
            //Arrange
            var context = new UserCommandTestContext();
            var user = context.ExistingUser(true);
            var version = user.Version;
            var command = new AddressCommandInput { Id = 99 }.EditAddress();

            //Acct
            Func<Task> action = () => context.EditAddressHandler().Handle(command, default);

            //Assert
            await action.Should().ThrowExactlyAsync<NullOrEmptyDomainException>();
            user.Version.Should().Be(version);
            user.Addresses.Should().HaveCount(2);
            user.Addresses[0].PostalAddress.Should().Be("Original address");
            user.Addresses[1].PostalAddress.Should().Be("Other address");
            await context.Users.DidNotReceiveWithAnyArgs().Save(default);
        }


        [Fact]
        public async Task Handle_WhenEditingAddress_PreservesOtherAddressAndSelection()
        {
            //Arrange
            var context = new UserCommandTestContext();
            var user = context.ExistingUser(true);
            var other = user.Addresses[1];

            //Acct
            var result = await context.EditAddressHandler().Handle(context.EditAddress(), default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            user.Addresses[1].Should().BeSameAs(other);
            other.CityId.Should().Be(2);
            other.PostalAddress.Should().Be("Other address");
            other.ActiveAddress.Should().BeFalse();
            user.Addresses[0].ActiveAddress.Should().BeTrue();
            await context.Users.Received(1).Save(default);
        }
    }
}