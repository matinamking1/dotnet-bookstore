namespace Shop.Presentation.Facade.Identity.Authentication
{
    public sealed record ChangePasswordRequest(string CurrentPassword, string NewPassword)
    {
        public override string ToString() => "ChangePasswordRequest { [redacted] }";
    }
}
