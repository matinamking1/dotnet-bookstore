using Common.Domain;
using Common.Domain.Exceptions;
using Common.Domain.Utils;
using Common.Domain.ValueObjects;
using Shop.Domain.CategoryAgg.Services;

namespace Shop.Domain.CategoryAgg
{
    public class Category : AggregateRoot
    {
        private string _title;

        public string Title
        {
            get => _title;
            private set
            {
                NullOrEmptyDomainException.CheckString(value, nameof(Title));

                _title = value;
            }
        }

        private string? _slug;

        public string? Slug
        {
            get => _slug;
            private set
            {
                SlugGuard(value);
                _slug = value?.ToSlug();
            }
        }

        public SeoData SeoData { get; private set; }
        public long? ParentId { get; private set; }
        private readonly List<Category> _childes = new();
        private IReadOnlyList<Category> Childes => _childes;

        public Category(string title, string? slug, SeoData seoData,
            ICategoryDomainService domainService)
        {
            Slug = slug;
            SlugGuardForCreate(Slug, domainService);

            Title = title;
            SeoData = seoData;
        }

        public void Edit(string title, string? slug, SeoData seoData,
            ICategoryDomainService domainService)
        {
            Slug = slug;
            SlugGuardForEdit(Slug, domainService);

            Title = title;
            SeoData = seoData;
        }

        public void AddChild(string title, string? slug, SeoData seoData,
            ICategoryDomainService domainService)
        {
            _childes.Add(new Category(title, slug, seoData, domainService)
                {
                    ParentId = Id
                }
            );
        }

        private void SlugGuard(string slug)
        {
            NullOrEmptyDomainException.CheckString(slug, nameof(Slug));
        }

        private void SlugGuardForCreate(string slug, ICategoryDomainService domainService)
        {
            SlugGuard(slug);

            if (domainService.SlugIsExist(slug))
            {
                throw new SlugIsDuplicateDomainException("اسلاگ تکراری است");
            }
        }

        private void SlugGuardForEdit(string slug, ICategoryDomainService domainService)
        {
            SlugGuard(slug);

            if (slug != Slug)
            {
                if (domainService.SlugIsExist(slug))
                {
                    throw new SlugIsDuplicateDomainException("اسلاگ تکراری است");
                }
            }
        }
    }
}