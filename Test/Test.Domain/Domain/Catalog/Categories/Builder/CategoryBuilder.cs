using NSubstitute;
using Shop.Domain.Catalog.Categories;
using Shop.Domain.Catalog.Categories.Services;
using Shop.Domain.Catalog.Shared;
using Shop.Domain.Catalog.Shared.ValueObject;
using Shop.Domain.Shared.ValueObject;

namespace Test.Domain.Domain.Catalog.Categories.Builder
{
    internal sealed class CategoryBuilder
    {
        private readonly ICategoryDomainService _service = Substitute.For<ICategoryDomainService>();
        private string _title = "Test Category";
        private Slug _slug = new("test-category");

        private SeoData _seoData = new("Test Category", "Test category description", "books", true,
            "/categories/test-category", "{}");

        public CategoryBuilder()
        {
            _service.SlugIsExist(Arg.Any<Slug>()).Returns(false);
        }

        public CategoryBuilder SetTitle(string title)
        {
            _title = title;
            return this;
        }

        public CategoryBuilder SetSlug(Slug slug)
        {
            _slug = slug;
            return this;
        }

        public CategoryBuilder SetSlug(string slug)
        {
            _slug = new Slug(slug);
            return this;
        }

        public CategoryBuilder SetSeoData(SeoData seoData)
        {
            _seoData = seoData;
            return this;
        }

        public CategoryBuilder SetServiceSlugIsExist(bool exists)
        {
            _service.SlugIsExist(Arg.Any<Slug>()).Returns(exists);
            return this;
        }

        public Category Build()
        {
            return new Category(_title, _slug, _seoData, _service);
        }
    }
}