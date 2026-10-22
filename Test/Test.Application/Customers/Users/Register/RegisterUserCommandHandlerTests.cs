using Common.Application;
using Common.Domain.Exceptions;
using FluentAssertions;
using NSubstitute;
using Shop.Application.Customers.Users.Register;
using Shop.Domain.Customers.Users;
using Test.Application.Customers.Users.Support;

namespace Test.Application.Customers.Users.Register
{
    public class RegisterUserCommandHandlerTests
    {
        [Theory]
        [MemberData(nameof(RegisterUserCommandValidatorTests.ValidCommands),
            MemberType = typeof(RegisterUserCommandValidatorTests))]
        public async Task Handle_WhenValid_HashesPasswordAndSavesUser(RegisterUserCommand command)
        {
            //Arrange
            var context = new UserCommandTestContext();
            using var source = new CancellationTokenSource();
            User? added = null;
            context.Users.When(repository => repository.Add(Arg.Any<User>())).Do(call => added = call.Arg<User>());

            //Acct
            var result = await context.RegisterHandler().Handle(command, source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            var user = added ?? throw new InvalidOperationException("No user was added.");
            user.Email.Should().Be(command.Email.Trim().ToLowerInvariant());
            user.Password.Should().Be("test-password-hash");
            user.Password.Should().NotBe(command.Password);
            user.AvatarName.Should().Be("avatar.png");
            user.Name.Should().BeNull();
            user.Family.Should().BeNull();
            user.PhoneNumber.Should().BeNull();
            user.Version.Should().Be(0);
            context.Hasher.Received(1).Hash(command.Password);
            context.Users.Received(1).Add(user);
            await context.Users.Received(1).Save(source.Token);
        }

        public static IEnumerable<object[]> InvalidDomainCommands() => RegisterUserCommandValidatorTests
            .InvalidCommands()
            .Where(row => (string)row[1] != "Password");

        [Theory]
        [MemberData(nameof(InvalidDomainCommands))]
        public async Task Handle_WhenDomainInputIsInvalid_DoesNotWrite(RegisterUserCommand command, string property)
        {
            //Arrange
            var context = new UserCommandTestContext();

            //Acct
            Func<Task> action = () => context.RegisterHandler().Handle(command, default);

            //Assert
            await action.Should().ThrowAsync<InvalidDomainException>("{0} is invalid", property);
            context.Users.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public async Task Handle_WhenEmailIsDuplicate_DoesNotSave()
        {
            //Arrange
            var context = new UserCommandTestContext();
            context.Domain.IsEmailExist("updated@example.test").Returns(true);

            //Acct
            Func<Task> action = () => context.RegisterHandler().Handle(context.Register(), default);

            //Assert
            await action.Should().ThrowAsync<InvalidDomainException>();
            context.Domain.Received(1).IsEmailExist("updated@example.test");
            context.Users.ReceivedCalls().Should().BeEmpty();
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task Handle_WhenAddOrSaveFails_PropagatesError(bool failSave)
        {
            //Arrange
            var context = new UserCommandTestContext();
            var failure = new IOException("Test persistence failure");
            if (failSave) context.Users.Save(default).Returns(Task.FromException<long>(failure));
            else context.Users.When(repository => repository.Add(Arg.Any<User>())).Do(_ => throw failure);

            //Acct
            Func<Task> action = () => context.RegisterHandler().Handle(context.Register(), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<IOException>();
            error.Which.Should().BeSameAs(failure);
            await context.Users.Received(failSave ? 1 : 0).Save(default);
        }

        [Fact]
        public async Task Handle_WhenHashingFails_DoesNotCallDomainOrRepository()
        {
            //Arrange
            var context = new UserCommandTestContext();
            var failure = new InvalidOperationException("Test hashing failure");
            context.Hasher.Hash(Arg.Any<string>()).Returns(_ => throw failure);

            //Acct
            Func<Task> action = () => context.RegisterHandler().Handle(context.Register(), default);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<InvalidOperationException>();
            error.Which.Should().BeSameAs(failure);
            context.Users.ReceivedCalls().Should().BeEmpty();
            context.Domain.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public async Task Handle_WhenAlreadyCanceled_DoesNotHashOrCallPorts()
        {
            //Arrange
            var context = new UserCommandTestContext();

            //Acct
            Func<Task> action = () => context.RegisterHandler().Handle(context.Register(), new CancellationToken(true));

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            context.Hasher.ReceivedCalls().Should().BeEmpty();
            context.Users.ReceivedCalls().Should().BeEmpty();
            context.Domain.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public async Task Handle_WhenCanceledDuringHashing_DoesNotConstructOrAddUser()
        {
            //Arrange
            var context = new UserCommandTestContext();
            using var source = new CancellationTokenSource();
            context.Hasher.Hash(Arg.Any<string>()).Returns(_ =>
            {
                source.Cancel();
                return "test-password-hash";
            });

            //Acct
            Func<Task> action = () => context.RegisterHandler().Handle(context.Register(), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            context.Users.ReceivedCalls().Should().BeEmpty();
            context.Domain.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public async Task Handle_WhenCanceledDuringAdd_DoesNotSave()
        {
            //Arrange
            var context = new UserCommandTestContext();
            using var source = new CancellationTokenSource();
            context.Users.When(repository => repository.Add(Arg.Any<User>())).Do(_ => source.Cancel());

            //Acct
            Func<Task> action = () => context.RegisterHandler().Handle(context.Register(), source.Token);

            //Assert
            await action.Should().ThrowAsync<OperationCanceledException>();
            await context.Users.DidNotReceiveWithAnyArgs().Save(default);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async Task Handle_WhenHasherReturnsInvalidValue_DoesNotStoreUser(string? hash)
        {
            //Arrange
            var context = new UserCommandTestContext();
            context.Hasher.Hash(Arg.Any<string>()).Returns(hash!);

            //Acct
            Func<Task> action = () => context.RegisterHandler().Handle(context.Register(), default);

            //Assert
            await action.Should().ThrowAsync<InvalidDomainException>();
            context.Users.ReceivedCalls().Should().BeEmpty();
        }
    }
}