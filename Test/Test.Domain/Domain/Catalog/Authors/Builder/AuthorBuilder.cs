using NSubstitute;
using Shop.Domain.Catalog.Authors;
using Shop.Domain.Catalog.Authors.Services;
using Shop.Domain.Shared.ValueObject;

namespace Test.Domain.Domain.Catalog.Authors.Builder
{
    internal sealed class AuthorBuilder
    {
        private readonly IAuthorDomainService _service =
            Substitute.For<IAuthorDomainService>();

        private string _name = "Test";
        private Slug _slug = new("test");
        private string? _biography;

        public AuthorBuilder()
        {
            _service
                .SlugIsInUse(Arg.Any<Slug>(), Arg.Any<long>())
                .Returns(false);
        }

        public AuthorBuilder SetServiceSlugIsInUse(bool status)
        {
            _service
                .SlugIsInUse(Arg.Any<Slug>(), Arg.Any<long>())
                .Returns(status);

            return this;
        }

        public AuthorBuilder SetName(string name)
        {
            _name = name;
            return this;
        }

        public AuthorBuilder SetSlug(string slug)
        {
            _slug = new Slug(slug);
            return this;
        }

        public AuthorBuilder SetBiography(string? biography)
        {
            _biography = biography;
            return this;
        }

        public Author Build()
        {
            return new Author(
                _service,
                _name,
                _slug,
                _biography
            );
        }
    }
}