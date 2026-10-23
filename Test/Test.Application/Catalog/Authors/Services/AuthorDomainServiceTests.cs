using System.Linq.Expressions;
using Common.Domain;
using FluentAssertions;
using NSubstitute;
using Shop.Application.Catalog.Authors.Services;
using Shop.Domain.Catalog.Authors;
using Shop.Domain.Catalog.Authors.Repository;
using Shop.Domain.Catalog.Authors.Services;
using Shop.Domain.Shared.ValueObject;

namespace Test.Application.Catalog.Authors.Services
{
    public class AuthorDomainServiceTests
    {
        [Theory]
        [InlineData(42, 0, "requested-slug", true)]
        [InlineData(42, 42, "requested-slug", false)]
        [InlineData(43, 42, "requested-slug", true)]
        [InlineData(43, 42, "different-slug", false)]
        public void SlugIsInUse_WhenAuthorExists_AppliesSlugAndExclusionFilter(
            long authorId, long excludingAuthorId, string storedSlug, bool expected)
        {
            //Arrange
            var repository = Substitute.For<IAuthorRepository>();
            var author = new Author(Substitute.For<IAuthorDomainService>(), "Author", new Slug(storedSlug));
            var idProperty = typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id))
                             ?? throw new InvalidOperationException("Entity identity is missing.");
            idProperty.SetValue(author, authorId);
            repository.Exists(Arg.Any<Expression<Func<Author, bool>>>())
                .Returns(call => call.Arg<Expression<Func<Author, bool>>>().Compile()(author));
            var service = new AuthorDomainService(repository);

            //Acct
            var result = service.SlugIsInUse(new Slug("requested-slug"), excludingAuthorId);

            //Assert
            result.Should().Be(expected);
            repository.Received(1).Exists(Arg.Any<Expression<Func<Author, bool>>>());
            repository.ReceivedCalls().Should().HaveCount(1);
        }

        [Fact]
        public void SlugIsInUse_WhenRepositoryFindsNoAuthor_ReturnsFalse()
        {
            //Arrange
            var repository = Substitute.For<IAuthorRepository>();
            repository.Exists(Arg.Any<Expression<Func<Author, bool>>>()).Returns(false);
            var service = new AuthorDomainService(repository);

            //Acct
            var result = service.SlugIsInUse(new Slug("unused"), 0);

            //Assert
            result.Should().BeFalse();
            repository.ReceivedCalls().Should().HaveCount(1);
        }

        [Fact]
        public void SlugIsInUse_WhenRepositoryFails_PropagatesOriginalException()
        {
            //Arrange
            var repository = Substitute.For<IAuthorRepository>();
            var error = new InvalidOperationException("Repository failed.");
            repository.Exists(Arg.Any<Expression<Func<Author, bool>>>())
                .Returns(_ => throw error);
            var service = new AuthorDomainService(repository);

            //Acct
            Action act = () => service.SlugIsInUse(new Slug("requested-slug"), 42);

            //Assert
            act.Should().Throw<InvalidOperationException>().Which.Should().BeSameAs(error);
            repository.ReceivedCalls().Should().HaveCount(1);
        }
    }
}