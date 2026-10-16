using Common.Domain;
using Common.Domain.Exceptions;
using Common.Domain.Utils;
using Shop.Domain.Catalog.Shared;
using Shop.Domain.Catalog.Books.Services;

namespace Shop.Domain.Catalog.Books
{
    public class Book : AggregateRoot
    {
        public string Title { get; private set; } = string.Empty;
        public string ImageName { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;
        public long CategoryId { get; private set; }
        public long SubCategoryId { get; private set; }
        public long SecondarySubCategoryId { get; private set; }
        public string Slug { get; private set; } = string.Empty;
        public SeoData SeoData { get; private set; } = SeoData.CreateEmpty();
        private readonly List<BookImage> _productImages = new();
        private List<BookSpecification> _productSpecification = new();
        private readonly List<BookAuthor> _authors = new();
        public IReadOnlyList<BookImage> Images => _productImages.AsReadOnly();
        public IReadOnlyList<BookSpecification> Specifications => _productSpecification.AsReadOnly();
        // Historical mapped names retained for compatibility with the existing EF snapshot.
        public IReadOnlyList<BookImage> ProductImages => _productImages.AsReadOnly();
        public IReadOnlyList<BookSpecification> ProductSpecifications => _productSpecification.AsReadOnly();
        public IReadOnlyList<BookAuthor> Authors => _authors.AsReadOnly();

        private Book()
        {
        }

        public Book(IBookDomainService domainService, string title, string imageName, string description,
            long categoryId, long subCategoryId, long secondarySubCategoryId, string slug, SeoData seoData)
        {
            var normalized = NormalizeSlug(slug);
            if (domainService.SlugIsExist(normalized))
                throw new SlugIsDuplicateDomainException("اسلاگ تکراری است");
            if (!domainService.CategoryHierarchyIsValid(categoryId, subCategoryId, secondarySubCategoryId))
                throw new InvalidDomainException("مسیر دسته‌بندی نامعتبر است");
            SetDetails(title, description, categoryId, subCategoryId, secondarySubCategoryId, seoData);
            ImageName = DomainGuard.Text(imageName, nameof(ImageName), 110);
            Slug = normalized;
        }

        public void Edit(IBookDomainService domainService, string title, string description,
            long categoryId, long subCategoryId, long secondarySubCategoryId, string slug, SeoData seoData)
        {
            var normalized = NormalizeSlug(slug);
            if (normalized != Slug && domainService.SlugIsExist(normalized))
                throw new SlugIsDuplicateDomainException("اسلاگ تکراری است");
            if (!domainService.CategoryHierarchyIsValid(categoryId, subCategoryId, secondarySubCategoryId))
                throw new InvalidDomainException("مسیر دسته‌بندی نامعتبر است");
            SetDetails(title, description, categoryId, subCategoryId, secondarySubCategoryId, seoData);
            Slug = normalized;
        }

        private void SetDetails(string title, string description, long categoryId,
            long subCategoryId, long secondarySubCategoryId, SeoData seoData)
        {
            var validTitle = DomainGuard.Text(title, nameof(Title), 200);
            var validDescription = DomainGuard.Text(description, nameof(Description), 20000);
            DomainGuard.Id(categoryId, nameof(CategoryId));
            DomainGuard.Id(subCategoryId, nameof(SubCategoryId));
            DomainGuard.Id(secondarySubCategoryId, nameof(SecondarySubCategoryId));
            if (new[] { categoryId, subCategoryId, secondarySubCategoryId }.Distinct().Count() != 3)
                throw new InvalidDomainException("سطوح دسته‌بندی باید متفاوت باشند");
            DomainGuard.Required(seoData, nameof(seoData));
            Title = validTitle;
            Description = validDescription;
            CategoryId = categoryId;
            SubCategoryId = subCategoryId;
            SecondarySubCategoryId = secondarySubCategoryId;
            SeoData = seoData;
        }

        public void SetAuthors(IEnumerable<string> names)
        {
            var authors = DomainGuard.Items(names, nameof(names)).Select(x => new BookAuthor(x)).ToList();
            if (authors.Count == 0 || authors.Select(x => x.Name).Distinct(StringComparer.OrdinalIgnoreCase).Count() !=
                authors.Count)
                throw new InvalidDomainException("حداقل یک نویسنده، بدون تکرار، لازم است");
            _authors.Clear();
            _authors.AddRange(authors);
        }

        public void SetBookImage(string imageName) =>
            ImageName = DomainGuard.Text(imageName, nameof(ImageName), 110);

        public void AddImage(BookImage image)
        {
            DomainGuard.Required(image, nameof(image));
            if (_productImages.Any(x => x.ImageName == image.ImageName || x.Sequence == image.Sequence))
                throw new InvalidDomainException("تصویر یا ترتیب تکراری است");
            if (image.BookId != 0 && image.BookId != Id)
                throw new InvalidDomainException("تصویر متعلق به کتاب دیگری است");
            _productImages.Add(new BookImage(image.ImageName, image.Sequence) { BookId = Id });
        }

        public string RemoveImage(long id)
        {
            var image = _productImages.FirstOrDefault(x => x.Id == id)
                        ?? throw new InvalidDomainException("تصویر وجود ندارد");
            _productImages.Remove(image);
            return image.ImageName;
        }

        public void SetSpecification(List<BookSpecification> specifications)
        {
            specifications = DomainGuard.Items(specifications, nameof(specifications));
            if (specifications.Select(x => x.Key).Distinct(StringComparer.OrdinalIgnoreCase).Count() !=
                specifications.Count)
                throw new InvalidDomainException("کلید مشخصات تکراری است");
            if (specifications.Any(x => x.BookId != 0 && x.BookId != Id))
                throw new InvalidDomainException("مشخصات متعلق به کتاب دیگری است");
            var copy = specifications.Select(x => new BookSpecification(x.Key, x.Value) { BookId = Id }).ToList();
            _productSpecification = copy;
        }

        private static string NormalizeSlug(string slug) =>
            DomainGuard.Text(DomainGuard.Text(slug, nameof(Slug), 200).ToSlug(), nameof(Slug), 200);
    }
}