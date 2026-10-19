using FluentAssertions;
using Common.Domain;
using Common.Domain.Exceptions;
using NSubstitute;
using Shop.Domain.Catalog.Authors;
using Shop.Domain.Catalog.Authors.Services;
using Shop.Domain.Shared.ValueObject;
using Test.Domain.Domain.Catalog.Authors.Builder;

namespace Test.Domain.Domain.Catalog.Authors
{
    public class AuthorTests
    {
        [Fact]
        public void Constructor_ShouldCreateAuthor_WhenArgumentsAreValid()
        {
            // Arrange
            var builder = new AuthorBuilder()
                .SetName("Robert C. Martin")
                .SetSlug("robert-c-martin")
                .SetServiceSlugIsInUse(false);

            // Act
            var author = builder.Build();

            // Assert
            author.Name.Should().Be("Robert C. Martin");
            author.Slug.Value.Should().Be("robert-c-martin");
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("\t\r\n")]
        public void Constructor_ShouldThrow_WhenNameIsInvalid(string name)
        {
            var builder = new AuthorBuilder().SetName(name);

            Action act = () => builder.Build();

            act.Should().ThrowExactly<InvalidDomainException>();
        }

        [Fact]
        public void Constructor_ShouldThrow_WhenNameIsNull()
        {
            var service = Substitute.For<IAuthorDomainService>();

            Action act = () => new Author(service, null!, new Slug("author"));

            act.Should().ThrowExactly<InvalidDomainException>();
            service.DidNotReceiveWithAnyArgs().SlugIsInUse(default!, default);
        }

        [Fact]
        public void Constructor_ShouldThrow_WhenNameIsTooLong()
        {
            var builder = new AuthorBuilder().SetName(new string('n', 201));

            Action act = () => builder.Build();

            act.Should().ThrowExactly<InvalidDomainException>();
        }

        [Fact]
        public void Constructor_ShouldThrow_WhenSlugIsAlreadyInUse()
        {
            var builder = new AuthorBuilder().SetServiceSlugIsInUse(true);

            Action act = () => builder.Build();

            act.Should().ThrowExactly<SlugIsDuplicateDomainException>();
        }

        [Fact]
        public void Constructor_ShouldThrow_WhenBiographyIsTooLong()
        {
            var builder = new AuthorBuilder().SetBiography(new string('b', 20001));

            Action act = () => builder.Build();

            act.Should().ThrowExactly<InvalidDomainException>();
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("\t\r\n")]
        public void Constructor_ShouldThrow_WhenProvidedBiographyIsBlank(string biography)
        {
            var builder = new AuthorBuilder().SetBiography(biography);

            Action act = () => builder.Build();

            act.Should().ThrowExactly<InvalidDomainException>();
        }

        [Fact]
        public void Constructor_ShouldAllowOmittedBiography_AndStartWithInitialIdentityAndVersion()
        {
            var author = new AuthorBuilder().Build();

            author.Biography.Should().BeNull();
            author.Id.Should().Be(0);
            author.Version.Should().Be(0);
        }

        [Fact]
        public void Constructor_ShouldTrimNameAndBiography_AndAcceptMaximumLengths()
        {
            var name = new string('n', 200);
            var biography = new string('b', 20000);
            var builder = new AuthorBuilder()
                .SetName($"  {name}  ")
                .SetBiography($"  {biography}  ");

            var author = builder.Build();

            author.Name.Should().Be(name);
            author.Biography.Should().Be(biography);
        }

        [Fact]
        public void Constructor_ShouldPreserveTypedSlug_AndCheckUniquenessForNewAuthor()
        {
            var service = Substitute.For<IAuthorDomainService>();
            var slug = new Slug("author");

            var author = new Author(service, "Author", slug, null);

            author.Slug.Should().BeSameAs(slug);
            author.Biography.Should().BeNull();
            service.Received(1).SlugIsInUse(slug, 0);
        }

        [Fact]
        public void Constructor_ShouldThrow_WhenSlugIsNull()
        {
            var service = Substitute.For<IAuthorDomainService>();

            Action act = () => new Author(service, "Author", null!);

            act.Should().ThrowExactly<NullOrEmptyDomainException>();
            service.DidNotReceiveWithAnyArgs().SlugIsInUse(default!, default);
        }

        [Fact]
        public void Constructor_ShouldThrow_WhenServiceIsNull()
        {
            Action act = () => new Author(null!, "Author", new Slug("author"));

            act.Should().ThrowExactly<NullOrEmptyDomainException>();
        }
        [Theory]
        [InlineData(null)]
        [InlineData("New biography")]
        public void Edit_ShouldUpdateProfile_AndIncrementVersionOnce(string? biography)
        {
            var author = CreateAuthorForEdit();
            var service = Substitute.For<IAuthorDomainService>();
            var slug = new Slug("updated-author");
            var createdAt = author.CreatedAt;

            author.Edit(service, "  Updated Author  ", slug, biography);

            author.Name.Should().Be("Updated Author");
            author.Slug.Should().BeSameAs(slug);
            author.Biography.Should().Be(biography);
            author.Version.Should().Be(2);
            author.Id.Should().Be(42);
            author.CreatedAt.Should().Be(createdAt);
            service.Received(1).SlugIsInUse(slug, 42);
        }

        [Fact]
        public void Edit_ShouldAcceptMaximumLengths_AndTrimSurroundingWhitespace()
        {
            var author = CreateAuthorForEdit();
            var name = new string('n', 200);
            var biography = new string('b', 20000);

            author.Edit(Substitute.For<IAuthorDomainService>(), $"  {name}  ",
                new Slug("updated"), $"  {biography}  ");

            author.Name.Should().Be(name);
            author.Biography.Should().Be(biography);
            author.Version.Should().Be(2);
        }

        [Fact]
        public void Edit_ShouldAllowKeepingOwnSlug_AndIncrementVersionForEachSuccessfulEdit()
        {
            var author = CreateAuthorForEdit();
            var service = Substitute.For<IAuthorDomainService>();
            var slug = author.Slug;
            // Another author's collision must not be checked as though this were a new author.
            service.SlugIsInUse(slug, 0).Returns(true);

            author.Edit(service, "Updated", slug, "Updated biography");
            author.Version.Should().Be(2);
            author.Edit(service, author.Name, slug, author.Biography);

            author.Version.Should().Be(3);
            author.Slug.Should().BeSameAs(slug);
            service.Received(2).SlugIsInUse(slug, 42);
            service.DidNotReceive().SlugIsInUse(slug, 0);
        }

        [Theory]
        [InlineData("NullName")]
        [InlineData("EmptyName")]
        [InlineData("WhitespaceName")]
        [InlineData("LongName")]
        [InlineData("NullSlug")]
        [InlineData("EmptyBiography")]
        [InlineData("WhitespaceBiography")]
        [InlineData("LongBiography")]
        public void Edit_ShouldRejectInvalidDetails_WithoutChangingProfileOrVersion(string invalidField)
        {
            var author = CreateAuthorForEdit();
            var service = Substitute.For<IAuthorDomainService>();
            var name = invalidField switch
            {
                "NullName" => null,
                "EmptyName" => "",
                "WhitespaceName" => " \t\r\n ",
                "LongName" => new string('n', 201),
                _ => "Updated"
            };
            var biography = invalidField switch
            {
                "EmptyBiography" => "",
                "WhitespaceBiography" => " \t\r\n ",
                "LongBiography" => new string('b', 20001),
                _ => "Updated biography"
            };
            var slug = invalidField == "NullSlug" ? null : new Slug("updated");
            var originalSlug = author.Slug;
            var createdAt = author.CreatedAt;

            // Null is intentional here: exercise the runtime guards of the public API.
            Action act = () => author.Edit(service, name!, slug!, biography);

            if (invalidField == "NullSlug")
                act.Should().ThrowExactly<NullOrEmptyDomainException>();
            else
                act.Should().ThrowExactly<InvalidDomainException>();
            AssertOriginalProfile(author, originalSlug, createdAt);
            service.DidNotReceiveWithAnyArgs().SlugIsInUse(Arg.Any<Slug>(), Arg.Any<long>());
        }

        [Fact]
        public void Edit_ShouldRejectNullService_WithoutChangingProfileOrVersion()
        {
            var author = CreateAuthorForEdit();
            var originalSlug = author.Slug;
            var createdAt = author.CreatedAt;

            Action act = () => author.Edit(null!, "Updated", new Slug("updated"), "Updated biography");

            act.Should().ThrowExactly<NullOrEmptyDomainException>();
            AssertOriginalProfile(author, originalSlug, createdAt);
        }

        [Theory]
        [InlineData("original")]
        [InlineData("taken")]
        public void Edit_ShouldRejectDuplicateSlug_WithoutChangingProfileOrVersion(string slugValue)
        {
            var author = CreateAuthorForEdit();
            var service = Substitute.For<IAuthorDomainService>();
            var slug = new Slug(slugValue);
            service.SlugIsInUse(slug, 42).Returns(true);
            var originalSlug = author.Slug;
            var createdAt = author.CreatedAt;

            Action act = () => author.Edit(service, "Updated", slug, "Updated biography");

            act.Should().ThrowExactly<SlugIsDuplicateDomainException>();
            AssertOriginalProfile(author, originalSlug, createdAt);
            service.Received(1).SlugIsInUse(slug, 42);
        }

        [Fact]
        public void Edit_ShouldPropagateServiceFailure_WithoutChangingProfileOrVersion_AndAllowLaterValidEdit()
        {
            var author = CreateAuthorForEdit();
            var service = Substitute.For<IAuthorDomainService>();
            var slug = new Slug("updated");
            var failure = new InvalidOperationException("Uniqueness lookup failed");
            service.SlugIsInUse(slug, 42).Returns(_ => throw failure);
            var originalSlug = author.Slug;
            var createdAt = author.CreatedAt;

            Action act = () => author.Edit(service, "Updated", slug, "Updated biography");

            act.Should().ThrowExactly<InvalidOperationException>().Which.Should().BeSameAs(failure);
            AssertOriginalProfile(author, originalSlug, createdAt);

            author.Edit(Substitute.For<IAuthorDomainService>(), "Recovered", slug, null);

            author.Name.Should().Be("Recovered");
            author.Slug.Should().BeSameAs(slug);
            author.Biography.Should().BeNull();
            author.Version.Should().Be(2);
        }

        [Fact]
        public void Edit_ShouldAllowAddingBiography_WhenPreviouslyAbsent()
        {
            var author = new AuthorBuilder().Build();

            author.Edit(Substitute.For<IAuthorDomainService>(), "Author", author.Slug, "Biography");

            author.Biography.Should().Be("Biography");
            author.Version.Should().Be(1);
        }

        private static Author CreateAuthorForEdit()
        {
            var author = new AuthorBuilder().Build();
            var idProperty = typeof(BaseEntity).GetProperty(nameof(Author.Id));
            Assert.NotNull(idProperty);
            idProperty.SetValue(author, 42L);
            author.Edit(Substitute.For<IAuthorDomainService>(), "Original", new Slug("original"), "Original biography");
            return author;
        }

        private static void AssertOriginalProfile(Author author, Slug originalSlug, DateTime createdAt)
        {
            author.Name.Should().Be("Original");
            author.Slug.Should().BeSameAs(originalSlug);
            author.Biography.Should().Be("Original biography");
            author.Version.Should().Be(1);
            author.Id.Should().Be(42);
            author.CreatedAt.Should().Be(createdAt);
        }
    }
}
