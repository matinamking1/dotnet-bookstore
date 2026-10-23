using Shop.Query.Shared;

namespace Shop.Query.Catalog.Books.Show.DTOs
{
    public sealed class BookDetailsDto
    {
        public long Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageName { get; set; } = string.Empty;
        public long CategoryId { get; set; }
        public long SubCategoryId { get; set; }
        public long SecondarySubCategoryId { get; set; }
        public SeoDataDto SeoData { get; set; } = new();
        public List<BookAuthorDto> Authors { get; set; } = new();
        public List<BookImageDto> Images { get; set; } = new();
        public List<BookSpecificationDto> Specifications { get; set; } = new();
    }
}