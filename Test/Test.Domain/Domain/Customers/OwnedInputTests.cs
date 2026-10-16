using Common.Domain.Exceptions;
using NSubstitute;
using Shop.Domain.Customers.Users;
using Shop.Domain.Customers.Users.Services;
using Shop.Domain.Identity.Roles;
using Shop.Domain.Identity.Roles.Enums;
using Shop.Domain.Identity.Roles.Services;

namespace Test.Domain.Domain.Customers
{
    public class OwnedInputTests
    {
        [Fact]
        public void Invalid_role_inputs_preserve_user_roles_and_version()
        {
            var user = User.Register("test@example.com", "hash", Substitute.For<IUserDomainService>());
            user.SetRole(new List<UserRole> { new(1) });
            var version = user.Version;
            Assert.Throws<NullOrEmptyDomainException>(() => user.SetRole(null!));
            Assert.Throws<NullOrEmptyDomainException>(() => user.SetRole(new List<UserRole> { null! }));
            Assert.Throws<NullOrEmptyDomainException>(() => user.AddAddress(null!));
            Assert.Throws<NullOrEmptyDomainException>(() => user.EditAddress(null!, 1));
            Assert.Equal(1L, Assert.Single(user.Roles).RoleId);
            Assert.Equal(version, user.Version);
            Assert.Empty(user.Addresses);
        }

        [Fact]
        public void Invalid_permission_inputs_preserve_existing_permissions()
        {
            var role = new Role("Role", Substitute.For<IRoleDomainService>());
            role.AddPermission(new RolePermission(Permission.ManageCatalog));
            Assert.Throws<NullOrEmptyDomainException>(() => role.AddPermission(null!));
            Assert.Throws<NullOrEmptyDomainException>(() => role.AddPermissions(null!));
            Assert.Throws<NullOrEmptyDomainException>(() => role.AddPermissions(new List<RolePermission> { null! }));
            Assert.Equal(Permission.ManageCatalog, Assert.Single(role.RolePermissions).Permission);
        }
    }
}
