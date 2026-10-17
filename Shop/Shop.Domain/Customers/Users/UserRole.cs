using Common.Domain;

namespace Shop.Domain.Customers.Users
{
    public sealed class UserRole : BaseEntity
    {
        public long UserId { get; internal set; }
        public long RoleId { get; private set; }

        public UserRole(long roleId)
        {
            RoleId = DomainGuard.Id(roleId, nameof(RoleId));
        }
    }
}
