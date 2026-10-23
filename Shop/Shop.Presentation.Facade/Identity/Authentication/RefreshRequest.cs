namespace Shop.Presentation.Facade.Identity.Authentication
{
    public sealed record RefreshRequest(string RefreshToken)
    {
        public override string ToString() => "RefreshRequest { [redacted] }";
    }
}
