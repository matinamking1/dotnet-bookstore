using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shop.Api.Shared;
using Shop.Presentation.Facade.Marketplace.Sellers;
using Shop.Presentation.Facade.Marketplace.Sellers.Requests;

namespace Shop.Api.Controllers.Marketplace.Sellers
{
    [Route("api/v1")]
    public sealed class SellerController : ApiControllerBase
    {
        private readonly ISellerFacade _facade;
        public SellerController(ISellerFacade facade) => _facade = facade;

        [HttpPatch("sellers/{sellerId:long}/status")]
        [Authorize(Policy = "ManageSellers")]
        public async Task<IActionResult> ChangeSellerStatus([FromRoute] long sellerId, [FromBody] ChangeSellerStatusRequest request, CancellationToken cancellationToken) =>
            Write(await _facade.ChangeSellerStatusAsync(sellerId, request, cancellationToken), created: false);

        [HttpPost("sellers")]
        [Authorize]
        public async Task<IActionResult> CreateSeller([FromBody] CreateSellerRequest request, CancellationToken cancellationToken) =>
            Write(await _facade.CreateSellerAsync(request, cancellationToken), created: true);

        [HttpPut("sellers/me")]
        [Authorize]
        public async Task<IActionResult> EditSeller([FromBody] EditSellerRequest request, CancellationToken cancellationToken) =>
            Write(await _facade.EditSellerAsync(request, cancellationToken), created: false);

        [HttpGet("sellers")]
        [AllowAnonymous]
        public async Task<IActionResult> GetSellers(CancellationToken cancellationToken, [FromQuery] int page = 1, [FromQuery] int take = 20) =>
            Read(await _facade.GetSellersAsync(page, take, cancellationToken));

        [HttpGet("sellers/{sellerId:long}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetSellerById(CancellationToken cancellationToken, [FromRoute] long sellerId) =>
            Read(await _facade.GetSellerByIdAsync(sellerId, cancellationToken));

        [HttpGet("sellers/me")]
        [Authorize]
        public async Task<IActionResult> GetSellerProfile(CancellationToken cancellationToken) =>
            Read(await _facade.GetSellerProfileAsync(cancellationToken));
    }
}
