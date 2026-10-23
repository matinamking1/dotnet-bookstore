using System.Security.Claims;
using System.Text.Encodings.Web;
using Common.Application.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace Shop.Api.Security
{
    public sealed class BearerSessionHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        public const string SchemeName = "AccessSession";
        private readonly IAccessSessionService _sessions;
        public BearerSessionHandler(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger,
            UrlEncoder encoder, IAccessSessionService sessions) : base(options, logger, encoder) => _sessions = sessions;

        protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            var header = Request.Headers.Authorization.ToString();
            if (string.IsNullOrEmpty(header)) return AuthenticateResult.NoResult();
            if (!header.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                return AuthenticateResult.Fail("Invalid authentication scheme.");
            var account = await _sessions.AuthenticateAsync(header[7..], Context.RequestAborted);
            if (account == null) return AuthenticateResult.Fail("Invalid or expired credentials.");
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, account.UserId.ToString(System.Globalization.CultureInfo.InvariantCulture)),
                new("session_id", account.SessionId.ToString("N"))
            };
            if (account.SellerId.HasValue) claims.Add(new Claim("seller_id", account.SellerId.Value.ToString(System.Globalization.CultureInfo.InvariantCulture)));
            claims.AddRange(account.Permissions.Select(permission => new Claim("permission", permission.ToString(System.Globalization.CultureInfo.InvariantCulture))));
            return AuthenticateResult.Success(new AuthenticationTicket(
                new ClaimsPrincipal(new ClaimsIdentity(claims, SchemeName)), SchemeName));
        }

        protected override Task HandleChallengeAsync(AuthenticationProperties properties)
        {
            Response.StatusCode = StatusCodes.Status401Unauthorized;
            Response.Headers.WWWAuthenticate = "Bearer";
            return Task.CompletedTask;
        }
    }
}
