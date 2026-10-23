using Microsoft.AspNetCore.Http;
using Shop.Presentation.Facade.Shared;

namespace Shop.Presentation.Facade.Catalog.Books.Requests
{
    public sealed record CreateBookRequest(string Title, IFormFile ImageName, string Description, long CategoryId, long SubCategoryId, long SecondarySubCategoryId, string Slug, SeoRequest SeoData, Dictionary<string, string> BookSpecifications, IReadOnlyList<long> AuthorIds)
    {
        public override string ToString() => "CreateBookRequest { [redacted] }";
    }
}
