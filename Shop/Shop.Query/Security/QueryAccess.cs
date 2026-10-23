namespace Shop.Query.Security
{
    public sealed class QueryAccess
    {
        private readonly IQueryIdentity _identity;
        public QueryAccess(IQueryIdentity identity) => _identity = identity;
        public bool IsAdministrator => _identity.IsAdministrator;
        public long? UserId => _identity.UserId;

        public void RequireAdministrator()
        {
            if (!IsAdministrator) throw new QueryAccessDeniedException();
        }

        public void RequireUser(long userId)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(userId, 1);
            if (!IsAdministrator && _identity.UserId != userId) throw new QueryAccessDeniedException();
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
                RequireUser(requested.Value);
                return requested;
            }

            if (IsAdministrator) return null;
            if (_identity.UserId is not > 0) throw new QueryAccessDeniedException();
            return _identity.UserId;
        }
    }
}