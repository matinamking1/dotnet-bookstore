using System.Globalization;
using System.Security.Cryptography;
using Common.Application.Security;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Shop.Infrastructure.Security.Tokens
{
    public sealed class JwtAccessTokenService : IAccessTokenService, IDisposable
    {
        private readonly RSA _rsa;
        private readonly JwtAccessTokenOptions _options;
        private readonly TimeProvider _time;
        private readonly SigningCredentials _credentials;
        private readonly JsonWebTokenHandler _handler = new() { MapInboundClaims = false, MaximumTokenSizeInBytes = 4096 };
        private readonly TokenValidationParameters _validation;

        public JwtAccessTokenService(JwtAccessTokenOptions options, TimeProvider time)
        {
            ArgumentNullException.ThrowIfNull(options);
            ArgumentNullException.ThrowIfNull(time);
            _options = options;
            _time = time;
            _rsa = RSA.Create();
            try
            {
                _rsa.ImportFromPem(options.PrivateKeyPem);
                if (_rsa.KeySize < 2048) throw new ArgumentException("JWT RSA keys must contain at least 2048 bits.");
                // Issuance requires a private key; accepting a public-only PEM would fail later at login.
                _rsa.ExportParameters(true);
                var key = new RsaSecurityKey(_rsa)
                {
                    KeyId = Convert.ToHexString(SHA256.HashData(_rsa.ExportSubjectPublicKeyInfo()))[..16]
                };
                _credentials = new SigningCredentials(key, SecurityAlgorithms.RsaSha256);
                _validation = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = key,
                    RequireSignedTokens = true,
                    ValidAlgorithms = new[] { SecurityAlgorithms.RsaSha256 },
                    ValidateIssuer = true,
                    ValidIssuer = options.Issuer,
                    ValidateAudience = true,
                    ValidAudience = options.Audience,
                    RequireExpirationTime = true,
                    ValidateLifetime = true,
                    ValidTypes = new[] { "at+jwt" },
                    ClockSkew = TimeSpan.Zero,
                    LifetimeValidator = (notBefore, expires, _, _) => expires.HasValue && notBefore.HasValue &&
                        notBefore.Value <= _time.GetUtcNow().UtcDateTime && expires.Value > _time.GetUtcNow().UtcDateTime
                };
            }
            catch
            {
                _rsa.Dispose();
                throw;
            }
        }

        public string Create(long userId, Guid sessionId, DateTime expiresAt)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(userId, 1);
            if (sessionId == Guid.Empty) throw new ArgumentException("A session identifier is required.", nameof(sessionId));
            var now = _time.GetUtcNow().UtcDateTime;
            if (expiresAt.Kind != DateTimeKind.Utc || expiresAt <= now)
                throw new ArgumentException("Access token expiry must be a future UTC time.", nameof(expiresAt));
            return _handler.CreateToken(new SecurityTokenDescriptor
            {
                Issuer = _options.Issuer,
                Audience = _options.Audience,
                IssuedAt = now,
                NotBefore = now,
                Expires = expiresAt,
                TokenType = "at+jwt",
                SigningCredentials = _credentials,
                Claims = new Dictionary<string, object>
                {
                    ["sub"] = userId.ToString(CultureInfo.InvariantCulture),
                    ["sid"] = sessionId.ToString("N"),
                    ["jti"] = Guid.NewGuid().ToString("N")
                }
            });
        }

        public async Task<AccessTokenIdentity?> ValidateAsync(string token, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (string.IsNullOrEmpty(token) || token.Length > 4096) return null;
            var result = await _handler.ValidateTokenAsync(token, _validation);
            cancellationToken.ThrowIfCancellationRequested();
            if (!result.IsValid || !result.Claims.TryGetValue("sub", out var subject) ||
                !long.TryParse(subject?.ToString(), NumberStyles.None, CultureInfo.InvariantCulture, out var userId) || userId <= 0 ||
                !result.Claims.TryGetValue("sid", out var session) || !Guid.TryParseExact(session?.ToString(), "N", out var sessionId) || sessionId == Guid.Empty ||
                !result.Claims.TryGetValue("jti", out var tokenId) || !Guid.TryParseExact(tokenId?.ToString(), "N", out _)) return null;
            return new AccessTokenIdentity(userId, sessionId);
        }

        public void Dispose() => _rsa.Dispose();
    }
}
