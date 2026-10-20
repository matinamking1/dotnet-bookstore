using NSubstitute;
using Shop.Domain.Catalog.Books;
using Shop.Domain.Catalog.Books.Services;
using Shop.Domain.Catalog.Shared;
using Shop.Domain.Catalog.Shared.ValueObject;
using Shop.Domain.Shared.ValueObject;

namespace Test.Domain.Domain.Catalog.Books.Builder
{
    internal sealed class BooksBuilder
    {
        private readonly IBookDomainService _service = Substitute.For<IBookDomainService>();
        private string _title = "Test Book";
        private string _imageName = "cover.jpg";
        private string _description = "Test book description";
        private long _categoryId = 1;
        private long _subCategoryId = 2;
        private long _secondarySubCategoryId = 3;
        private Slug _slug = new("test-book");
        private SeoData _seoData = SeoData.CreateEmpty();

        public BooksBuilder()
        {
            _service.SlugIsExist(Arg.Any<Slug>()).Returns(false);
            _service.CategoryHierarchyIsValid(Arg.Any<long>(), Arg.Any<long>(), Arg.Any<long>())
                .Returns(true);
        }

        public BooksBuilder SetTitle(string title)
        {
            _title = title;
            return this;
        }

        public BooksBuilder SetImageName(string imageName)
        {
            _imageName = imageName;
            return this;
        }

        public BooksBuilder SetDescription(string description)
        {
            _description = description;
            return this;
        }

        public BooksBuilder SetCategoryId(long categoryId)
        {
            _categoryId = categoryId;
            return this;
        }

        public BooksBuilder SetSubCategoryId(long subCategoryId)
        {
            _subCategoryId = subCategoryId;
            return this;
        }

        public BooksBuilder SetSecondarySubCategoryId(long secondarySubCategoryId)
        {
            _secondarySubCategoryId = secondarySubCategoryId;
            return this;
        }

        public BooksBuilder SetSlug(Slug slug)
        {
            _slug = slug;
            return this;
        }

        public BooksBuilder SetSeoData(SeoData seoData)
        {
            _seoData = seoData;
            return this;
        }

        public BooksBuilder SetSlug(string slug)
        {
            _slug = new Slug(slug);
            return this;
        }

        public BooksBuilder SetServiceSlugIsExist(bool exists)
        {
            _service.SlugIsExist(Arg.Any<Slug>()).Returns(exists);
            return this;
        }

        public BooksBuilder SetServiceCategoryHierarchyIsValid(bool isValid)
        {
            _service.CategoryHierarchyIsValid(Arg.Any<long>(), Arg.Any<long>(), Arg.Any<long>())
                .Returns(isValid);
            return this;
        }

        public Book Build()
        {
            return new Book(_service, _title, _imageName, _description,
                _categoryId, _subCategoryId, _secondarySubCategoryId, _slug, _seoData);
        }
    }
}