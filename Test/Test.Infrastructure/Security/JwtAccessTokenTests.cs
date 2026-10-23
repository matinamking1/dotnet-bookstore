using System.Security.Cryptography;
using Common.Application.Security;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Shop.Infrastructure.Security.Tokens;

namespace Test.Infrastructure.Security
{
    public sealed class JwtAccessTokenTests
    {
        private const string Issuer = "https://issuer.example.test";
        private const string Audience = "shop-test";

        [Fact]
        public async Task Create_WhenValid_IssuesSignedJwtWithMinimalIdentityClaims()
        {
            //Arrange
            using var key = RSA.Create(2048);
            var clock = new TestClock();
            using var service = CreateService(key, clock);
            var sessionId = Guid.NewGuid();

            //Acct
            var token = service.Create(7, sessionId, clock.GetUtcNow().UtcDateTime.AddMinutes(15));
            var parsed = new JsonWebToken(token);
            var identity = await service.ValidateAsync(token, default);

            //Assert
            Assert.Equal(new AccessTokenIdentity(7, sessionId), identity);
            Assert.Equal(SecurityAlgorithms.RsaSha256, parsed.Alg);
            Assert.Equal("at+jwt", parsed.Typ);
            Assert.Equal(Issuer, parsed.Issuer);
            Assert.Contains(Audience, parsed.Audiences);
            Assert.NotEmpty(parsed.Id);
            Assert.False(parsed.TryGetClaim("email", out _));
            Assert.False(parsed.TryGetClaim("permission", out _));
        }

        [Theory]
        [InlineData("issuer")]
        [InlineData("audience")]
        [InlineData("signature")]
        [InlineData("unsigned")]
        [InlineData("algorithm")]
        [InlineData("expired")]
        [InlineData("not-yet-valid")]
        [InlineData("no-expiry")]
        [InlineData("subject")]
        [InlineData("session")]
        [InlineData("no-jti")]
        [InlineData("type")]
        public async Task Validate_WhenTokenViolatesTrustOrIdentityRules_RejectsIt(string fault)
        {
            //Arrange
            using var key = RSA.Create(2048);
            using var otherKey = RSA.Create(2048);
            var clock = new TestClock();
            using var service = CreateService(key, clock);
            var now = clock.GetUtcNow().UtcDateTime;
            var descriptor = new SecurityTokenDescriptor
            {
                Issuer = Issuer,
                Audience = Audience,
                TokenType = "at+jwt",
                IssuedAt = now,
                NotBefore = now,
                Expires = now.AddMinutes(15),
                SigningCredentials = new(new RsaSecurityKey(key), SecurityAlgorithms.RsaSha256),
                Claims = new Dictionary<string, object>
                {
                    ["sub"] = "7",
                    ["sid"] = Guid.NewGuid().ToString("N"),
                    ["jti"] = Guid.NewGuid().ToString("N")
                }
            };
            switch (fault)
            {
                case "issuer": descriptor.Issuer = "https://untrusted.example.test"; break;
                case "audience": descriptor.Audience = "another-api"; break;
                case "signature": descriptor.SigningCredentials = new(new RsaSecurityKey(otherKey), SecurityAlgorithms.RsaSha256); break;
                case "unsigned": descriptor.SigningCredentials = null; break;
                case "algorithm": descriptor.SigningCredentials = new(new SymmetricSecurityKey(RandomNumberGenerator.GetBytes(64)), SecurityAlgorithms.HmacSha256); break;
                case "expired": descriptor.NotBefore = now.AddHours(-1); descriptor.Expires = now; break;
                case "not-yet-valid": descriptor.NotBefore = now.AddMinutes(1); break;
                case "no-expiry": descriptor.Expires = null; break;
                case "subject": descriptor.Claims["sub"] = "0"; break;
                case "session": descriptor.Claims["sid"] = "invalid-session"; break;
                case "no-jti": descriptor.Claims.Remove("jti"); break;
                case "type": descriptor.TokenType = "JWT"; break;
            }
            var token = new JsonWebTokenHandler { SetDefaultTimesOnTokenCreation = false }.CreateToken(descriptor);

            //Acct
            var result = await service.ValidateAsync(token, default);

            //Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task Validate_WhenTimeReachesExpiry_RejectsTokenWithoutClockSkew()
        {
            //Arrange
            using var key = RSA.Create(2048);
            var clock = new TestClock();
            using var service = CreateService(key, clock);
            var token = service.Create(7, Guid.NewGuid(), clock.GetUtcNow().UtcDateTime.AddMinutes(15));

            //Acct
            clock.Now = clock.Now.AddMinutes(15);
            var identity = await service.ValidateAsync(token, default);

            //Assert
            Assert.Null(identity);
        }

        [Theory]
        [InlineData("")]
        [InlineData("not-a-jwt")]
        [InlineData("a.b.c")]
        public async Task Validate_WhenMalformed_ReturnsNoIdentity(string token)
        {
            //Arrange
            using var key = RSA.Create(2048);
            using var service = CreateService(key, new TestClock());

            //Acct
            var result = await service.ValidateAsync(token, default);

            //Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task Validate_WhenCanceled_PropagatesCancellation()
        {
            //Arrange
            using var key = RSA.Create(2048);
            using var service = CreateService(key, new TestClock());
            using var source = new CancellationTokenSource();
            source.Cancel();

            //Acct
            var action = () => service.ValidateAsync("token", source.Token);

            //Assert
            await Assert.ThrowsAnyAsync<OperationCanceledException>(action);
        }

        [Fact]
        public void Configure_WhenKeyIsPublicOnly_FailsBeforeIssuingTokens()
        {
            //Arrange
            using var key = RSA.Create(2048);
            var options = new JwtAccessTokenOptions(Issuer, Audience, key.ExportRSAPublicKeyPem());

            //Acct
            Action action = () => new JwtAccessTokenService(options, new TestClock());

            //Assert
            Assert.ThrowsAny<CryptographicException>(action);
        }

        private static JwtAccessTokenService CreateService(RSA key, TimeProvider time) =>
            new(new JwtAccessTokenOptions(Issuer, Audience, key.ExportRSAPrivateKeyPem()), time);

        private sealed class TestClock : TimeProvider
        {
            public DateTimeOffset Now { get; set; } = new(2026, 10, 23, 12, 0, 0, TimeSpan.Zero);
            public override DateTimeOffset GetUtcNow() => Now;
        }
    }
}
