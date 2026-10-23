namespace Shop.Presentation.Facade.Identity.Authentication
{
    public sealed record LoginRequest(string Email, string Password)
    {
        public override string ToString() => "LoginRequest { [redacted] }";
    }
}
