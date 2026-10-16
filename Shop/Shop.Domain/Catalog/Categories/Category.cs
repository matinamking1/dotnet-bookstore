using Common.Domain;
using Common.Domain.Exceptions;
using Common.Domain.Utils;
using Shop.Domain.Catalog.Shared;
using Shop.Domain.Catalog.Categories.Services;

namespace Shop.Domain.Catalog.Categories
{
    public class Category : AggregateRoot
    {
        public string Title { get; private set; } = string.Empty;
        public string Slug { get; private set; } = string.Empty;
        public SeoData SeoData { get; private set; } = SeoData.CreateEmpty();
        public long? ParentId { get; private set; }
        private readonly List<Category> _childes = new();
        public IReadOnlyList<Category> Children => _childes.AsReadOnly();
        // Historical mapped navigation retained for schema compatibility.
        public IReadOnlyList<Category> Childes => _childes.AsReadOnly();

        private Category()
        {
        }

        public Category(string title, string? slug, SeoData seoData, ICategoryDomainService service)
        {
            var normalized = NormalizeSlug(slug);
            if (service.SlugIsExist(normalized)) throw new SlugIsDuplicateDomainException("اسلاگ تکراری است");
            Title = DomainGuard.Text(title, nameof(Title), 200);
            DomainGuard.Required(seoData, nameof(seoData)).EnsureValidForCategory();
            Slug = normalized;
            SeoData = seoData;
        }

        public void Edit(string title, string? slug, SeoData seoData, ICategoryDomainService service)
        {
            var normalized = NormalizeSlug(slug);
            if (normalized != Slug && service.SlugIsExist(normalized))
                throw new SlugIsDuplicateDomainException("اسلاگ تکراری است");
            var validTitle = DomainGuard.Text(title, nameof(Title), 200);
            DomainGuard.Required(seoData, nameof(seoData)).EnsureValidForCategory();
            Title = validTitle;
            Slug = normalized;
            SeoData = seoData;
        }

        // Only creation is supported. Existing categories cannot be reparented through this API.
        public void AddChild(string title, string? slug, SeoData seoData, ICategoryDomainService service)
        {
            var child = new Category(title, slug, seoData, service) { ParentId = Id };
            if (child.Slug == Slug || _childes.Any(x => x.Slug == child.Slug))
                throw new SlugIsDuplicateDomainException("اسلاگ تکراری است");
            _childes.Add(child);
        }

        private static string NormalizeSlug(string? slug) =>
            DomainGuard.Text(DomainGuard.Text(slug, nameof(Slug), 200).ToSlug(), nameof(Slug), 200);
    }
}