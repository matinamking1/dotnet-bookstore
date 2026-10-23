using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shop.Api.Shared;
using Shop.Presentation.Facade.Content.Sliders;
using Shop.Presentation.Facade.Content.Sliders.Requests;

namespace Shop.Api.Controllers.Content.Sliders
{
    [Route("api/v1")]
    public sealed class SliderController : ApiControllerBase
    {
        private readonly ISliderFacade _facade;
        public SliderController(ISliderFacade facade) => _facade = facade;

        [HttpPost("sliders")]
        [Authorize(Policy = "ManageContent")]
        [Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("uploads")]
        public async Task<IActionResult> CreateSlider([FromForm] CreateSliderRequest request, CancellationToken cancellationToken) =>
            Write(await _facade.CreateSliderAsync(request, cancellationToken), created: true);

        [HttpPut("sliders/{sliderId:long}")]
        [Authorize(Policy = "ManageContent")]
        [Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("uploads")]
        public async Task<IActionResult> EditSlider([FromRoute] long sliderId, [FromForm] EditSliderRequest request, CancellationToken cancellationToken) =>
            Write(await _facade.EditSliderAsync(sliderId, request, cancellationToken), created: false);

        [HttpGet("sliders")]
        [AllowAnonymous]
        public async Task<IActionResult> GetSliders(CancellationToken cancellationToken, [FromQuery] int page = 1, [FromQuery] int take = 20) =>
            Read(await _facade.GetSlidersAsync(page, take, cancellationToken));

        [HttpGet("sliders/{id:long}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetSliderById(CancellationToken cancellationToken, [FromRoute] long id) =>
            Read(await _facade.GetSliderByIdAsync(id, cancellationToken));
    }
}
