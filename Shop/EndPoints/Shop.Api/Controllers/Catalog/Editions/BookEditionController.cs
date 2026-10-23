using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shop.Api.Shared;
using Shop.Presentation.Facade.Catalog.Editions;
using Shop.Presentation.Facade.Catalog.Editions.Requests;

namespace Shop.Api.Controllers.Catalog.Editions
{
    [Route("api/v1")]
    public sealed class BookEditionController : ApiControllerBase
    {
        private readonly IBookEditionFacade _facade;
        public BookEditionController(IBookEditionFacade facade) => _facade = facade;

        [HttpPost("books/{bookId:long}/editions")]
        [Authorize(Policy = "ManageCatalog")]
        public async Task<IActionResult> CreateBookEdition([FromRoute] long bookId, [FromBody] CreateBookEditionRequest request, CancellationToken cancellationToken) =>
            Write(await _facade.CreateBookEditionAsync(bookId, request, cancellationToken), created: true);

        [HttpPut("editions/{id:long}")]
        [Authorize(Policy = "ManageCatalog")]
        public async Task<IActionResult> EditBookEdition([FromRoute] long id, [FromBody] EditBookEditionRequest request, CancellationToken cancellationToken) =>
            Write(await _facade.EditBookEditionAsync(id, request, cancellationToken), created: false);

        [HttpGet("books/{bookId:long}/editions")]
        [AllowAnonymous]
        public async Task<IActionResult> GetBookEditions(CancellationToken cancellationToken, [FromRoute] long bookId, [FromQuery] int page = 1, [FromQuery] int take = 20) =>
            Read(await _facade.GetBookEditionsAsync(bookId, page, take, cancellationToken));

        [HttpGet("editions/{editionId:long}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetBookEditionById(CancellationToken cancellationToken, [FromRoute] long editionId) =>
            Read(await _facade.GetBookEditionByIdAsync(editionId, cancellationToken));
    }
}
