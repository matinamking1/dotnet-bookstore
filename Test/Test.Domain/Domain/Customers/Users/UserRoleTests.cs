using Common.Domain;
using Common.Domain.Exceptions;
using FluentAssertions;
using Shop.Domain.Customers.Users;
using Test.Domain.Domain.Customers.Users.Builder;

namespace Test.Domain.Domain.Customers.Users
{
    public class UserRoleTests
    {
        [Theory]
        [InlineData(1)]
        [InlineData(42)]
        [InlineData(long.MaxValue)]
        public void Constructor_ShouldAcceptPositiveRoleId_WithoutAssigningEntityOrOwnerIdentity(long roleId)
        {
            //Arrange
            var builder = new UserRoleBuilder().SetRoleId(roleId);

            //Acct
            var role = builder.Build();

            //Assert
            role.RoleId.Should().Be(roleId);
            role.Id.Should().Be(0);
            role.UserId.Should().Be(0);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(long.MinValue)]
        public void Constructor_ShouldRejectNonPositiveRoleId(long roleId)
        {
            //Arrange
            var builder = new UserRoleBuilder().SetRoleId(roleId);

            //Acct
            Action act = () => builder.Build();

            //Assert
            act.Should().ThrowExactly<InvalidDomainException>();
        }

        [Theory]
        [InlineData(0)]
        [InlineData(42)]
        public void SetRole_ShouldCreateOwnedCopy_WithoutReassigningInputEntity(long userId)
        {
            //Arrange
            var user = new UserBuilder().Build();
            var property = typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id));
            Assert.NotNull(property);
            property.SetValue(user, userId);
            var input = new UserRoleBuilder().SetRoleId(73).Build();
            var version = user.Version;

            //Acct
            user.SetRole(new List<UserRole> { input });

            //Assert
            var ownedRole = user.Roles.Single();
            ownedRole.Should().NotBeSameAs(input);
            ownedRole.RoleId.Should().Be(73);
            ownedRole.UserId.Should().Be(userId);
            input.UserId.Should().Be(0);
            input.RoleId.Should().Be(73);
            user.Version.Should().Be(version + 1);
        }

        [Theory]
        [InlineData(nameof(UserRole.RoleId))]
        [InlineData(nameof(UserRole.UserId))]
        public void Properties_ShouldNotExposePublicSetters(string propertyName)
        {
            //Arrange
            var property = typeof(UserRole).GetProperty(propertyName);
            Assert.NotNull(property);

            //Acct
            var publicSetter = property.GetSetMethod();

            //Assert
            publicSetter.Should().BeNull();
        }
    }
}