using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shop.Api.Shared;
using Shop.Domain.Marketplace.Listings.Enums;
using Shop.Presentation.Facade.Catalog.Books;
using Shop.Presentation.Facade.Catalog.Books.Requests;

namespace Shop.Api.Controllers.Catalog.Books
{
    [Route("api/v1")]
    public sealed class BookController : ApiControllerBase
    {
        private readonly IBookFacade _facade;
        public BookController(IBookFacade facade) => _facade = facade;

        [HttpPost("books/{bookId:long}/images")]
        [Authorize(Policy = "ManageCatalog")]
        [Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("uploads")]
        public async Task<IActionResult> AddBookImage([FromRoute] long bookId, [FromForm] AddBookImageRequest request, CancellationToken cancellationToken) =>
            Write(await _facade.AddBookImageAsync(bookId, request, cancellationToken), created: false);

        [HttpPost("books")]
        [Authorize(Policy = "ManageCatalog")]
        [Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("uploads")]
        public async Task<IActionResult> CreateBook([FromForm] CreateBookRequest request, CancellationToken cancellationToken) =>
            Write(await _facade.CreateBookAsync(request, cancellationToken), created: true);

        [HttpPut("books/{bookId:long}")]
        [Authorize(Policy = "ManageCatalog")]
        [Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("uploads")]
        public async Task<IActionResult> EditBook([FromRoute] long bookId, [FromForm] EditBookRequest request, CancellationToken cancellationToken) =>
            Write(await _facade.EditBookAsync(bookId, request, cancellationToken), created: false);

        [HttpDelete("books/{bookId:long}/images/{bookImageId:long}")]
        [Authorize(Policy = "ManageCatalog")]
        public async Task<IActionResult> RemoveBookImage([FromRoute] long bookId, [FromRoute] long bookImageId, CancellationToken cancellationToken) =>
            Write(await _facade.RemoveBookImageAsync(bookId, bookImageId, cancellationToken), created: false);

        [HttpGet("books")]
        [Authorize(Policy = "ManageCatalog")]
        public async Task<IActionResult> GetBooks(CancellationToken cancellationToken, [FromQuery] int page = 1, [FromQuery] int take = 20, [FromQuery] string? text = null) =>
            Read(await _facade.GetBooksAsync(page, take, text, cancellationToken));

        [HttpGet("books/{bookId:long}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetBookById(CancellationToken cancellationToken, [FromRoute] long bookId) =>
            Read(await _facade.GetBookByIdAsync(bookId, cancellationToken));

        [HttpGet("book-offers")]
        [AllowAnonymous]
        public async Task<IActionResult> SearchBooks(CancellationToken cancellationToken, [FromQuery] string? text = null, [FromQuery] string? author = null, [FromQuery] string? publisher = null, [FromQuery] string? translator = null, [FromQuery] string? isbn = null, [FromQuery] BookCondition? condition = null, [FromQuery] decimal? maximumPrice = null, [FromQuery] int page = 1, [FromQuery] int take = 20) =>
            Read(await _facade.SearchBooksAsync(text, author, publisher, translator, isbn, condition, maximumPrice, page, take, cancellationToken));
    }
}
