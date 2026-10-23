using Shop.Domain.Identity.Roles.Enums;
namespace Shop.Query.Security
{
    public sealed class QueryAccess
    {
        private readonly IQueryIdentity _identity;
        public QueryAccess(IQueryIdentity identity) => _identity = identity;
        public bool IsAdministrator => _identity.IsAdministrator;
        public long? UserId => _identity.UserId;
        public bool HasPermission(Permission permission) => _identity.HasPermission(permission);

        public void RequireAdministrator(Permission permission = Permission.ManageUsers)
        {
            if (!HasPermission(permission)) throw new QueryAccessDeniedException();
        }

        public void RequireUser(long userId, Permission? permission = null)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(userId, 1);
            if (!IsAdministrator && !(permission.HasValue && HasPermission(permission.Value)) && _identity.UserId != userId) throw new QueryAccessDeniedException();
        }

        public void RequireSeller(long sellerId)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(sellerId, 1);
            if (!IsAdministrator && _identity.SellerId != sellerId) throw new QueryAccessDeniedException();
        }

        public long? ScopeUser(long? requested)
        {
            if (requested.HasValue)
            {
                RequireUser(requested.Value, Permission.ManageOrders);
                return requested;
            }

            if (HasPermission(Permission.ManageOrders)) return null;
            if (_identity.UserId is not > 0) throw new QueryAccessDeniedException();
            return _identity.UserId;
        }
    }
}