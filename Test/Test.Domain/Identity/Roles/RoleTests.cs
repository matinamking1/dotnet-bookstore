using Common.Domain;
using Common.Domain.Exceptions;
using NSubstitute;
using Shop.Domain.Identity.Roles;
using Shop.Domain.Identity.Roles.Enums;
using Shop.Domain.Identity.Roles.Services;
using Test.Domain.Identity.Roles.Builder;

namespace Test.Domain.Identity.Roles
{
    public class RoleTests
    {
        [Theory]
        [InlineData(1)]
        [InlineData(60)]
        public void Constructor_ShouldAcceptBoundaryTitleLengths(int length)
        {
            //Arrange
            var title = new string('a', length);

            //Acct
            var role = new RoleBuilder().SetTitle(title).Build();

            //Assert
            Assert.Equal(title, role.Title);
            Assert.Empty(role.RolePermissions);
            Assert.Equal(0L, role.Id);
            Assert.NotEqual(default, role.CreatedAt);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void Constructor_ShouldTrimTitleAndCheckNormalizedTitle(bool withPermissions)
        {
            //Arrange
            var service = Substitute.For<IRoleDomainService>();

            //Acct
            var role = withPermissions
                ? new Role("  Librarian  ", new List<RolePermission>(), service)
                : new Role("  Librarian  ", service);

            //Assert
            Assert.Equal("Librarian", role.Title);
            service.Received(1).TitleIsExist("Librarian");
            Assert.Single(service.ReceivedCalls());
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("\t\r\n")]
        [InlineData("aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa")]
        public void Constructor_ShouldRejectInvalidTitleBeforeCheckingDuplicates(string? title)
        {
            //Arrange
            var service = Substitute.For<IRoleDomainService>();

            //Acct
            Action action = () => new Role(title!, service);

            //Assert
            Assert.Throws<InvalidDomainException>(action);
            service.DidNotReceive().TitleIsExist(Arg.Any<string>());
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void Constructor_ShouldRejectDuplicateTitle(bool withPermissions)
        {
            //Arrange
            var builder = new RoleBuilder().SetServiceTitleIsExist(true);
            if (withPermissions)
                builder.SetPermissions(new List<RolePermission>());

            //Acct
            Action action = () => builder.Build();

            //Assert
            Assert.Throws<InvalidDomainException>(action);
        }

        [Fact]
        public void Constructor_ShouldCopyPermissionsAndInputCollection()
        {
            //Arrange
            var input = new List<RolePermission>
                { PermissionFor(Permission.ManageCatalog), PermissionFor(Permission.ManageOrders) };
            var original = input.ToArray();

            //Acct
            var role = new RoleBuilder().SetPermissions(input).Build();
            input.Clear();

            //Assert
            Assert.Equal(new[] { Permission.ManageCatalog, Permission.ManageOrders },
                role.RolePermissions.Select(x => x.Permission));
            for (var index = 0; index < original.Length; index++)
            {
                Assert.NotSame(original[index], role.RolePermissions[index]);
                Assert.Equal(role.Id, role.RolePermissions[index].RoleId);
            }
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(2)]
        public void Constructor_ShouldRejectInvalidPermissionCollections(int scenario)
        {
            //Arrange
            var permissions = InvalidPermissions(scenario);
            var builder = new RoleBuilder().SetPermissions(permissions!);

            //Acct
            Action action = () => builder.Build();

            //Assert
            if (scenario == 2)
                Assert.Throws<InvalidDomainException>(action);
            else
                Assert.Throws<NullOrEmptyDomainException>(action);
        }

        [Fact]
        public void Edit_ShouldUpdateNormalizedTitleAndPreserveIdentityAndPermissions()
        {
            //Arrange
            var role = RoleWithPermission();
            SetId(role, 42);
            var createdAt = role.CreatedAt;
            var permission = Assert.Single(role.RolePermissions);
            var service = Substitute.For<IRoleDomainService>();

            //Acct
            role.Edit("  Manager  ", service);

            //Assert
            Assert.Equal("Manager", role.Title);
            service.Received(1).TitleIsExist("Manager");
            Assert.Equal(42L, role.Id);
            Assert.Equal(createdAt, role.CreatedAt);
            Assert.Same(permission, Assert.Single(role.RolePermissions));
        }

        [Fact]
        public void Edit_ShouldSkipDuplicateCheckWhenNormalizedTitleIsUnchanged()
        {
            //Arrange
            var role = new RoleBuilder().Build();
            var service = Substitute.For<IRoleDomainService>();
            service.TitleIsExist(Arg.Any<string>()).Returns(true);
            service.ClearReceivedCalls();

            //Acct
            role.Edit("  Test Role  ", service);

            //Assert
            Assert.Equal("Test Role", role.Title);
            service.DidNotReceive().TitleIsExist(Arg.Any<string>());
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("\t\n")]
        [InlineData("aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa")]
        public void Edit_ShouldPreserveStateAndSkipServiceWhenTitleIsInvalid(string? title)
        {
            //Arrange
            var role = RoleWithPermission();
            var permission = Assert.Single(role.RolePermissions);
            var service = Substitute.For<IRoleDomainService>();

            //Acct
            Action action = () => role.Edit(title!, service);

            //Assert
            Assert.Throws<InvalidDomainException>(action);
            Assert.Equal("Test Role", role.Title);
            Assert.Same(permission, Assert.Single(role.RolePermissions));
            service.DidNotReceive().TitleIsExist(Arg.Any<string>());
        }

        [Fact]
        public void Edit_ShouldPreserveStateWhenTitleIsDuplicate()
        {
            //Arrange
            var role = RoleWithPermission();
            var permission = Assert.Single(role.RolePermissions);
            var service = Substitute.For<IRoleDomainService>();
            service.TitleIsExist("Manager").Returns(true);

            //Acct
            Action action = () => role.Edit(" Manager ", service);

            //Assert
            Assert.Throws<InvalidDomainException>(action);
            Assert.Equal("Test Role", role.Title);
            Assert.Same(permission, Assert.Single(role.RolePermissions));
        }

        [Fact]
        public void Edit_ShouldPropagateServiceFailureAndPreserveState()
        {
            //Arrange
            var role = RoleWithPermission();
            var permission = Assert.Single(role.RolePermissions);
            var service = Substitute.For<IRoleDomainService>();
            var failure = new InvalidOperationException("Service unavailable");
            service.TitleIsExist(Arg.Any<string>()).Returns(_ => throw failure);

            //Acct
            Action action = () => role.Edit("Manager", service);

            //Assert
            Assert.Same(failure, Assert.Throws<InvalidOperationException>(action));
            Assert.Equal("Test Role", role.Title);
            Assert.Same(permission, Assert.Single(role.RolePermissions));
        }

        [Theory]
        [InlineData(0L)]
        [InlineData(42L)]
        public void AddPermissions_ShouldReplacePermissionsWithCopiesOwnedByRole(long roleId)
        {
            //Arrange
            var role = RoleWithPermission();
            SetId(role, roleId);
            var input = new List<RolePermission>
                { PermissionFor(Permission.ManageUsers), PermissionFor(Permission.ManageRoles) };
            var original = input.ToArray();
            var createdAt = role.CreatedAt;

            //Acct
            role.AddPermissions(input);
            input.Clear();

            //Assert
            Assert.Equal(new[] { Permission.ManageUsers, Permission.ManageRoles },
                role.RolePermissions.Select(x => x.Permission));
            for (var index = 0; index < original.Length; index++)
            {
                Assert.NotSame(original[index], role.RolePermissions[index]);
                Assert.Equal(roleId, role.RolePermissions[index].RoleId);
                Assert.Equal(0L, original[index].RoleId);
            }

            Assert.Equal(roleId, role.Id);
            Assert.Equal(createdAt, role.CreatedAt);
            Assert.Equal("Test Role", role.Title);
        }

        [Fact]
        public void AddPermissions_ShouldClearExistingPermissionsWhenInputIsEmpty()
        {
            //Arrange
            var role = RoleWithPermission();

            //Acct
            role.AddPermissions(new List<RolePermission>());

            //Assert
            Assert.Empty(role.RolePermissions);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(2)]
        public void AddPermissions_ShouldPreserveExistingPermissionsWhenInputIsInvalid(int scenario)
        {
            //Arrange
            var role = RoleWithPermission();
            var existing = Assert.Single(role.RolePermissions);
            var input = InvalidPermissions(scenario);

            //Acct
            Action action = () => role.AddPermissions(input!);

            //Assert
            if (scenario == 2)
                Assert.Throws<InvalidDomainException>(action);
            else
                Assert.Throws<NullOrEmptyDomainException>(action);
            Assert.Same(existing, Assert.Single(role.RolePermissions));
            Assert.Equal("Test Role", role.Title);
        }

        [Theory]
        [InlineData(0L)]
        [InlineData(42L)]
        public void AddPermission_ShouldAppendCopyAndAssignRoleId(long roleId)
        {
            //Arrange
            var role = RoleWithPermission();
            SetId(role, roleId);
            var existing = Assert.Single(role.RolePermissions);
            var input = PermissionFor(Permission.ManageOrders);
            SetId(input, 99);

            //Acct
            role.AddPermission(input);

            //Assert
            Assert.Equal(2, role.RolePermissions.Count);
            Assert.Same(existing, role.RolePermissions[0]);
            var added = role.RolePermissions[1];
            Assert.Equal(Permission.ManageOrders, added.Permission);
            Assert.Equal(roleId, added.RoleId);
            Assert.NotSame(input, added);
            Assert.Equal(0L, added.Id);
            Assert.Equal(99L, input.Id);
            Assert.Equal(0L, input.RoleId);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void AddPermission_ShouldPreserveStateWhenInputIsNullOrDuplicate(bool duplicate)
        {
            //Arrange
            var role = RoleWithPermission();
            var existing = Assert.Single(role.RolePermissions);
            var input = duplicate ? PermissionFor(Permission.ManageCatalog) : null;

            //Acct
            Action action = () => role.AddPermission(input!);

            //Assert
            if (duplicate)
                Assert.Throws<InvalidDomainException>(action);
            else
                Assert.Throws<NullOrEmptyDomainException>(action);
            Assert.Same(existing, Assert.Single(role.RolePermissions));
        }

        [Fact]
        public void AddPermission_ShouldAcceptAllDistinctDefinedPermissions()
        {
            //Arrange
            var role = new RoleBuilder().Build();
            var permissions = Enum.GetValues<Permission>();

            //Acct
            foreach (var permission in permissions)
                role.AddPermission(PermissionFor(permission));

            //Assert
            Assert.Equal(permissions, role.RolePermissions.Select(x => x.Permission));
        }

        [Fact]
        public void RemovePermission_ShouldRemoveOnlyMatchingEntity()
        {
            //Arrange
            var role = RoleWithPermission();
            role.AddPermission(PermissionFor(Permission.ManageOrders));
            SetId(role.RolePermissions[0], 11);
            SetId(role.RolePermissions[1], 12);
            var remaining = role.RolePermissions[1];

            //Acct
            role.RemovePermission(11);

            //Assert
            Assert.Same(remaining, Assert.Single(role.RolePermissions));
            Assert.Equal("Test Role", role.Title);
        }

        [Theory]
        [InlineData(-1L)]
        [InlineData(0L)]
        [InlineData(99L)]
        public void RemovePermission_ShouldPreserveStateWhenIdDoesNotExist(long id)
        {
            //Arrange
            var role = RoleWithPermission();
            var existing = Assert.Single(role.RolePermissions);
            SetId(existing, 11);

            //Acct
            Action action = () => role.RemovePermission(id);

            //Assert
            Assert.Throws<InvalidDomainException>(action);
            Assert.Same(existing, Assert.Single(role.RolePermissions));
        }

        [Fact]
        public void RemovePermission_ShouldRejectRepeatedRemovalAndAllowPermissionToBeAddedAgain()
        {
            //Arrange
            var role = RoleWithPermission();
            SetId(role.RolePermissions[0], 11);

            //Acct
            role.RemovePermission(11);

            //Assert
            Assert.Empty(role.RolePermissions);

            //Acct
            Action removeAgain = () => role.RemovePermission(11);

            //Assert
            Assert.Throws<InvalidDomainException>(removeAgain);
            Assert.Empty(role.RolePermissions);

            //Acct
            role.AddPermission(PermissionFor(Permission.ManageCatalog));

            //Assert
            Assert.Equal(Permission.ManageCatalog, Assert.Single(role.RolePermissions).Permission);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(2)]
        [InlineData(3)]
        public void RolePermissions_ShouldPreventExternalCollectionMutation(int operation)
        {
            //Arrange
            var role = RoleWithPermission();
            var existing = Assert.Single(role.RolePermissions);
            var collection = Assert.IsAssignableFrom<IList<RolePermission>>(role.RolePermissions);
            var replacement = PermissionFor(Permission.ManageOrders);

            //Acct
            Action action = operation switch
            {
                0 => () => collection.Add(replacement),
                1 => () => collection.Clear(),
                2 => () => collection.RemoveAt(0),
                _ => () => collection[0] = replacement
            };

            //Assert
            Assert.True(collection.IsReadOnly);
            Assert.Throws<NotSupportedException>(action);
            Assert.Same(existing, Assert.Single(role.RolePermissions));
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void Constructor_ShouldAcceptMaximumTitleLengthAfterTrimming(bool withPermissions)
        {
            //Arrange
            var title = new string('a', 60);
            var builder = new RoleBuilder().SetTitle($"  {title}  ");
            if (withPermissions)
                builder.SetPermissions(new List<RolePermission>());

            //Acct
            var role = builder.Build();

            //Assert
            Assert.Equal(title, role.Title);
            Assert.Empty(role.RolePermissions);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(60)]
        public void Edit_ShouldAcceptBoundaryTitleLengthsAfterTrimming(int length)
        {
            //Arrange
            var role = RoleWithPermission();
            var existing = Assert.Single(role.RolePermissions);
            var title = new string('a', length);
            var service = Substitute.For<IRoleDomainService>();

            //Acct
            role.Edit($"  {title}  ", service);

            //Assert
            Assert.Equal(title, role.Title);
            Assert.Same(existing, Assert.Single(role.RolePermissions));
            service.Received(1).TitleIsExist(title);
        }

        [Fact]
        public void RemovePermission_ShouldRejectMissingPermissionWhenCollectionIsEmpty()
        {
            //Arrange
            var role = new RoleBuilder().Build();

            //Acct
            Action action = () => role.RemovePermission(11);

            //Assert
            Assert.Throws<InvalidDomainException>(action);
            Assert.Empty(role.RolePermissions);
            Assert.Equal("Test Role", role.Title);
        }

        private static RolePermission PermissionFor(Permission permission) =>
            new RolePermissionBuilder().SetPermission(permission).Build();

        private static Role RoleWithPermission() => new RoleBuilder()
            .SetPermissions(new List<RolePermission> { PermissionFor(Permission.ManageCatalog) })
            .Build();

        private static List<RolePermission>? InvalidPermissions(int scenario) => scenario switch
        {
            0 => null,
            1 => new List<RolePermission> { PermissionFor(Permission.ManageOrders), null! },
            _ => new List<RolePermission>
                { PermissionFor(Permission.ManageOrders), PermissionFor(Permission.ManageOrders) }
        };

        private static void SetId(BaseEntity entity, long id)
        {
            var property = typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id));
            Assert.NotNull(property);
            property.SetValue(entity, id);
        }
        [Fact]
        public void EditWithPermissions_ShouldReplaceTitleAndCopyPermissions()
        {
            //Arrange
            var service = Substitute.For<IRoleDomainService>();
            var role = new RoleBuilder().SetTitle("Original").Build();
            typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id))?.SetValue(role, 42L);
            var permissions = new List<RolePermission> { new(Permission.ManageCatalog) };

            //Acct
            role.Edit(" Updated ", permissions, service);
            permissions.Clear();

            //Assert
            Assert.Equal("Updated", role.Title);
            var permission = Assert.Single(role.RolePermissions);
            Assert.Equal(Permission.ManageCatalog, permission.Permission);
            Assert.Equal(42L, permission.RoleId);
            service.Received(1).TitleIsExist("Updated");
        }

        [Theory]
        [InlineData("duplicate-permissions")]
        [InlineData("null-permissions")]
        [InlineData("null-item")]
        [InlineData("invalid-title")]
        [InlineData("duplicate-title")]
        [InlineData("service-failure")]
        public void EditWithPermissions_ShouldPreserveEntireRole_WhenValidationFails(string failure)
        {
            //Arrange
            var service = Substitute.For<IRoleDomainService>();
            var role = new Role("Original", new List<RolePermission> { new(Permission.ManageOrders) }, service);
            var original = role.RolePermissions[0];
            var title = failure == "invalid-title" ? " " : "Updated";
            var permissions = new List<RolePermission> { new(Permission.ManageCatalog) };
            if (failure == "duplicate-permissions") permissions.Add(new RolePermission(Permission.ManageCatalog));
            if (failure == "null-permissions") permissions = null!;
            if (failure == "null-item") permissions.Add(null!);
            if (failure == "duplicate-title") service.TitleIsExist("Updated").Returns(true);
            if (failure == "service-failure") service.TitleIsExist("Updated").Returns(_ => throw new InvalidOperationException("Service failure"));

            //Acct
            var error = Record.Exception(() => role.Edit(title, permissions, service));

            //Assert
            if (failure == "service-failure") Assert.IsType<InvalidOperationException>(error);
            else if (failure is "null-permissions" or "null-item") Assert.IsType<NullOrEmptyDomainException>(error);
            else Assert.IsType<InvalidDomainException>(error);
            Assert.Equal("Original", role.Title);
            Assert.Same(original, Assert.Single(role.RolePermissions));
        }

        [Fact]
        public void EditWithPermissions_ShouldAllowEmptyPermissionsAtDomainBoundary()
        {
            //Arrange
            var role = new RoleBuilder().Build();
            var service = Substitute.For<IRoleDomainService>();

            //Acct
            role.Edit("Updated", new List<RolePermission>(), service);

            //Assert
            Assert.Equal("Updated", role.Title);
            Assert.Empty(role.RolePermissions);
        }

    }
}