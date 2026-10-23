using System.Linq.Expressions;
using FluentAssertions;
using NSubstitute;
using Shop.Application.Catalog.Categories.Services;
using Shop.Domain.Catalog.Categories;
using Shop.Domain.Catalog.Categories.Repository;
using Shop.Domain.Catalog.Categories.Services;
using Shop.Domain.Shared.ValueObject;
using Shop.Domain.Catalog.Shared.ValueObject;

namespace Test.Application.Catalog.Categories.Services
{
    public class CategoryDomainServiceTests
    {
        [Theory]
        [InlineData("requested", true)]
        [InlineData("other", false)]
        public void SlugIsExist_WhenEntityExists_FiltersExpectedValue(string stored, bool expected)
        {
            //Arrange
            var repository = Substitute.For<ICategoryRepository>();
            var entity = new Category("Category", new Slug(stored), new SeoData("T", "D", "K", true, "canonical", "{}"),
                Substitute.For<ICategoryDomainService>());
            repository.Exists(Arg.Any<Expression<Func<Category, bool>>>())
                .Returns(call => call.Arg<Expression<Func<Category, bool>>>().Compile()(entity));
            var service = new CategoryDomainService(repository);

            //Acct
            var result = service.SlugIsExist(new Slug("requested"));

            //Assert
            result.Should().Be(expected);
            repository.ReceivedCalls().Should().HaveCount(1);
        }

        [Fact]
        public void SlugIsExist_WhenNoEntityExists_ReturnsFalse()
        {
            //Arrange
            var repository = Substitute.For<ICategoryRepository>();
            var service = new CategoryDomainService(repository);

            //Acct
            var result = service.SlugIsExist(new Slug("requested"));

            //Assert
            result.Should().BeFalse();
            repository.Received(1).Exists(Arg.Any<Expression<Func<Category, bool>>>());
        }

        [Fact]
        public void SlugIsExist_WhenRepositoryFails_PropagatesError()
        {
            //Arrange
            var repository = Substitute.For<ICategoryRepository>();
            var failure = new InvalidOperationException("Read failed");
            repository.Exists(Arg.Any<Expression<Func<Category, bool>>>()).Returns(_ => throw failure);
            var service = new CategoryDomainService(repository);

            //Acct
            Action action = () => service.SlugIsExist(new Slug("requested"));

            //Assert
            action.Should().ThrowExactly<InvalidOperationException>().Which.Should().BeSameAs(failure);
        }

        [Fact]
        public void Constructor_WhenRepositoryMissing_Throws()
        {
            //Arrange

            //Acct
            Action action = () => new CategoryDomainService(null!);

            //Assert
            action.Should().ThrowExactly<ArgumentNullException>();
        }
    }
}