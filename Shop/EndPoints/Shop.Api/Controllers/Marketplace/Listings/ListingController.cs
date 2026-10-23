using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shop.Api.Shared;
using Shop.Presentation.Facade.Marketplace.Listings;
using Shop.Presentation.Facade.Marketplace.Listings.Requests;

namespace Shop.Api.Controllers.Marketplace.Listings
{
    [Route("api/v1")]
    public sealed class ListingController : ApiControllerBase
    {
        private readonly IListingFacade _facade;
        public ListingController(IListingFacade facade) => _facade = facade;

        [HttpPost("seller/me/listings")]
        [Authorize]
        public async Task<IActionResult> CreateListing([FromBody] CreateListingRequest request, CancellationToken cancellationToken) =>
            Write(await _facade.CreateListingAsync(request, cancellationToken), created: true);

        [HttpPut("seller/me/listings/{listingId:long}")]
        [Authorize]
        public async Task<IActionResult> EditListing([FromRoute] long listingId, [FromBody] EditListingRequest request, CancellationToken cancellationToken) =>
            Write(await _facade.EditListingAsync(listingId, request, cancellationToken), created: false);

        [HttpGet("listings/{listingId:long}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetListingById(CancellationToken cancellationToken, [FromRoute] long listingId) =>
            Read(await _facade.GetListingByIdAsync(listingId, cancellationToken));

        [HttpGet("books/{bookId:long}/offers")]
        [AllowAnonymous]
        public async Task<IActionResult> GetBookOffers(CancellationToken cancellationToken, [FromRoute] long bookId, [FromQuery] int page = 1, [FromQuery] int take = 20) =>
            Read(await _facade.GetBookOffersAsync(bookId, page, take, cancellationToken));

        [HttpGet("seller/me/listings")]
        [Authorize]
        public async Task<IActionResult> GetSellerListings(CancellationToken cancellationToken, [FromQuery] int page = 1, [FromQuery] int take = 20) =>
            Read(await _facade.GetSellerListingsAsync(page, take, cancellationToken));
        [HttpPost("seller/me/listing-images")]
        [Authorize]
        [Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("uploads")]
        public async Task<IActionResult> UploadImage([FromForm] UploadListingImageRequest request, CancellationToken cancellationToken) =>
            StatusCode(201, new { FileName = await _facade.UploadImageAsync(request, cancellationToken) });
    }
}
