using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shop.Api.Shared;
using Shop.Presentation.Facade.Catalog.Reviews;
using Shop.Presentation.Facade.Catalog.Reviews.Requests;
using Shop.Query.Catalog.Reviews.Index.Filters;

namespace Shop.Api.Controllers.Catalog.Reviews
{
    [Route("api/v1")]
    public sealed class ReviewController : ApiControllerBase
    {
        private readonly IReviewFacade _facade;
        public ReviewController(IReviewFacade facade) => _facade = facade;

        [HttpPatch("reviews/{id:long}/moderation")]
        [Authorize(Policy = "ManageCatalog")]
        public async Task<IActionResult> ChangeCommentStatus([FromRoute] long id, [FromBody] ChangeCommentStatusRequest request, CancellationToken cancellationToken) =>
            Write(await _facade.ChangeCommentStatusAsync(id, request, cancellationToken), created: false);

        [HttpPost("books/{bookId:long}/reviews")]
        [Authorize]
        public async Task<IActionResult> CreateComment([FromRoute] long bookId, [FromBody] CreateCommentRequest request, CancellationToken cancellationToken) =>
            Write(await _facade.CreateCommentAsync(bookId, request, cancellationToken), created: true);

        [HttpPut("reviews/{id:long}")]
        [Authorize]
        public async Task<IActionResult> EditComment([FromRoute] long id, [FromBody] EditCommentRequest request, CancellationToken cancellationToken) =>
            Write(await _facade.EditCommentAsync(id, request, cancellationToken), created: false);

        [HttpGet("reviews")]
        [AllowAnonymous]
        public async Task<IActionResult> GetComments(CancellationToken cancellationToken, [FromQuery] CommentFilterParam filter) =>
            Read(await _facade.GetCommentsAsync(filter, cancellationToken));

        [HttpGet("reviews/{commentId:long}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetCommentById(CancellationToken cancellationToken, [FromRoute] long commentId) =>
            Read(await _facade.GetCommentByIdAsync(commentId, cancellationToken));
    }
}
