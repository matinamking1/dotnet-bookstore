using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shop.Api.Shared;
using Shop.Presentation.Facade.Customers.Wishlists;
using Shop.Presentation.Facade.Customers.Wishlists.Requests;

namespace Shop.Api.Controllers.Customers.Wishlists
{
    [Route("api/v1")]
    public sealed class WishlistController : ApiControllerBase
    {
        private readonly IWishlistFacade _facade;
        public WishlistController(IWishlistFacade facade) => _facade = facade;

        [HttpPost("users/me/wishlist/items")]
        [Authorize]
        public async Task<IActionResult> AddWishlistItem([FromBody] AddWishlistItemRequest request, CancellationToken cancellationToken) =>
            Write(await _facade.AddWishlistItemAsync(request, cancellationToken), created: false);

        [HttpDelete("users/me/wishlist/items/{itemId:long}")]
        [Authorize]
        public async Task<IActionResult> RemoveWishlistItem([FromRoute] long itemId, CancellationToken cancellationToken) =>
            Write(await _facade.RemoveWishlistItemAsync(itemId, cancellationToken), created: false);

        [HttpGet("users/me/wishlist")]
        [Authorize]
        public async Task<IActionResult> GetWishlist(CancellationToken cancellationToken, [FromQuery] int page = 1, [FromQuery] int take = 20) =>
            Read(await _facade.GetWishlistAsync(page, take, cancellationToken));

        [HttpGet("users/me/wishlist/matches")]
        [Authorize]
        public async Task<IActionResult> GetWishlistMatches(CancellationToken cancellationToken, [FromQuery] int page = 1, [FromQuery] int take = 20) =>
            Read(await _facade.GetWishlistMatchesAsync(page, take, cancellationToken));
    }
}
