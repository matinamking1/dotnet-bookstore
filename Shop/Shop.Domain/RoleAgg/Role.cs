using Common.Domain;
using Common.Domain.Exceptions;
using Shop.Domain.RoleAgg.Services;

namespace Shop.Domain.RoleAgg
{
    public class Role : AggregateRoot
    {
        private string _title;

        public string Title
        {
            get => _title;
            private set
            {
                NullOrEmptyDomainException.CheckString(value, nameof(Title));
                _title = value;
            }
        }

        private List<RolePermission> _rolePermission = new();
        public IReadOnlyList<RolePermission> RolePermissions => _rolePermission;

        private Role()
        {
        }

        public Role(string title, IRoleDomainService roleDomainService)
        {
            if (roleDomainService.TitleIsExist(title))
            {
                throw new InvalidDomainException();
            }

            Title = title;
        }

        public Role(string title, List<RolePermission> rolePermissions, IRoleDomainService roleDomainService)
        {
            if (roleDomainService.TitleIsExist(title))
            {
                throw new InvalidDomainException();
            }

            Title = title;
            rolePermissions.ForEach(x => x.RoleId = Id);
            _rolePermission = rolePermissions;
        }

        public void Edit(string title)
        {
            Title = title;
        }

        public void AddPermissions(List<RolePermission> rolePermissions)
        {
            rolePermissions.ForEach(x => x.RoleId = Id);
            _rolePermission = rolePermissions;
        }

        public void AddPermission(RolePermission rolePermission)
        {
            if (_rolePermission.Any(x => x.Permission == rolePermission.Permission))
            {
                throw new InvalidDomainException("این دسترسی وجود دارد");
            }

            rolePermission.RoleId = Id;
            _rolePermission.Add(rolePermission);
        }

        public void RemovePermission(long rolePermissionId)
        {
            var rolePermission = CheckPermission(rolePermissionId);

            _rolePermission.Remove(rolePermission);
        }

        private RolePermission CheckPermission(long rolePermissionId)
        {
            var rolePermission = _rolePermission.FirstOrDefault(x => x.Id == rolePermissionId);

            if (rolePermission == null)
            {
                throw new InvalidDomainException("این دسترسی وجود ندارد");
            }

            return rolePermission;
        }
    }
}