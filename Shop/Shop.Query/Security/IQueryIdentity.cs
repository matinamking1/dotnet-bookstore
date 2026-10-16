namespace Shop.Query.Security
{
    // Supplied by the trusted host from authenticated identity, never model-bound from query input.
    public interface IQueryIdentity
    {
        long? UserId { get; }
        long? SellerId { get; }
        bool IsAdministrator { get; }
    }

    internal sealed class AnonymousQueryIdentity : IQueryIdentity
    {
        public long? UserId => null;
        public long? SellerId => null;
        public bool IsAdministrator => false;
    }
}
