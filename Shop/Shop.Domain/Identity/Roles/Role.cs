using Common.Domain;
using Common.Domain.Exceptions;
using Shop.Domain.Identity.Roles.Services;

namespace Shop.Domain.Identity.Roles
{
    public sealed class Role : AggregateRoot
    {
        public string Title { get; private set; } = string.Empty;
        private readonly List<RolePermission> _rolePermission = new();
        public IReadOnlyList<RolePermission> RolePermissions => _rolePermission.AsReadOnly();

        private Role()
        {
        }

        public Role(string title, IRoleDomainService service) => Edit(title, service);

        public Role(string title, List<RolePermission> permissions, IRoleDomainService service) :
            this(title, service) =>
            AddPermissions(permissions);

        public void Edit(string title, IRoleDomainService service)
        {
            var validTitle = DomainGuard.Text(title, nameof(Title), 60);
            if (Title != validTitle && service.TitleIsExist(validTitle))
                throw new InvalidDomainException("نام نقش تکراری است");
            Title = validTitle;
        }

        public void Edit(string title, List<RolePermission> permissions, IRoleDomainService service)
        {
            var copy = CopyPermissions(permissions);
            Edit(title, service);
            _rolePermission.Clear();
            _rolePermission.AddRange(copy);
        }

        public void AddPermissions(List<RolePermission> permissions)
        {
            var copy = CopyPermissions(permissions);
            _rolePermission.Clear();
            _rolePermission.AddRange(copy);
        }

        private List<RolePermission> CopyPermissions(List<RolePermission> permissions)
        {
            permissions = DomainGuard.Items(permissions, nameof(permissions));
            if (permissions.Select(x => x.Permission).Distinct().Count() != permissions.Count)
                throw new InvalidDomainException("دسترسی تکراری است");
            return permissions.Select(x => new RolePermission(x.Permission) { RoleId = Id }).ToList();
        }

        public void AddPermission(RolePermission permission)
        {
            DomainGuard.Required(permission, nameof(permission));
            if (_rolePermission.Any(x => x.Permission == permission.Permission))
                throw new InvalidDomainException("دسترسی تکراری است");
            _rolePermission.Add(new RolePermission(permission.Permission) { RoleId = Id });
        }

        public void RemovePermission(long id)
        {
            var permission = _rolePermission.FirstOrDefault(x => x.Id == id)
                             ?? throw new InvalidDomainException("دسترسی وجود ندارد");
            _rolePermission.Remove(permission);
        }
    }
}