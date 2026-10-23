namespace Shop.Infrastructure.Security.Tokens
{
    public sealed class JwtAccessTokenOptions
    {
        public string Issuer { get; }
        public string Audience { get; }
        internal string PrivateKeyPem { get; }

        public JwtAccessTokenOptions(string issuer, string audience, string privateKeyPem)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(issuer);
            ArgumentException.ThrowIfNullOrWhiteSpace(audience);
            ArgumentException.ThrowIfNullOrWhiteSpace(privateKeyPem);
            Issuer = issuer;
            Audience = audience;
            PrivateKeyPem = privateKeyPem;
        }
    }
}
