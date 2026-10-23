using Microsoft.AspNetCore.Http;

namespace Shop.Presentation.Facade.Content.Sliders.Requests
{
    public sealed record EditSliderRequest(string Title, string Link, IFormFile? ImageName)
    {
        public override string ToString() => "EditSliderRequest { [redacted] }";
    }
}
