using Common.Application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shop.Api.Shared;
using Shop.Presentation.Facade.Catalog.Authors;
using Shop.Presentation.Facade.Catalog.Authors.Requests;

namespace Shop.Api.Controllers.Catalog.Authors
{
    [Route("api/v1")]
    public sealed class AuthorController : ApiControllerBase
    {
        private readonly IAuthorFacade _facade;
        public AuthorController(IAuthorFacade facade) => _facade = facade;

        [HttpPost("authors")]
        [Authorize(Policy = "ManageCatalog")]
        public async Task<IActionResult> CreateAuthor([FromBody] CreateAuthorRequest request, CancellationToken cancellationToken)
        {
            var result = await _facade.CreateAuthorAsync(request, cancellationToken);
            return result.Status == OperationResultStatus.Success
                ? CreatedAtAction(nameof(GetAuthorById), new { authorId = result.Data }, result.Data)
                : Write(result);
        }

        [HttpPut("authors/{authorId:long}")]
        [Authorize(Policy = "ManageCatalog")]
        public async Task<IActionResult> EditAuthor([FromRoute] long authorId, [FromBody] EditAuthorRequest request, CancellationToken cancellationToken) =>
            Write(await _facade.EditAuthorAsync(authorId, request, cancellationToken), created: false);

        [HttpGet("authors")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAuthors(CancellationToken cancellationToken, [FromQuery] int page = 1, [FromQuery] int take = 20, [FromQuery] string? text = null) =>
            Read(await _facade.GetAuthorsAsync(page, take, text, cancellationToken));

        [HttpGet("authors/{authorId:long}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAuthorById(CancellationToken cancellationToken, [FromRoute] long authorId) =>
            Read(await _facade.GetAuthorByIdAsync(authorId, cancellationToken));

        [HttpGet("authors/{authorId:long}/books")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAuthorBooks(CancellationToken cancellationToken, [FromRoute] long authorId, [FromQuery] int page = 1, [FromQuery] int take = 20) =>
            Read(await _facade.GetAuthorBooksAsync(authorId, page, take, cancellationToken));
    }
}
