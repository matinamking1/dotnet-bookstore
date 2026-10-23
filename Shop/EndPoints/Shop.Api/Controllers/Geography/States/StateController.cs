using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shop.Api.Shared;
using Shop.Presentation.Facade.Geography.States;
using Shop.Presentation.Facade.Geography.States.Requests;

namespace Shop.Api.Controllers.Geography.States
{
    [Route("api/v1")]
    public sealed class StateController : ApiControllerBase
    {
        private readonly IStateFacade _facade;
        public StateController(IStateFacade facade) => _facade = facade;

        [HttpPost("states")]
        [Authorize(Policy = "ManageCatalog")]
        public async Task<IActionResult> CreateState([FromBody] CreateStateRequest request, CancellationToken cancellationToken) =>
            Write(await _facade.CreateStateAsync(request, cancellationToken), created: true);

        [HttpPut("states/{stateId:long}")]
        [Authorize(Policy = "ManageCatalog")]
        public async Task<IActionResult> EditState([FromRoute] long stateId, [FromBody] EditStateRequest request, CancellationToken cancellationToken) =>
            Write(await _facade.EditStateAsync(stateId, request, cancellationToken), created: false);

        [HttpGet("states")]
        [AllowAnonymous]
        public async Task<IActionResult> GetStates(CancellationToken cancellationToken, [FromQuery] int page = 1, [FromQuery] int take = 20) =>
            Read(await _facade.GetStatesAsync(page, take, cancellationToken));

        [HttpGet("states/{id:long}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetStateById(CancellationToken cancellationToken, [FromRoute] long id) =>
            Read(await _facade.GetStateByIdAsync(id, cancellationToken));
    }
}
