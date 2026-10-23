namespace Shop.Presentation.Facade.Identity.Authentication
{
    public sealed record RegisterRequest(string Email, string Password)
    {
        public override string ToString() => "RegisterRequest { [redacted] }";
    }
}
