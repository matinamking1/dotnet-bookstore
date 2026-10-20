using Shop.Domain.Shared.ValueObject;
using Common.Domain;
using Common.Domain.Exceptions;
using Shop.Domain.Catalog.Shared;
using Shop.Domain.Catalog.Books.Services;
using Shop.Domain.Catalog.Shared.ValueObject;

namespace Shop.Domain.Catalog.Books
{
    public sealed class Book : AggregateRoot
    {
        public string Title { get; private set; } = string.Empty;
        public string ImageName { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;
        public long CategoryId { get; private set; }
        public long SubCategoryId { get; private set; }
        public long SecondarySubCategoryId { get; private set; }
        private Slug? _slug;

        public Slug Slug
        {
            get => _slug ?? throw new InvalidOperationException("Slug has not been materialized.");
            private set => _slug = value;
        }

        public SeoData SeoData { get; private set; } = SeoData.CreateEmpty();
        private readonly List<BookImage> _images = new();
        private List<BookSpecification> _specifications = new();
        private readonly List<BookAuthor> _authors = new();
        public IReadOnlyList<BookImage> Images => _images.AsReadOnly();
        public IReadOnlyList<BookSpecification> Specifications => _specifications.AsReadOnly();
        public IReadOnlyList<BookAuthor> Authors => _authors.AsReadOnly();

        private Book()
        {
        }

        public Book(IBookDomainService domainService, string title, string imageName, string description,
            long categoryId, long subCategoryId, long secondarySubCategoryId, Slug slug, SeoData seoData)
        {
            var validSlug = DomainGuard.Required(slug, nameof(slug));
            if (domainService.SlugIsExist(validSlug))
                throw new SlugIsDuplicateDomainException("اسلاگ تکراری است");
            if (!domainService.CategoryHierarchyIsValid(categoryId, subCategoryId, secondarySubCategoryId))
                throw new InvalidDomainException("مسیر دسته‌بندی نامعتبر است");
            SetDetails(title, description, categoryId, subCategoryId, secondarySubCategoryId, seoData);
            ImageName = DomainGuard.Text(imageName, nameof(ImageName), 110);
            Slug = validSlug;
        }

        public void Edit(IBookDomainService domainService, string title, string description,
            long categoryId, long subCategoryId, long secondarySubCategoryId, Slug slug, SeoData seoData)
        {
            var validSlug = DomainGuard.Required(slug, nameof(slug));
            if (validSlug != Slug && domainService.SlugIsExist(validSlug))
                throw new SlugIsDuplicateDomainException("اسلاگ تکراری است");
            if (!domainService.CategoryHierarchyIsValid(categoryId, subCategoryId, secondarySubCategoryId))
                throw new InvalidDomainException("مسیر دسته‌بندی نامعتبر است");
            SetDetails(title, description, categoryId, subCategoryId, secondarySubCategoryId, seoData);
            Slug = validSlug;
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

        public void SetAuthors(IEnumerable<long> authorIds)
        {
            if (authorIds == null) throw new NullOrEmptyDomainException("شناسه نویسندگان نباید null باشد");
            var ids = authorIds.ToList();
            if (ids.Count == 0 || ids.Any(x => x <= 0) || ids.Distinct().Count() != ids.Count)
                throw new InvalidDomainException("حداقل یک شناسه نویسنده معتبر و بدون تکرار لازم است");
            _authors.RemoveAll(link => !ids.Contains(link.AuthorId));
            foreach (var id in ids.Where(id => _authors.All(link => link.AuthorId != id)))
                _authors.Add(new BookAuthor(Id, id));
        }

        public void SetBookImage(string imageName) =>
            ImageName = DomainGuard.Text(imageName, nameof(ImageName), 110);

        public void AddImage(BookImage image)
        {
            DomainGuard.Required(image, nameof(image));
            if (_images.Any(x => x.ImageName == image.ImageName || x.Sequence == image.Sequence))
                throw new InvalidDomainException("تصویر یا ترتیب تکراری است");
            if (image.BookId != 0 && image.BookId != Id)
                throw new InvalidDomainException("تصویر متعلق به کتاب دیگری است");
            _images.Add(new BookImage(image.ImageName, image.Sequence) { BookId = Id });
        }

        public string RemoveImage(long id)
        {
            var image = _images.FirstOrDefault(x => x.Id == id)
                        ?? throw new InvalidDomainException("تصویر وجود ندارد");
            _images.Remove(image);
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
            _specifications = copy;
        }
    }
}