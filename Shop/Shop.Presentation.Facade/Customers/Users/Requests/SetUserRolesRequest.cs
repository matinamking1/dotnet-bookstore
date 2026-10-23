namespace Shop.Presentation.Facade.Customers.Users.Requests
{
    public sealed record SetUserRolesRequest(IReadOnlyList<long> RoleIds)
    {
        public override string ToString() => "SetUserRolesRequest { [redacted] }";
    }
}
