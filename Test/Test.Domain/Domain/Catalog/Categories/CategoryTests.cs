using Common.Domain;
using Common.Domain.Exceptions;
using FluentAssertions;
using NSubstitute;
using Shop.Domain.Catalog.Categories;
using Shop.Domain.Catalog.Categories.Services;
using Shop.Domain.Catalog.Shared;
using Shop.Domain.Catalog.Shared.ValueObject;
using Shop.Domain.Shared.ValueObject;
using Test.Domain.Domain.Catalog.Categories.Builder;

namespace Test.Domain.Domain.Catalog.Categories
{
    public class CategoryTests
    {
        [Fact]
        public void Constructor_ShouldCreateRoot_WithTrimmedTitleAndSuppliedValueObjects()
        {
            //Arrange
            var slug = new Slug("literature");
            var seo = ValidSeo();
            var builder = new CategoryBuilder().SetTitle("  ادبیات  ").SetSlug(slug).SetSeoData(seo);

            //Acct
            var category = builder.Build();

            //Assert
            category.Title.Should().Be("ادبیات");
            category.Slug.Should().BeSameAs(slug);
            category.SeoData.Should().BeSameAs(seo);
            category.Id.Should().Be(0);
            category.ParentId.Should().BeNull();
            category.Children.Should().BeEmpty();
            category.Childes.Should().BeEmpty();
        }

        [Theory]
        [InlineData(1, 1)]
        [InlineData(200, 500)]
        public void Constructor_ShouldAcceptMinimumAndMaximumTitleAndCanonicalLengths(int titleLength,
            int canonicalLength)
        {
            //Arrange
            var title = new string('t', titleLength);
            var seo = ValidSeo(new string('c', canonicalLength));
            var builder = new CategoryBuilder().SetTitle($"  {title}  ").SetSeoData(seo);

            //Acct
            var category = builder.Build();

            //Assert
            category.Title.Should().Be(title);
            category.SeoData.Canonical.Should().HaveLength(canonicalLength);
        }

        [Fact]
        public void Constructor_ShouldCheckSuppliedSlug_AndAllowSharedTitleWithDifferentSlugs()
        {
            //Arrange
            var service = Substitute.For<ICategoryDomainService>();
            var firstSlug = new Slug("first");
            var secondSlug = new Slug("second");

            //Acct
            var first = new Category("Same title", firstSlug, ValidSeo(), service);
            var second = new Category("Same title", secondSlug, ValidSeo(), service);

            //Assert
            first.Should().NotBeSameAs(second);
            first.Title.Should().Be(second.Title);
            first.Slug.Should().NotBe(second.Slug);
            service.Received(1).SlugIsExist(firstSlug);
            service.Received(1).SlugIsExist(secondSlug);
        }

        public static IEnumerable<object[]> InvalidDetails()
        {
            foreach (var operation in new[] { "Constructor", "Edit", "AddChild" })
            foreach (var invalid in new[]
                     {
                         "NullTitle", "EmptyTitle", "BlankTitle", "LongTitle",
                         "NullSlug", "NullSeo", "EmptySeo", "LongCanonical", "DuplicateSlug"
                     })
                yield return new object[] { operation, invalid };
        }

        [Theory]
        [MemberData(nameof(InvalidDetails))]
        public void Category_ShouldRejectInvalidDetails_AndPreserveExistingState(string operation, string invalid)
        {
            //Arrange
            var category = StoredCategory();
            var originalSlug = category.Slug;
            var originalSeo = category.SeoData;
            var createdAt = category.CreatedAt;
            var service = Substitute.For<ICategoryDomainService>();
            category.AddChild("Existing child", new Slug("existing-child"), ValidSeo(), service);
            var child = category.Children.Single();
            var title = invalid switch
            {
                "NullTitle" => null, "EmptyTitle" => "", "BlankTitle" => " \t\r\n ",
                "LongTitle" => new string('t', 201), _ => "Updated"
            };
            var slug = invalid == "NullSlug" ? null : new Slug("updated");
            var seo = invalid switch
            {
                "NullSeo" => null, "EmptySeo" => SeoData.CreateEmpty(),
                "LongCanonical" => ValidSeo(new string('c', 501)), _ => ValidSeo("/updated")
            };
            if (invalid == "DuplicateSlug") service.SlugIsExist(Arg.Any<Slug>()).Returns(true);

            //Acct
            // Nulls intentionally exercise the public API's runtime guards.
            Action act = operation switch
            {
                "Constructor" => () => new Category(title!, slug!, seo!, service),
                "Edit" => () => category.Edit(title!, slug!, seo!, service),
                _ => () => category.AddChild(title!, slug!, seo!, service)
            };

            //Assert
            if (invalid is "NullSlug" or "NullSeo") act.Should().ThrowExactly<NullOrEmptyDomainException>();
            else if (invalid == "DuplicateSlug") act.Should().ThrowExactly<SlugIsDuplicateDomainException>();
            else act.Should().ThrowExactly<InvalidDomainException>();
            category.Title.Should().Be("Test Category");
            category.Slug.Should().BeSameAs(originalSlug);
            category.SeoData.Should().BeSameAs(originalSeo);
            category.Id.Should().Be(42);
            category.ParentId.Should().BeNull();
            category.CreatedAt.Should().Be(createdAt);
            category.Children.Should().ContainSingle().Which.Should().BeSameAs(child);
            child.Title.Should().Be("Existing child");
            child.ParentId.Should().Be(42);
        }

        [Fact]
        public void Edit_ShouldUpdateDetails_AndPreserveIdentityAndChildren()
        {
            //Arrange
            var category = StoredCategory();
            var service = Substitute.For<ICategoryDomainService>();
            category.AddChild("Child", new Slug("child"), ValidSeo(), service);
            var child = category.Children.Single();
            var createdAt = category.CreatedAt;
            var slug = new Slug("updated");
            var seo = ValidSeo("/updated");

            //Acct
            category.Edit("  Updated  ", slug, seo, service);

            //Assert
            category.Title.Should().Be("Updated");
            category.Slug.Should().BeSameAs(slug);
            category.SeoData.Should().BeSameAs(seo);
            category.Id.Should().Be(42);
            category.CreatedAt.Should().Be(createdAt);
            category.ParentId.Should().BeNull();
            category.Children.Should().ContainSingle().Which.Should().BeSameAs(child);
            service.Received(1).SlugIsExist(slug);
        }

        [Fact]
        public void Edit_ShouldKeepEqualSlug_WithoutCheckingItAsDuplicate()
        {
            //Arrange
            var category = StoredCategory();
            var equalSlug = new Slug(category.Slug.Value);
            var service = Substitute.For<ICategoryDomainService>();
            service.SlugIsExist(Arg.Any<Slug>()).Returns(true);

            //Acct
            category.Edit("Updated", equalSlug, ValidSeo(), service);

            //Assert
            category.Title.Should().Be("Updated");
            category.Slug.Should().BeSameAs(equalSlug);
            service.DidNotReceiveWithAnyArgs().SlugIsExist(Arg.Any<Slug>());
        }

        [Fact]
        public void Edit_ShouldAcceptMaximumTitleAndCanonicalLengths()
        {
            //Arrange
            var category = StoredCategory();
            var title = new string('t', 200);
            var seo = ValidSeo(new string('c', 500));

            //Acct
            category.Edit($"  {title}  ", new Slug("updated"), seo, Substitute.For<ICategoryDomainService>());

            //Assert
            category.Title.Should().Be(title);
            category.SeoData.Should().BeSameAs(seo);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(42)]
        public void AddChild_ShouldCreateChild_WithExplicitParentIdentity(long parentId)
        {
            //Arrange
            var category = new CategoryBuilder().Build();
            AssignId(category, parentId);
            var slug = new Slug("child");
            var seo = ValidSeo("/child");
            var service = Substitute.For<ICategoryDomainService>();

            //Acct
            category.AddChild("  Child  ", slug, seo, service);

            //Assert
            var child = category.Children.Single();
            child.Title.Should().Be("Child");
            child.Slug.Should().BeSameAs(slug);
            child.SeoData.Should().BeSameAs(seo);
            child.ParentId.Should().Be(parentId);
            child.Id.Should().Be(0);
            child.Children.Should().BeEmpty();
            category.ParentId.Should().BeNull();
            service.Received(1).SlugIsExist(slug);
        }

        [Theory]
        [InlineData("test-category")]
        [InlineData("existing-child")]
        public void AddChild_ShouldRejectParentOrSiblingSlug_EvenIfServiceReportsNoDuplicate(string slug)
        {
            //Arrange
            var category = StoredCategory();
            var service = Substitute.For<ICategoryDomainService>();
            category.AddChild("Existing", new Slug("existing-child"), ValidSeo(), service);
            var existing = category.Children.Single();

            //Acct
            Action act = () => category.AddChild("New", new Slug(slug), ValidSeo(), service);

            //Assert
            act.Should().ThrowExactly<SlugIsDuplicateDomainException>();
            category.Children.Should().ContainSingle().Which.Should().BeSameAs(existing);
        }

        [Fact]
        public void AddChild_ShouldAllowMultipleChildrenWithSameTitleAndDistinctSlugs()
        {
            //Arrange
            var category = StoredCategory();
            var service = Substitute.For<ICategoryDomainService>();

            //Acct
            category.AddChild("Same title", new Slug("first"), ValidSeo(), service);
            category.AddChild("Same title", new Slug("second"), ValidSeo(), service);

            //Assert
            category.Children.Select(x => x.Slug.Value).Should().Equal("first", "second");
            category.Children.Should().OnlyContain(x => x.ParentId == 42 && x.Title == "Same title");
        }

        [Fact]
        public void AddChild_ShouldAcceptMaximumTitleAndCanonicalLengths()
        {
            //Arrange
            var category = StoredCategory();
            var title = new string('t', 200);
            var seo = ValidSeo(new string('c', 500));

            //Acct
            category.AddChild(title, new Slug("child"), seo, Substitute.For<ICategoryDomainService>());

            //Assert
            category.Children.Single().Title.Should().Be(title);
            category.Children.Single().SeoData.Should().BeSameAs(seo);
        }

        [Fact]
        public void Edit_ShouldPreserveParentRelationship_WhenEditingAChild()
        {
            //Arrange
            var parent = StoredCategory();
            var service = Substitute.For<ICategoryDomainService>();
            parent.AddChild("Child", new Slug("child"), ValidSeo(), service);
            var child = parent.Children.Single();

            //Acct
            child.Edit("Updated child", new Slug("updated-child"), ValidSeo(), service);

            //Assert
            child.ParentId.Should().Be(parent.Id);
            child.Title.Should().Be("Updated child");
            parent.Title.Should().Be("Test Category");
            parent.Children.Should().ContainSingle().Which.Should().BeSameAs(child);
        }

        [Theory]
        [InlineData("Constructor")]
        [InlineData("Edit")]
        [InlineData("AddChild")]
        public void Category_ShouldPropagateServiceFailure_WithoutChangingExistingState(string operation)
        {
            //Arrange
            var category = StoredCategory();
            var originalSlug = category.Slug;
            var originalSeo = category.SeoData;
            var service = Substitute.For<ICategoryDomainService>();
            var failure = new InvalidOperationException("Slug lookup failed");
            service.SlugIsExist(Arg.Any<Slug>()).Returns(_ => throw failure);
            var slug = new Slug("new-slug");

            //Acct
            Action act = operation switch
            {
                "Constructor" => () => new Category("New", slug, ValidSeo(), service),
                "Edit" => () => category.Edit("New", slug, ValidSeo(), service),
                _ => () => category.AddChild("New", slug, ValidSeo(), service)
            };

            //Assert
            act.Should().ThrowExactly<InvalidOperationException>().Which.Should().BeSameAs(failure);
            category.Title.Should().Be("Test Category");
            category.Slug.Should().BeSameAs(originalSlug);
            category.SeoData.Should().BeSameAs(originalSeo);
            category.Children.Should().BeEmpty();
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void Children_ShouldRejectExternalCollectionChanges_AndReflectRootAdditions(bool useLegacyName)
        {
            //Arrange
            var category = StoredCategory();
            var children = useLegacyName ? category.Childes : category.Children;
            var service = Substitute.For<ICategoryDomainService>();

            //Acct
            category.AddChild("Child", new Slug("child"), ValidSeo(), service);
            Action clear = () => ((IList<Category>)children).Clear();

            //Assert
            children.Should().ContainSingle();
            clear.Should().ThrowExactly<NotSupportedException>();
            category.Children.Should().ContainSingle();
            category.Childes.Single().Should().BeSameAs(category.Children.Single());
        }

        private static SeoData ValidSeo(string canonical = "/categories/test") =>
            new("Category", "Description", "books", true, canonical, "{}");

        private static Category StoredCategory()
        {
            var category = new CategoryBuilder().Build();
            AssignId(category, 42);
            return category;
        }

        private static void AssignId(Category category, long id)
        {
            var property = typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id));
            Assert.NotNull(property);
            property.SetValue(category, id);
        }
    }
}