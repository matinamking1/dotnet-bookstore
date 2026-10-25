using Shop.Domain.Shared.ValueObject;
using Common.Domain;
using Common.Domain.Exceptions;
using Shop.Domain.Catalog.Authors.Services;

namespace Shop.Domain.Catalog.Authors
{
    public sealed class Author : AggregateRoot
    {
        public string Name { get; private set; } = string.Empty;
        private Slug? _slug;

        public Slug Slug
        {
            get => _slug ?? throw new InvalidOperationException("Slug has not been materialized.");
            private set => _slug = value;
        }

        public string? Biography { get; private set; }
        public long Version { get; private set; }

        private Author()
        {
        }

        public Author(IAuthorDomainService service, string name, Slug slug, string? biography = null)
        {
            SetDetails(service, name, slug, biography);
        }

        public void Edit(IAuthorDomainService service, string name, Slug slug, string? biography)
        {
            SetDetails(service, name, slug, biography);
            Version++;
        }

        private void SetDetails(IAuthorDomainService service, string name, Slug slug, string? biography)
        {
            var validName = DomainGuard.Text(name, nameof(Name), 200);
            var validSlug = DomainGuard.Required(slug, nameof(slug));

            DomainGuard.Required(service, nameof(service));

            var validBiography = biography == null ? null : DomainGuard.Text(biography, nameof(Biography), 20000);

            if (service.SlugIsInUse(validSlug, Id))
                throw new SlugIsDuplicateDomainException("اسلاگ نویسنده تکراری است");

            Name = validName;
            Slug = validSlug;
            Biography = validBiography;
        }
    }
}