namespace Shop.Query.Security
{
    // Supplied by the trusted host from authenticated identity, never model-bound from query input.
    public interface IQueryIdentity
    {
        long? UserId { get; }
        long? SellerId { get; }
        bool IsAdministrator { get; }
        bool HasPermission(Shop.Domain.Identity.Roles.Enums.Permission permission) => IsAdministrator;
    }

    internal sealed class AnonymousQueryIdentity : IQueryIdentity
    {
        public long? UserId => null;
        public long? SellerId => null;
        public bool IsAdministrator => false;
    }
}