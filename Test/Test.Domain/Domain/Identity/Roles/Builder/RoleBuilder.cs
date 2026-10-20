using NSubstitute;
using Shop.Domain.Identity.Roles;
using Shop.Domain.Identity.Roles.Services;

namespace Test.Domain.Domain.Identity.Roles.Builder
{
    internal sealed class RoleBuilder
    {
        private readonly IRoleDomainService _service = Substitute.For<IRoleDomainService>();
        private string _title = "Test Role";
        private List<RolePermission> _permissions = new();
        private bool _usePermissionsConstructor;

        public RoleBuilder()
        {
            _service.TitleIsExist(Arg.Any<string>()).Returns(false);
        }

        public RoleBuilder SetTitle(string title)
        {
            _title = title;
            return this;
        }

        public RoleBuilder SetPermissions(List<RolePermission> permissions)
        {
            _permissions = permissions;
            _usePermissionsConstructor = true;
            return this;
        }

        public RoleBuilder SetServiceTitleIsExist(bool exists)
        {
            _service.TitleIsExist(Arg.Any<string>()).Returns(exists);
            return this;
        }

        public Role Build()
        {
            return _usePermissionsConstructor
                ? new Role(_title, _permissions, _service)
                : new Role(_title, _service);
        }
    }
}