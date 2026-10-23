using Common.Domain.Exceptions;
using NSubstitute;
using Shop.Domain.Customers.Users;
using Shop.Domain.Customers.Users.Services;
namespace Test.Domain.Domain.Customers.Users
{
    public sealed class UserPasswordHashTests
    {
        [Fact]
        public void ChangePasswordHash_WhenValid_ChangesTheHashAndSecurityVersion()
        {
            //Arrange
            var user = User.Register("user@example.test", "old-hash", Substitute.For<IUserDomainService>());
            var before = user.Version;

            //Acct
            user.ChangePasswordHash("new-hash");

            //Assert
            Assert.Equal("new-hash", user.Password);
            Assert.Equal(before + 1, user.Version);
        }
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public void ChangePasswordHash_WhenInvalid_PreservesHashAndVersion(string? hash)
        {
            //Arrange
            var user = User.Register("user@example.test", "old-hash", Substitute.For<IUserDomainService>());

            //Acct
            Action action = () => user.ChangePasswordHash(hash!);

            //Assert
            Assert.ThrowsAny<InvalidDomainException>(action);
            Assert.Equal("old-hash", user.Password);
            Assert.Equal(0, user.Version);
        }
    }
}
