using Common.Application;
using Shop.Domain.Catalog.Shared;
using Microsoft.AspNetCore.Http;

namespace Shop.Application.Products.Edit
{
    public record EditProductCommand : IBaseCommand
    {
        public long BookId { get; private set; }
        public IReadOnlyList<string> Authors { get; private set; }
        public string Title { get; private set; }
        public IFormFile? ImageName { get; private set; }
        public string Description { get; private set; }
        public long CategoryId { get; private set; }
        public long SubCategoryId { get; private set; }
        public long SecondarySubCategoryId { get; private set; }
        public string Slug { get; private set; }
        public SeoData SeoData { get; private set; }
        public Dictionary<string, string> BookSpecification { get; private set; }

        public EditProductCommand(long productId, string title, IFormFile? imageName, string description,
            long categoryId,
            long subCategoryId,
            long secondarySubCategoryId, string slug, SeoData seoData,
            Dictionary<string, string> productSpecification, IReadOnlyList<string> authors)
        {
            BookId = productId;
            Authors = authors;
            Title = title;
            ImageName = imageName;
            Description = description;
            CategoryId = categoryId;
            SubCategoryId = subCategoryId;
            SecondarySubCategoryId = secondarySubCategoryId;
            Slug = slug;
            SeoData = seoData;
            BookSpecification = productSpecification;
        }
    }
}