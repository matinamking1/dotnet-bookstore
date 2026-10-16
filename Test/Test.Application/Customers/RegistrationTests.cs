using Common.Application;
using Common.Application.Security;
using NSubstitute;
using Shop.Application.Customers.Users.Register;
using Shop.Domain.Customers.Users;
using Shop.Domain.Customers.Users.Repository;
using Shop.Domain.Customers.Users.Services;

namespace Test.Application.Customers
{
    public class RegistrationTests
    {
        [Fact]
        public async Task Registration_stores_a_password_hash_and_saves_the_new_user_once()
        {
            var users = Substitute.For<IUserRepository>();
            var service = Substitute.For<IUserDomainService>();
            User? added = null;
            users.When(x => x.Add(Arg.Any<User>())).Do(call => added = call.Arg<User>());
            var hasher = Substitute.For<IPasswordHasher>();
            hasher.Hash("test-password").Returns("server-hash");
            var result = await new RegisterUserCommandHandler(users, service, hasher)
                .Handle(new RegisterUserCommand("test@example.com", "test-password"), default);
            Assert.Equal(OperationResultStatus.Success, result.Status);
            Assert.NotNull(added);
            Assert.NotEqual("test-password", added.Password);
            Assert.Equal("server-hash", added.Password);
            hasher.Received(1).Hash("test-password");
            await users.Received(1).Save();
        }
    }
}
