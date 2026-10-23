using Microsoft.AspNetCore.Http;
namespace Shop.Presentation.Facade.Marketplace.Listings.Requests
{
    public sealed record UploadListingImageRequest(IFormFile File)
    {
        public override string ToString() => "UploadListingImageRequest { [redacted] }";
    }
}
