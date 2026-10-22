using Common.Application;
using Common.Domain.Exceptions;
using FluentAssertions;
using NSubstitute;
using Shop.Application.Customers.Users.AddAddress;
using Shop.Domain.Customers.Users;
using Test.Application.Customers.Users.Support;

namespace Test.Application.Customers.Users.AddAddress
{
    public class AddUserAddressCommandHandlerTests
    {
        [Theory]
        [MemberData(nameof(AddUserAddressCommandValidatorTests.ValidCommands),
            MemberType = typeof(AddUserAddressCommandValidatorTests))]
        public async Task Handle_WhenValid_UpdatesOnlyRequestedStateAndSaves(AddUserAddressCommand command)
        {
            //Arrange
            var context = new UserCommandTestContext();
            var user = context.ExistingUser(false);
            var version = user.Version;
            using var source = new CancellationTokenSource();

            //Acct
            var result = await context.AddAddressHandler().Handle(command, source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            var address = user.Addresses.Single();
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
            var result = await context.AddAddressHandler().Handle(context.AddAddress(), default);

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
                context.AddAddressHandler().Handle(context.AddAddress(), new CancellationToken(true));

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
            Func<Task> action = () => context.AddAddressHandler().Handle(context.AddAddress(), source.Token);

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
            Func<Task> action = () => context.AddAddressHandler().Handle(context.AddAddress(), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<IOException>();
            error.Which.Should().BeSameAs(failure);
            await context.Users.Received(failSave ? 1 : 0).Save(default);
        }

        public static IEnumerable<object[]> InvalidDomainCommands() => AddUserAddressCommandValidatorTests
            .InvalidCommands()
            .Where(row => (string)row[1] is not "UserId" and not "UserGeneralInformationId" &&
                          !((string)row[1] is "Name" or "Family" &&
                            (((AddUserAddressCommand)row[0]).Name?.Trim().Length == 1 ||
                             ((AddUserAddressCommand)row[0]).Family?.Trim().Length == 1)));

        [Theory]
        [MemberData(nameof(InvalidDomainCommands))]
        public async Task Handle_WhenDomainInputIsInvalid_DoesNotMutateOrSave(AddUserAddressCommand command,
            string property)
        {
            //Arrange
            var context = new UserCommandTestContext();
            var user = context.ExistingUser(false);
            var version = user.Version;
            var addresses = user.Addresses.Select(address => address.PostalAddress).ToArray();

            //Acct
            Func<Task> action = () => context.AddAddressHandler().Handle(command, default);

            //Assert
            await action.Should().ThrowAsync<InvalidDomainException>("{0} is invalid", property);
            user.Version.Should().Be(version);
            user.Name.Should().Be("Original");
            user.Addresses.Select(address => address.PostalAddress).Should().Equal(addresses);
            await context.Users.DidNotReceiveWithAnyArgs().Save(default);
        }


        [Fact]
        public async Task Handle_WhenAddingAddress_PreservesExistingAddressesAndSelection()
        {
            //Arrange
            var context = new UserCommandTestContext();
            var user = context.ExistingUser(true);
            var first = user.Addresses[0];
            var second = user.Addresses[1];
            var version = user.Version;

            //Acct
            var result = await context.AddAddressHandler().Handle(context.AddAddress(), default);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            user.Addresses.Should().HaveCount(3);
            user.Addresses[0].Should().BeSameAs(first);
            user.Addresses[1].Should().BeSameAs(second);
            first.ActiveAddress.Should().BeTrue();
            second.PostalAddress.Should().Be("Other address");
            user.Addresses[2].UserId.Should().Be(42);
            user.Version.Should().Be(version + 1);
            await context.Users.Received(1).Save(default);
        }
    }
}