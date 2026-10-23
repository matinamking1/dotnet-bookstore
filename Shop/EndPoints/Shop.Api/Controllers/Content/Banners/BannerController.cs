using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shop.Api.Shared;
using Shop.Domain.Content.Enums;
using Shop.Presentation.Facade.Content.Banners;
using Shop.Presentation.Facade.Content.Banners.Requests;

namespace Shop.Api.Controllers.Content.Banners
{
    [Route("api/v1")]
    public sealed class BannerController : ApiControllerBase
    {
        private readonly IBannerFacade _facade;
        public BannerController(IBannerFacade facade) => _facade = facade;

        [HttpPost("banners")]
        [Authorize(Policy = "ManageContent")]
        [Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("uploads")]
        public async Task<IActionResult> CreateBanner([FromForm] CreateBannerRequest request, CancellationToken cancellationToken) =>
            Write(await _facade.CreateBannerAsync(request, cancellationToken), created: true);

        [HttpPut("banners/{bannerId:long}")]
        [Authorize(Policy = "ManageContent")]
        [Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("uploads")]
        public async Task<IActionResult> EditBanner([FromRoute] long bannerId, [FromForm] EditBannerRequest request, CancellationToken cancellationToken) =>
            Write(await _facade.EditBannerAsync(bannerId, request, cancellationToken), created: false);

        [HttpGet("banners")]
        [AllowAnonymous]
        public async Task<IActionResult> GetBanners(CancellationToken cancellationToken, [FromQuery] int page = 1, [FromQuery] int take = 20, [FromQuery] Shop.Domain.Content.Enums.BannerPosition? position = null) =>
            Read(await _facade.GetBannersAsync(page, take, position, cancellationToken));

        [HttpGet("banners/{id:long}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetBannerById(CancellationToken cancellationToken, [FromRoute] long id) =>
            Read(await _facade.GetBannerByIdAsync(id, cancellationToken));
    }
}
