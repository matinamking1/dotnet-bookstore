using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shop.Api.Shared;
using Shop.Presentation.Facade.Customers.Users;
using Shop.Presentation.Facade.Customers.Users.Requests;

namespace Shop.Api.Controllers.Customers.Users
{
    [Route("api/v1")]
    public sealed class UserController : ApiControllerBase
    {
        private readonly IUserFacade _facade;
        public UserController(IUserFacade facade) => _facade = facade;

        [HttpGet("admin/users/{userId:long}")]
        [Authorize(Policy = "ManageUsers")]
        public async Task<IActionResult> GetManagedUser(long userId, CancellationToken cancellationToken) =>
            Read(await _facade.GetManagedUserAsync(userId, cancellationToken));

        [HttpPost("users/me/addresses")]
        [Authorize]
        public async Task<IActionResult> AddUserAddress([FromBody] AddUserAddressRequest request, CancellationToken cancellationToken) =>
            Write(await _facade.AddUserAddressAsync(request, cancellationToken), created: true);

        [HttpPost("admin/users")]
        [Authorize(Policy = "ManageUsers")]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserRequest request, CancellationToken cancellationToken) =>
            Write(await _facade.CreateUserAsync(request, cancellationToken), created: true);

        [HttpPut("users/me")]
        [Authorize]
        [Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("uploads")]
        public async Task<IActionResult> EditUser([FromForm] EditUserRequest request, CancellationToken cancellationToken) =>
            Write(await _facade.EditUserAsync(request, cancellationToken), created: false);

        [HttpPut("users/me/addresses/{userGeneralInformationId:long}")]
        [Authorize]
        public async Task<IActionResult> EditUserAddress([FromRoute] long userGeneralInformationId, [FromBody] EditUserAddressRequest request, CancellationToken cancellationToken) =>
            Write(await _facade.EditUserAddressAsync(userGeneralInformationId, request, cancellationToken), created: false);

        [HttpDelete("users/me/addresses/{generalInformationId:long}")]
        [Authorize]
        public async Task<IActionResult> RemoveUserAddress([FromRoute] long generalInformationId, CancellationToken cancellationToken) =>
            Write(await _facade.RemoveUserAddressAsync(generalInformationId, cancellationToken), created: false);

        [HttpGet("admin/users")]
        [Authorize(Policy = "ManageUsers")]
        public async Task<IActionResult> GetUsers(CancellationToken cancellationToken, [FromQuery] int page = 1, [FromQuery] int take = 20, [FromQuery] string? text = null) =>
            Read(await _facade.GetUsersAsync(page, take, text, cancellationToken));

        [HttpGet("users/me")]
        [Authorize]
        public async Task<IActionResult> GetUserProfile(CancellationToken cancellationToken) =>
            Read(await _facade.GetUserProfileAsync(cancellationToken));
        [HttpPut("admin/users/{userId:long}/roles")]
        [Authorize(Policy = "ManageRoles")]
        public async Task<IActionResult> SetRoles(long userId, SetUserRolesRequest request, CancellationToken cancellationToken) =>
            Write(await _facade.SetRolesAsync(userId, request, cancellationToken));
    }
}
