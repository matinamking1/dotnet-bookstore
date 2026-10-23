using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shop.Api.Shared;
using Shop.Presentation.Facade.Identity.Roles;
using Shop.Presentation.Facade.Identity.Roles.Requests;

namespace Shop.Api.Controllers.Identity.Roles
{
    [Route("api/v1")]
    public sealed class RoleController : ApiControllerBase
    {
        private readonly IRoleFacade _facade;
        public RoleController(IRoleFacade facade) => _facade = facade;

        [HttpPost("roles")]
        [Authorize(Policy = "ManageRoles")]
        public async Task<IActionResult> CreateRole([FromBody] CreateRoleRequest request, CancellationToken cancellationToken) =>
            Write(await _facade.CreateRoleAsync(request, cancellationToken), created: true);

        [HttpPut("roles/{roleId:long}")]
        [Authorize(Policy = "ManageRoles")]
        public async Task<IActionResult> EditRole([FromRoute] long roleId, [FromBody] EditRoleRequest request, CancellationToken cancellationToken) =>
            Write(await _facade.EditRoleAsync(roleId, request, cancellationToken), created: false);

        [HttpGet("roles")]
        [Authorize(Policy = "ManageRoles")]
        public async Task<IActionResult> GetRoles(CancellationToken cancellationToken, [FromQuery] int page = 1, [FromQuery] int take = 20) =>
            Read(await _facade.GetRolesAsync(page, take, cancellationToken));

        [HttpGet("roles/{roleId:long}")]
        [Authorize(Policy = "ManageRoles")]
        public async Task<IActionResult> GetRoleById(CancellationToken cancellationToken, [FromRoute] long roleId) =>
            Read(await _facade.GetRoleByIdAsync(roleId, cancellationToken));
    }
}
