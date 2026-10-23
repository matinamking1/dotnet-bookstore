using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Shop.Api.Shared;
using Shop.Presentation.Facade.Identity.Authentication;

namespace Shop.Api.Controllers.Identity.Authentication
{
    [Route("api/v1/auth")]
    [EnableRateLimiting("authentication")]
    public sealed class AuthenticationController : ApiControllerBase
    {
        private readonly IAuthenticationFacade _facade;
        public AuthenticationController(IAuthenticationFacade facade) => _facade = facade;
        [HttpPost("registrations")]
        [AllowAnonymous]
        public async Task<IActionResult> Register(RegisterRequest request, CancellationToken cancellationToken) =>
            Write(await _facade.RegisterAsync(request, cancellationToken), created: true);
        [HttpPost("tokens")]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginRequest request, CancellationToken cancellationToken)
        {
            var result = await _facade.LoginAsync(request, cancellationToken);
            return result == null ? Unauthorized() : Ok(result);
        }
        [HttpPost("tokens/refresh")]
        [AllowAnonymous]
        public async Task<IActionResult> Refresh(RefreshRequest request, CancellationToken cancellationToken)
        {
            var result = await _facade.RefreshAsync(request, cancellationToken);
            return result == null ? Unauthorized() : Ok(result);
        }
        [HttpDelete("sessions/current")]
        [Authorize]
        public async Task<IActionResult> Logout(CancellationToken cancellationToken)
        {
            await _facade.LogoutAsync(false, cancellationToken);
            return NoContent();
        }
        [HttpDelete("sessions")]
        [Authorize]
        public async Task<IActionResult> LogoutEverywhere(CancellationToken cancellationToken)
        {
            await _facade.LogoutAsync(true, cancellationToken);
            return NoContent();
        }
        [HttpPut("password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword(ChangePasswordRequest request, CancellationToken cancellationToken) =>
            await _facade.ChangePasswordAsync(request, cancellationToken) ? NoContent() : BadRequest();
        [HttpGet("session")]
        [Authorize]
        public IActionResult Current() => Ok(new
        {
            UserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value,
            SellerId = User.FindFirst("seller_id")?.Value,
            Permissions = User.FindAll("permission").Select(claim => claim.Value)
        });
    }
}
