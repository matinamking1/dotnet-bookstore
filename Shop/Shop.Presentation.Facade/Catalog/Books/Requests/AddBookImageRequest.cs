using Microsoft.AspNetCore.Http;

namespace Shop.Presentation.Facade.Catalog.Books.Requests
{
    public sealed record AddBookImageRequest(IFormFile? ImageName, int Sequence)
    {
        public override string ToString() => "AddBookImageRequest { [redacted] }";
    }
}
