using Common.Domain;
using Common.Domain.Exceptions;
using FluentAssertions;
using NSubstitute;
using Shop.Domain.Catalog.Books;
using Shop.Domain.Catalog.Books.Services;
using Shop.Domain.Catalog.Shared;
using Shop.Domain.Catalog.Shared.ValueObject;
using Shop.Domain.Shared.ValueObject;
using Test.Domain.Catalog.Books.Builder;
using BookImage = Shop.Domain.Catalog.Books.BookImage;

namespace Test.Domain.Catalog.Books
{
    public class BookTests
    {
        [Fact]
        public void Constructor_ShouldCreateBook_WithSuppliedDetailsAndEmptyCollections()
        {
            //Arrange
            var slug = new Slug("book");
            var seo = SeoData.CreateEmpty();

            //Acct
            var book = new BooksBuilder().SetTitle("  Book  ").SetDescription("  Description  ")
                .SetImageName("  cover.jpg  ").SetSlug(slug).SetSeoData(seo).Build();

            //Assert
            book.Title.Should().Be("Book");
            book.Description.Should().Be("Description");
            book.ImageName.Should().Be("cover.jpg");
            book.Slug.Should().BeSameAs(slug);
            book.SeoData.Should().BeSameAs(seo);
            book.CategoryId.Should().Be(1);
            book.SubCategoryId.Should().Be(2);
            book.SecondarySubCategoryId.Should().Be(3);
            book.Id.Should().Be(0);
            book.Authors.Should().BeEmpty();
            book.Images.Should().BeEmpty();
            book.Specifications.Should().BeEmpty();
        }

        [Fact]
        public void Constructor_ShouldAcceptMaximumTextLengths()
        {
            //Arrange

            //Acct
            var book = new BooksBuilder().SetTitle(new string('t', 200))
                .SetDescription(new string('d', 20000)).SetImageName(new string('i', 110)).Build();

            //Assert
            book.Title.Should().HaveLength(200);
            book.Description.Should().HaveLength(20000);
            book.ImageName.Should().HaveLength(110);
        }

        [Theory]
        [InlineData("Title", null)]
        [InlineData("Title", "")]
        [InlineData("Title", "   ")]
        [InlineData("Description", null)]
        [InlineData("Description", "")]
        [InlineData("Description", "\t\r\n")]
        [InlineData("Image", null)]
        [InlineData("Image", "")]
        [InlineData("Image", "   ")]
        public void Constructor_ShouldRejectMissingText(string field, string? value)
        {
            //Arrange
            var builder = new BooksBuilder();
            // Null is intentional: verify the runtime domain guards.
            if (field == "Title") builder.SetTitle(value!);
            if (field == "Description") builder.SetDescription(value!);
            if (field == "Image") builder.SetImageName(value!);

            //Acct
            Action act = () => builder.Build();

            //Assert
            act.Should().ThrowExactly<InvalidDomainException>();
        }

        [Theory]
        [InlineData("Title", 201)]
        [InlineData("Description", 20001)]
        [InlineData("Image", 111)]
        public void Constructor_ShouldRejectTextBeyondMaximumLength(string field, int length)
        {
            //Arrange
            var builder = new BooksBuilder();
            if (field == "Title") builder.SetTitle(new string('t', length));
            if (field == "Description") builder.SetDescription(new string('d', length));
            if (field == "Image") builder.SetImageName(new string('i', length));

            //Acct
            Action act = () => builder.Build();

            //Assert
            act.Should().ThrowExactly<InvalidDomainException>();
        }

        [Theory]
        [InlineData(0, 2, 3)]
        [InlineData(-1, 2, 3)]
        [InlineData(1, 0, 3)]
        [InlineData(1, -1, 3)]
        [InlineData(1, 2, 0)]
        [InlineData(1, 2, -1)]
        [InlineData(1, 1, 3)]
        [InlineData(1, 2, 1)]
        [InlineData(1, 2, 2)]
        public void Constructor_ShouldRejectInvalidCategoryIds(long root, long child, long leaf)
        {
            //Arrange
            var builder = new BooksBuilder().SetCategoryId(root).SetSubCategoryId(child)
                .SetSecondarySubCategoryId(leaf);

            //Acct
            Action act = () => builder.Build();

            //Assert
            act.Should().ThrowExactly<InvalidDomainException>();
        }

        [Fact]
        public void Constructor_ShouldRejectInvalidHierarchy()
        {
            //Arrange

            //Acct
            Action act = () => new BooksBuilder().SetServiceCategoryHierarchyIsValid(false).Build();

            //Assert
            act.Should().ThrowExactly<InvalidDomainException>();
        }

        [Fact]
        public void Constructor_ShouldRejectDuplicateSlug()
        {
            //Arrange

            //Acct
            Action act = () => new BooksBuilder().SetServiceSlugIsExist(true).Build();

            //Assert
            act.Should().ThrowExactly<SlugIsDuplicateDomainException>();
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void Constructor_ShouldRejectNullValueObjects(bool slugIsNull)
        {
            //Arrange
            var builder = new BooksBuilder();
            if (slugIsNull) builder.SetSlug((Slug)null!);
            else builder.SetSeoData(null!);

            //Acct
            Action act = () => builder.Build();

            //Assert
            act.Should().ThrowExactly<NullOrEmptyDomainException>();
        }

        [Fact]
        public void Constructor_ShouldCheckTheSuppliedSlugAndCategoryPath()
        {
            //Arrange
            var service = ValidService();
            var slug = new Slug("book");

            //Acct
            _ = new Book(service, "Book", "cover.jpg", "Description", 4, 5, 6, slug, SeoData.CreateEmpty());

            //Assert
            service.Received(1).SlugIsExist(slug);
            service.Received(1).CategoryHierarchyIsValid(4, 5, 6);
        }

        [Fact]
        public void Edit_ShouldUpdateDetails_AndPreserveIdentityCoverAndChildren()
        {
            //Arrange
            var book = StoredBook();
            book.SetAuthors(new long[] { 10 });
            book.AddImage(new BookImage("gallery.jpg", 0));
            book.SetSpecification(new() { new BookSpecification("Language", "Persian") });
            var author = book.Authors.Single();
            var image = book.Images.Single();
            var specification = book.Specifications.Single();
            var createdAt = book.CreatedAt;
            var slug = new Slug("updated");
            var seo = SeoData.CreateEmpty();
            var service = ValidService();

            //Acct
            book.Edit(service, "  Updated  ", "  Updated description  ", 4, 5, 6, slug, seo);

            //Assert
            book.Title.Should().Be("Updated");
            book.Description.Should().Be("Updated description");
            book.CategoryId.Should().Be(4);
            book.SubCategoryId.Should().Be(5);
            book.SecondarySubCategoryId.Should().Be(6);
            book.Slug.Should().BeSameAs(slug);
            book.SeoData.Should().BeSameAs(seo);
            book.Id.Should().Be(42);
            book.CreatedAt.Should().Be(createdAt);
            book.ImageName.Should().Be("cover.jpg");
            book.Authors.Single().Should().BeSameAs(author);
            book.Images.Single().Should().BeSameAs(image);
            book.Specifications.Single().Should().BeSameAs(specification);
            service.Received(1).SlugIsExist(slug);
            service.Received(1).CategoryHierarchyIsValid(4, 5, 6);
        }

        [Fact]
        public void Edit_ShouldAllowAnEqualSlug_WithoutCheckingItAsADuplicate()
        {
            //Arrange
            var book = StoredBook();
            var service = ValidService();
            service.SlugIsExist(Arg.Any<Slug>()).Returns(true);
            var equalSlug = new Slug(book.Slug.Value);

            //Acct
            book.Edit(service, "Updated", "Description", 1, 2, 3, equalSlug, SeoData.CreateEmpty());

            //Assert
            book.Title.Should().Be("Updated");
            book.Slug.Should().BeSameAs(equalSlug);
            service.DidNotReceiveWithAnyArgs().SlugIsExist(Arg.Any<Slug>());
            service.Received(1).CategoryHierarchyIsValid(1, 2, 3);
        }

        [Fact]
        public void Edit_ShouldAcceptMaximumTextLengths()
        {
            //Arrange
            var book = StoredBook();

            //Acct
            book.Edit(ValidService(), new string('t', 200), new string('d', 20000),
                4, 5, 6, new Slug("updated"), SeoData.CreateEmpty());

            //Assert
            book.Title.Should().HaveLength(200);
            book.Description.Should().HaveLength(20000);
        }

        [Theory]
        [InlineData("NullTitle")]
        [InlineData("EmptyTitle")]
        [InlineData("BlankTitle")]
        [InlineData("LongTitle")]
        [InlineData("NullDescription")]
        [InlineData("EmptyDescription")]
        [InlineData("BlankDescription")]
        [InlineData("LongDescription")]
        [InlineData("NullSlug")]
        [InlineData("NullSeo")]
        [InlineData("DuplicateSlug")]
        [InlineData("InvalidHierarchy")]
        [InlineData("InvalidRoot")]
        [InlineData("InvalidChild")]
        [InlineData("InvalidLeaf")]
        [InlineData("DuplicateRootChild")]
        [InlineData("DuplicateRootLeaf")]
        [InlineData("DuplicateChildLeaf")]
        public void Edit_ShouldRejectInvalidInput_WithoutChangingExistingState(string invalid)
        {
            //Arrange
            var book = StoredBook();
            var original = book.Title;
            var originalSlug = book.Slug;
            var originalSeo = book.SeoData;
            var createdAt = book.CreatedAt;
            var service = ValidService();
            var title = invalid switch
            {
                "NullTitle" => null, "EmptyTitle" => "", "BlankTitle" => "   ",
                "LongTitle" => new string('t', 201), _ => "Updated"
            };
            var description = invalid switch
            {
                "NullDescription" => null, "EmptyDescription" => "", "BlankDescription" => "   ",
                "LongDescription" => new string('d', 20001), _ => "Updated description"
            };
            var slug = invalid == "NullSlug" ? null : new Slug("updated");
            var seo = invalid == "NullSeo" ? null : SeoData.CreateEmpty();
            var root = invalid == "InvalidRoot" ? 0 : 4;
            var child = invalid switch { "InvalidChild" => -1, "DuplicateRootChild" => 4, _ => 5 };
            var leaf = invalid switch
            {
                "InvalidLeaf" => 0, "DuplicateRootLeaf" => 4, "DuplicateChildLeaf" => 5, _ => 6
            };
            if (invalid == "DuplicateSlug") service.SlugIsExist(Arg.Any<Slug>()).Returns(true);
            if (invalid == "InvalidHierarchy")
                service.CategoryHierarchyIsValid(Arg.Any<long>(), Arg.Any<long>(), Arg.Any<long>()).Returns(false);

            //Acct
            Action act = () => book.Edit(service, title!, description!, root, child, leaf, slug!, seo!);

            //Assert
            if (invalid is "NullSlug" or "NullSeo") act.Should().ThrowExactly<NullOrEmptyDomainException>();
            else if (invalid == "DuplicateSlug") act.Should().ThrowExactly<SlugIsDuplicateDomainException>();
            else act.Should().ThrowExactly<InvalidDomainException>();
            book.Title.Should().Be(original);
            book.Description.Should().Be("Test book description");
            book.Slug.Should().BeSameAs(originalSlug);
            book.SeoData.Should().BeSameAs(originalSeo);
            book.CategoryId.Should().Be(1);
            book.SubCategoryId.Should().Be(2);
            book.SecondarySubCategoryId.Should().Be(3);
            book.ImageName.Should().Be("cover.jpg");
            book.Id.Should().Be(42);
            book.CreatedAt.Should().Be(createdAt);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void Edit_ShouldPropagateServiceFailure_WithoutChangingDetails(bool failSlugLookup)
        {
            //Arrange
            var book = StoredBook();
            var service = ValidService();
            var failure = new InvalidOperationException("Lookup failed");
            if (failSlugLookup) service.SlugIsExist(Arg.Any<Slug>()).Returns(_ => throw failure);
            else
                service.CategoryHierarchyIsValid(Arg.Any<long>(), Arg.Any<long>(), Arg.Any<long>())
                    .Returns(_ => throw failure);
            var originalSlug = book.Slug;

            //Acct
            Action act = () => book.Edit(service, "Updated", "Updated description", 4, 5, 6,
                new Slug("updated"), SeoData.CreateEmpty());

            //Assert
            act.Should().ThrowExactly<InvalidOperationException>().Which.Should().BeSameAs(failure);
            book.Title.Should().Be("Test Book");
            book.Description.Should().Be("Test book description");
            book.Slug.Should().BeSameAs(originalSlug);
            book.CategoryId.Should().Be(1);
        }

        [Fact]
        public void SetAuthors_ShouldReplaceLinks_PreserveRetainedLinkAndCopyInput()
        {
            //Arrange
            var book = StoredBook();
            book.SetAuthors(new long[] { 10, 20 });
            var retained = book.Authors.Single(x => x.AuthorId == 20);
            var input = new List<long> { 20, 30 };

            //Acct
            book.SetAuthors(input);
            input.Clear();

            //Assert
            book.Authors.Select(x => x.AuthorId).Should().Equal(20, 30);
            book.Authors.First().Should().BeSameAs(retained);
            book.Authors.Should().OnlyContain(x => x.BookId == book.Id);

            //Acct
            book.SetAuthors(new long[] { 20, 30 });

            //Assert
            book.Authors.Should().HaveCount(2);
            book.Authors.First().Should().BeSameAs(retained);
        }

        [Theory]
        [InlineData("Null")]
        [InlineData("Empty")]
        [InlineData("Zero")]
        [InlineData("Negative")]
        [InlineData("Duplicate")]
        public void SetAuthors_ShouldRejectInvalidIds_WithoutRemovingExistingLinks(string invalid)
        {
            //Arrange
            var book = StoredBook();
            book.SetAuthors(new long[] { 10, 20 });
            var links = book.Authors.ToArray();
            long[]? ids = invalid switch
            {
                "Null" => null, "Empty" => Array.Empty<long>(), "Zero" => new long[] { 30, 0 },
                "Negative" => new long[] { -1 }, _ => new long[] { 30, 30 }
            };

            //Acct
            Action act = () => book.SetAuthors(ids!);

            //Assert
            if (invalid == "Null") act.Should().ThrowExactly<NullOrEmptyDomainException>();
            else act.Should().ThrowExactly<InvalidDomainException>();
            book.Authors.Should().Equal(links);
        }

        [Fact]
        public void SetAuthors_ShouldAllowLinksBeforeBookReceivesPersistentIdentity()
        {
            //Arrange
            var book = new BooksBuilder().Build();

            //Acct
            book.SetAuthors(new long[] { 10 });

            //Assert
            book.Authors.Single().AuthorId.Should().Be(10);
            book.Authors.Single().BookId.Should().Be(0);
        }

        [Fact]
        public void SetAuthors_ShouldReplaceLinksOnNewBookAndPreserveRetainedLink()
        {
            //Arrange
            var book = new BooksBuilder().Build();
            book.SetAuthors(new long[] { 10, 20 });
            var retained = book.Authors.Single(x => x.AuthorId == 20);

            //Acct
            book.SetAuthors(new long[] { 20, 30 });

            //Assert
            book.Authors.Select(x => x.AuthorId).Should().Equal(20, 30);
            book.Authors.Single(x => x.AuthorId == 20).Should().BeSameAs(retained);
            book.Authors.Should().OnlyContain(x => x.BookId == 0);
            book.Id.Should().Be(0);
        }

        [Fact]
        public void SetBookImage_ShouldTrimAndAcceptMaximumLength()
        {
            //Arrange
            var book = StoredBook();
            var image = new string('i', 110);

            //Acct
            book.SetBookImage($"  {image}  ");

            //Assert
            book.ImageName.Should().Be(image);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void SetBookImage_ShouldRejectMissingName_AndPreserveCover(string? value)
        {
            //Arrange
            var book = StoredBook();

            //Acct
            Action act = () => book.SetBookImage(value!);

            //Assert
            act.Should().ThrowExactly<InvalidDomainException>();
            book.ImageName.Should().Be("cover.jpg");
        }

        [Fact]
        public void SetBookImage_ShouldRejectTooLongName_AndPreserveCover()
        {
            //Arrange
            var book = StoredBook();

            //Acct
            Action act = () => book.SetBookImage(new string('i', 111));

            //Assert
            act.Should().ThrowExactly<InvalidDomainException>();
            book.ImageName.Should().Be("cover.jpg");
        }

        [Fact]
        public void AddImage_ShouldCopyInput_AndAssignBookIdentity()
        {
            //Arrange
            var book = StoredBook();
            var input = new BookImage("gallery.jpg", 0);

            //Acct
            book.AddImage(input);

            //Assert
            var image = book.Images.Single();
            image.Should().NotBeSameAs(input);
            image.ImageName.Should().Be("gallery.jpg");
            image.Sequence.Should().Be(0);
            image.BookId.Should().Be(42);
            input.BookId.Should().Be(0);
        }

        [Theory]
        [InlineData("Null")]
        [InlineData("DuplicateName")]
        [InlineData("DuplicateSequence")]
        [InlineData("ForeignOwner")]
        public void AddImage_ShouldRejectInvalidInput_WithoutChangingGallery(string invalid)
        {
            //Arrange
            var book = StoredBook();
            book.AddImage(new BookImage("first.jpg", 0));
            var original = book.Images.Single();
            BookImage? image = invalid switch
            {
                "Null" => null, "DuplicateName" => new BookImage("first.jpg", 1),
                "DuplicateSequence" => new BookImage("second.jpg", 0), _ => new BookImage("second.jpg", 1)
            };
            if (invalid == "ForeignOwner") SetProperty(image!, nameof(BookImage.BookId), 99);

            //Acct
            Action act = () => book.AddImage(image!);

            //Assert
            if (invalid == "Null") act.Should().ThrowExactly<NullOrEmptyDomainException>();
            else act.Should().ThrowExactly<InvalidDomainException>();
            book.Images.Should().ContainSingle().Which.Should().BeSameAs(original);
        }

        [Fact]
        public void AddImage_ShouldAcceptInputAlreadyAssociatedWithSameBook()
        {
            //Arrange
            var book = StoredBook();
            var image = new BookImage("gallery.jpg", 1);
            SetProperty(image, nameof(BookImage.BookId), book.Id);

            //Acct
            book.AddImage(image);

            //Assert
            book.Images.Single().BookId.Should().Be(book.Id);
        }

        [Fact]
        public void RemoveImage_ShouldRemoveOnlyRequestedImage_AndReturnItsName()
        {
            //Arrange
            var book = StoredBook();
            book.AddImage(new BookImage("first.jpg", 0));
            book.AddImage(new BookImage("second.jpg", 1));
            SetProperty(book.Images[0], nameof(BookImage.Id), 10);
            SetProperty(book.Images[1], nameof(BookImage.Id), 20);

            //Acct
            var removed = book.RemoveImage(10);

            //Assert
            removed.Should().Be("first.jpg");
            book.Images.Should().ContainSingle().Which.ImageName.Should().Be("second.jpg");

            //Acct
            Action repeatedRemoval = () => book.RemoveImage(10);

            //Assert
            repeatedRemoval.Should().ThrowExactly<InvalidDomainException>();
        }

        [Fact]
        public void RemoveImage_ShouldRejectUnknownId_WithoutChangingGallery()
        {
            //Arrange
            var book = StoredBook();
            book.AddImage(new BookImage("gallery.jpg", 0));
            var image = book.Images.Single();

            //Acct
            Action act = () => book.RemoveImage(999);

            //Assert
            act.Should().ThrowExactly<InvalidDomainException>();
            book.Images.Should().ContainSingle().Which.Should().BeSameAs(image);
        }

        [Fact]
        public void SetSpecification_ShouldReplaceAndCopyInput_AndAssignOwner()
        {
            //Arrange
            var book = StoredBook();
            book.SetSpecification(new() { new BookSpecification("Old", "Old value") });
            var inputItem = new BookSpecification("Language", "Persian");
            var input = new List<BookSpecification> { inputItem };

            //Acct
            book.SetSpecification(input);
            input.Clear();

            //Assert
            var item = book.Specifications.Single();
            item.Key.Should().Be("Language");
            item.Value.Should().Be("Persian");
            item.BookId.Should().Be(42);
            item.Should().NotBeSameAs(inputItem);
            inputItem.BookId.Should().Be(0);
        }

        [Fact]
        public void SetSpecification_ShouldAllowClearingAllSpecifications()
        {
            //Arrange
            var book = StoredBook();
            book.SetSpecification(new() { new BookSpecification("Language", "Persian") });

            //Acct
            book.SetSpecification(new());

            //Assert
            book.Specifications.Should().BeEmpty();
        }

        [Theory]
        [InlineData("Null")]
        [InlineData("NullItem")]
        [InlineData("DuplicateKey")]
        [InlineData("DifferentCaseKey")]
        [InlineData("ForeignOwner")]
        public void SetSpecification_ShouldRejectInvalidInput_WithoutReplacingCurrentSpecifications(string invalid)
        {
            //Arrange
            var book = StoredBook();
            book.SetSpecification(new() { new BookSpecification("Original", "Value") });
            var original = book.Specifications.Single();
            List<BookSpecification>? input = invalid switch
            {
                "Null" => null,
                "NullItem" => new() { new BookSpecification("New", "Value"), null! },
                "DuplicateKey" => new() { new("New", "1"), new("New", "2") },
                "DifferentCaseKey" => new() { new("Language", "1"), new("language", "2") },
                _ => new() { new("New", "Value") }
            };
            if (invalid == "ForeignOwner") SetProperty(input![0], nameof(BookSpecification.BookId), 99);

            //Acct
            Action act = () => book.SetSpecification(input!);

            //Assert
            if (invalid is "Null" or "NullItem") act.Should().ThrowExactly<NullOrEmptyDomainException>();
            else act.Should().ThrowExactly<InvalidDomainException>();
            book.Specifications.Should().ContainSingle().Which.Should().BeSameAs(original);
        }

        [Fact]
        public void SetSpecification_ShouldAcceptInputWithSameOwner()
        {
            //Arrange
            var book = StoredBook();
            var specification = new BookSpecification("Language", "Persian");
            SetProperty(specification, nameof(BookSpecification.BookId), book.Id);

            //Acct
            book.SetSpecification(new() { specification });

            //Assert
            book.Specifications.Single().BookId.Should().Be(book.Id);
        }

        [Fact]
        public void Collections_ShouldRejectMutationOutsideTheRoot()
        {
            //Arrange
            var book = StoredBook();
            book.SetAuthors(new long[] { 10 });
            book.AddImage(new BookImage("gallery.jpg", 0));
            book.SetSpecification(new() { new BookSpecification("Language", "Persian") });

            //Acct
            Action authors = () => ((IList<BookAuthor>)book.Authors).Clear();
            Action images = () => ((IList<BookImage>)book.Images).Clear();
            Action specifications = () => ((IList<BookSpecification>)book.Specifications).Clear();

            //Assert
            authors.Should().ThrowExactly<NotSupportedException>();
            images.Should().ThrowExactly<NotSupportedException>();
            specifications.Should().ThrowExactly<NotSupportedException>();
            book.Authors.Should().ContainSingle();
            book.Images.Should().ContainSingle();
            book.Specifications.Should().ContainSingle();
        }

        private static IBookDomainService ValidService()
        {
            var service = Substitute.For<IBookDomainService>();
            service.CategoryHierarchyIsValid(Arg.Any<long>(), Arg.Any<long>(), Arg.Any<long>()).Returns(true);
            return service;
        }

        private static Book StoredBook()
        {
            var book = new BooksBuilder().Build();
            SetProperty(book, nameof(Book.Id), 42);
            return book;
        }

        // Simulate persistence-assigned identities/ownership without a database or public setters.
        private static void SetProperty(object entity, string propertyName, long value)
        {
            var declaringType = propertyName == nameof(BaseEntity.Id) ? typeof(BaseEntity) : entity.GetType();
            var property = declaringType.GetProperty(propertyName);
            Assert.NotNull(property);
            property.SetValue(entity, value);
        }
    }
}
