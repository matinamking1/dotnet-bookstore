using Common.Domain;
using Common.Domain.Exceptions;
using Shop.Domain.Identity.Roles.Enums;
using Test.Domain.Domain.Identity.Roles.Builder;

namespace Test.Domain.Domain.Identity.Roles
{
    public class RolePermissionTests
    {
        public static TheoryData<Permission> DefinedPermissions
        {
            get
            {
                var data = new TheoryData<Permission>();
                foreach (var permission in Enum.GetValues<Permission>())
                    data.Add(permission);
                return data;
            }
        }

        [Theory]
        [MemberData(nameof(DefinedPermissions))]
        public void Constructor_ShouldPreserveDefinedPermission(Permission permission)
        {
            //Arrange
            var builder = new RolePermissionBuilder().SetPermission(permission);

            //Acct
            var rolePermission = builder.Build();

            //Assert
            Assert.Equal(permission, rolePermission.Permission);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(7)]
        [InlineData(int.MinValue)]
        [InlineData(int.MaxValue)]
        public void Constructor_ShouldRejectUndefinedPermission(int permission)
        {
            //Arrange
            var builder = new RolePermissionBuilder().SetPermission((Permission)permission);

            //Acct
            Action action = () => builder.Build();

            //Assert
            Assert.Throws<InvalidDomainException>(action);
        }

        [Fact]
        public void Constructor_ShouldCreateUnsavedEntityWithoutOwnerAndWithUtcCreationTime()
        {
            //Arrange
            var builder = new RolePermissionBuilder();
            var before = DateTime.UtcNow;

            //Acct
            var rolePermission = builder.Build();
            var after = DateTime.UtcNow;

            //Assert
            Assert.IsAssignableFrom<BaseEntity>(rolePermission);
            Assert.Equal(0L, rolePermission.Id);
            Assert.Equal(0L, rolePermission.RoleId);
            Assert.Equal(DateTimeKind.Utc, rolePermission.CreatedAt.Kind);
            Assert.InRange(rolePermission.CreatedAt, before, after);
        }

        [Theory]
        [InlineData(0L)]
        [InlineData(42L)]
        public void AddToRole_ShouldAssignOwnershipToCopyWithoutChangingInput(long roleId)
        {
            //Arrange
            var role = new RoleBuilder().Build();
            var idProperty = typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id));
            Assert.NotNull(idProperty);
            idProperty.SetValue(role, roleId);
            var input = new RolePermissionBuilder().SetPermission(Permission.ManageRoles).Build();
            var createdAt = input.CreatedAt;

            //Acct
            role.AddPermission(input);

            //Assert
            var ownedPermission = Assert.Single(role.RolePermissions);
            Assert.NotSame(input, ownedPermission);
            Assert.Equal(roleId, ownedPermission.RoleId);
            Assert.Equal(Permission.ManageRoles, ownedPermission.Permission);
            Assert.Equal(0L, input.RoleId);
            Assert.Equal(0L, input.Id);
            Assert.Equal(createdAt, input.CreatedAt);
            Assert.Equal(Permission.ManageRoles, input.Permission);
        }
    }
}