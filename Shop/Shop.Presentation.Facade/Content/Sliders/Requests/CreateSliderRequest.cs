using Microsoft.AspNetCore.Http;

namespace Shop.Presentation.Facade.Content.Sliders.Requests
{
    public sealed record CreateSliderRequest(string Title, string Link, IFormFile ImageName)
    {
        public override string ToString() => "CreateSliderRequest { [redacted] }";
    }
}
