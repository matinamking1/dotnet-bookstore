using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shop.Api.Shared;
using Shop.Presentation.Facade.Geography.Cities;
using Shop.Presentation.Facade.Geography.Cities.Requests;

namespace Shop.Api.Controllers.Geography.Cities
{
    [Route("api/v1")]
    public sealed class CityController : ApiControllerBase
    {
        private readonly ICityFacade _facade;
        public CityController(ICityFacade facade) => _facade = facade;

        [HttpPost("cities")]
        [Authorize(Policy = "ManageCatalog")]
        public async Task<IActionResult> CreateCity([FromBody] CreateCityRequest request, CancellationToken cancellationToken) =>
            Write(await _facade.CreateCityAsync(request, cancellationToken), created: true);

        [HttpPut("cities/{cityId:long}")]
        [Authorize(Policy = "ManageCatalog")]
        public async Task<IActionResult> EditCity([FromRoute] long cityId, [FromBody] EditCityRequest request, CancellationToken cancellationToken) =>
            Write(await _facade.EditCityAsync(cityId, request, cancellationToken), created: false);

        [HttpGet("cities")]
        [AllowAnonymous]
        public async Task<IActionResult> GetCities(CancellationToken cancellationToken, [FromQuery] long? stateId = null, [FromQuery] int page = 1, [FromQuery] int take = 20) =>
            Read(await _facade.GetCitiesAsync(stateId, page, take, cancellationToken));

        [HttpGet("cities/{id:long}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetCityById(CancellationToken cancellationToken, [FromRoute] long id) =>
            Read(await _facade.GetCityByIdAsync(id, cancellationToken));
    }
}
