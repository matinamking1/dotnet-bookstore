namespace Common.Application.Security
{
    public sealed record AccessTokens(string AccessToken, string RefreshToken, int ExpiresIn, string TokenType = "Bearer")
    {
        public override string ToString() => "AccessTokens { [redacted] }";
    }
}
