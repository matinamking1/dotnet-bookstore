using Common.Application;
using Shop.Domain.Catalog.Shared;
using Common.Application.Files;
using Shop.Domain.Catalog.Shared.ValueObject;

namespace Shop.Application.Catalog.Books.Edit
{
    public record EditProductCommand : IBaseCommand
    {
        public long BookId { get; private set; }
        public IReadOnlyList<long> AuthorIds { get; private set; }
        public string Title { get; private set; }
        public IUploadedFile? ImageName { get; private set; }
        public string Description { get; private set; }
        public long CategoryId { get; private set; }
        public long SubCategoryId { get; private set; }
        public long SecondarySubCategoryId { get; private set; }
        public string Slug { get; private set; }
        public SeoData SeoData { get; private set; }
        public Dictionary<string, string> BookSpecification { get; private set; }

        public EditProductCommand(long productId, string title, IUploadedFile? imageName, string description,
            long categoryId,
            long subCategoryId,
            long secondarySubCategoryId, string slug, SeoData seoData,
            Dictionary<string, string> productSpecification, IReadOnlyList<long> authorIds)
        {
            BookId = productId;
            AuthorIds = authorIds;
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