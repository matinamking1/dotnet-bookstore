using System.Linq.Expressions;
using Common.Domain;
using FluentAssertions;
using NSubstitute;
using Shop.Application.Catalog.Books.Services;
using Shop.Domain.Catalog.Books;
using Shop.Domain.Catalog.Books.Repository;
using Shop.Domain.Catalog.Books.Services;
using Shop.Domain.Catalog.Categories;
using Shop.Domain.Catalog.Categories.Repository;
using Shop.Domain.Catalog.Categories.Services;
using Shop.Domain.Catalog.Shared.ValueObject;
using Shop.Domain.Shared.ValueObject;

namespace Test.Application.Catalog.Books.Services
{
    public class BookDomainServiceTests
    {
        [Theory]
        [InlineData("requested", true)]
        [InlineData("different", false)]
        public void SlugIsExist_WhenBookExists_FiltersBySlugValue(string storedSlug, bool expected)
        {
            //Arrange
            var books = Substitute.For<IBookRepository>();
            var categories = Substitute.For<ICategoryRepository>();
            var domain = Substitute.For<IBookDomainService>();
            domain.CategoryHierarchyIsValid(1, 2, 3).Returns(true);
            var book = new Book(domain, "Book", "cover.jpg", "Description", 1, 2, 3,
                new Slug(storedSlug), SeoData.CreateEmpty());
            books.Exists(Arg.Any<Expression<Func<Book, bool>>>())
                .Returns(call => call.Arg<Expression<Func<Book, bool>>>().Compile()(book));
            var service = new BookDomainService(books, categories);

            //Acct
            var result = service.SlugIsExist(new Slug("requested"));

            //Assert
            result.Should().Be(expected);
            books.ReceivedCalls().Should().HaveCount(1);
            categories.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public void SlugIsExist_WhenNoBookExists_ReturnsFalse()
        {
            //Arrange
            var books = Substitute.For<IBookRepository>();
            var service = new BookDomainService(books, Substitute.For<ICategoryRepository>());

            //Acct
            var result = service.SlugIsExist(new Slug("unused"));

            //Assert
            result.Should().BeFalse();
            books.Received(1).Exists(Arg.Any<Expression<Func<Book, bool>>>());
        }

        [Theory]
        [InlineData(0, true, 3)]
        [InlineData(1, false, 1)]
        [InlineData(2, false, 2)]
        [InlineData(3, false, 3)]
        [InlineData(4, false, 1)]
        [InlineData(5, false, 2)]
        [InlineData(6, false, 3)]
        [InlineData(7, false, 1)]
        [InlineData(8, false, 2)]
        [InlineData(9, false, 3)]
        public void CategoryHierarchyIsValid_WhenPathChecked_RequiresExactRootAndDirectParents(
            int scenario, bool expected, int reads)
        {
            //Arrange
            var books = Substitute.For<IBookRepository>();
            var categories = Substitute.For<ICategoryRepository>();
            var root = CreateCategory(10);
            root.AddChild("Child", new Slug("child"), ValidSeo(), Substitute.For<ICategoryDomainService>());
            var child = root.Children.Single();
            SetId(child, 20);
            child.AddChild("Leaf", new Slug("leaf"), ValidSeo(), Substitute.For<ICategoryDomainService>());
            var leaf = child.Children.Single();
            SetId(leaf, 30);
            var data = new List<Category> { root, child, leaf };
            if (scenario is >= 1 and <= 3) data.RemoveAt(scenario - 1);
            if (scenario is >= 4 and <= 6)
            {
                var parent = CreateCategory(scenario == 6 ? 10 : 99);
                parent.AddChild("Other child", new Slug("other-child"), ValidSeo(),
                    Substitute.For<ICategoryDomainService>());
                var replacement = parent.Children.Single();
                var index = scenario - 4;
                SetId(replacement, data[index].Id);
                data[index] = replacement;
            }

            categories.Exists(Arg.Any<Expression<Func<Category, bool>>>())
                .Returns(call => data.Any(call.Arg<Expression<Func<Category, bool>>>().Compile()));
            var service = new BookDomainService(books, categories);

            //Acct
            var result = service.CategoryHierarchyIsValid(scenario == 7 ? 99 : 10,
                scenario == 8 ? 99 : 20, scenario == 9 ? 99 : 30);

            //Assert
            result.Should().Be(expected);
            categories.ReceivedCalls().Should().HaveCount(reads);
            books.ReceivedCalls().Should().BeEmpty();
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void Service_WhenRepositoryFails_PropagatesOriginalError(bool categoryCheck)
        {
            //Arrange
            var books = Substitute.For<IBookRepository>();
            var categories = Substitute.For<ICategoryRepository>();
            var failure = new InvalidOperationException("Repository failure");
            books.Exists(Arg.Any<Expression<Func<Book, bool>>>()).Returns(_ => throw failure);
            categories.Exists(Arg.Any<Expression<Func<Category, bool>>>()).Returns(_ => throw failure);
            var service = new BookDomainService(books, categories);

            //Acct
            Action action = () =>
            {
                if (categoryCheck) service.CategoryHierarchyIsValid(10, 20, 30);
                else service.SlugIsExist(new Slug("book"));
            };

            //Assert
            action.Should().ThrowExactly<InvalidOperationException>().Which.Should().BeSameAs(failure);
        }

        private static Category CreateCategory(long id)
        {
            var category = new Category("Root", new Slug("root"), ValidSeo(),
                Substitute.For<ICategoryDomainService>());
            SetId(category, id);
            return category;
        }

        private static void SetId(BaseEntity entity, long id)
        {
            var property = typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id))
                           ?? throw new InvalidOperationException("Entity identity is missing.");
            property.SetValue(entity, id);
        }

        private static SeoData ValidSeo() => new SeoData("Title", "Description", "Keywords", true,
            "https://example.test/category", "{}");
    }
}