using Shop.Domain.Shared.ValueObject;
using Common.Domain;
using Common.Domain.Exceptions;
using Shop.Domain.Catalog.Shared;
using Shop.Domain.Catalog.Categories.Services;

namespace Shop.Domain.Catalog.Categories
{
    public sealed class Category : AggregateRoot
    {
        public string Title { get; private set; } = string.Empty;
        private Slug? _slug;
        public Slug Slug
        {
            get => _slug ?? throw new InvalidOperationException("Slug has not been materialized.");
            private set => _slug = value;
        }
        public SeoData SeoData { get; private set; } = SeoData.CreateEmpty();
        public long? ParentId { get; private set; }
        private readonly List<Category> _childes = new();
        public IReadOnlyList<Category> Children => _childes.AsReadOnly();
        // Historical mapped navigation retained for schema compatibility.
        public IReadOnlyList<Category> Childes => _childes.AsReadOnly();

        private Category()
        {
        }

        public Category(string title, Slug slug, SeoData seoData, ICategoryDomainService service)
        {
            var validSlug = DomainGuard.Required(slug, nameof(slug));
            if (service.SlugIsExist(validSlug)) throw new SlugIsDuplicateDomainException("اسلاگ تکراری است");
            Title = DomainGuard.Text(title, nameof(Title), 200);
            DomainGuard.Required(seoData, nameof(seoData)).EnsureValidForCategory();
            Slug = validSlug;
            SeoData = seoData;
        }

        public void Edit(string title, Slug slug, SeoData seoData, ICategoryDomainService service)
        {
            var validSlug = DomainGuard.Required(slug, nameof(slug));
            if (validSlug != Slug && service.SlugIsExist(validSlug))
                throw new SlugIsDuplicateDomainException("اسلاگ تکراری است");
            var validTitle = DomainGuard.Text(title, nameof(Title), 200);
            DomainGuard.Required(seoData, nameof(seoData)).EnsureValidForCategory();
            Title = validTitle;
            Slug = validSlug;
            SeoData = seoData;
        }

        // Only creation is supported. Existing categories cannot be reparented through this API.
        public void AddChild(string title, Slug slug, SeoData seoData, ICategoryDomainService service)
        {
            var child = new Category(title, slug, seoData, service) { ParentId = Id };
            if (child.Slug == Slug || _childes.Any(x => x.Slug == child.Slug))
                throw new SlugIsDuplicateDomainException("اسلاگ تکراری است");
            _childes.Add(child);
        }

    }
}