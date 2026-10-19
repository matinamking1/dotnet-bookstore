using Common.Domain;
using Common.Domain.Exceptions;
using FluentAssertions;
using Shop.Domain.Catalog.Editions;
using Shop.Domain.Catalog.Editions.Enums;
using Test.Domain.Domain.Catalog.Editions.Builder;

namespace Test.Domain.Domain.Catalog.Editions
{
    public class BookEditionTests
    {
        [Fact]
        public void Constructor_ShouldCreateEdition_WithSuppliedDetailsAndNormalizedIsbn()
        {
            //Arrange
            var builder = new BookEditionBuilder().SetBookId(42).SetIsbn("0-306-40615-2")
                .SetPublisher("  ناشر  ").SetTranslator("  مترجم  ").SetLanguage("  fa  ")
                .SetPublicationYear(1403).SetEditionNumber(2).SetPageCount(250).SetFormat(BookFormat.Hardcover);

            //Acct
            var edition = builder.Build();

            //Assert
            edition.BookId.Should().Be(42);
            edition.Isbn.Should().Be("9780306406157");
            edition.Publisher.Should().Be("ناشر");
            edition.Translator.Should().Be("مترجم");
            edition.Language.Should().Be("fa");
            edition.PublicationYear.Should().Be(1403);
            edition.EditionNumber.Should().Be(2);
            edition.PageCount.Should().Be(250);
            edition.Format.Should().Be(BookFormat.Hardcover);
            edition.Id.Should().Be(0);
        }

        [Fact]
        public void Constructor_ShouldAllowOmittedIsbnAndTranslator()
        {
            //Arrange
            var builder = new BookEditionBuilder();

            //Acct
            var edition = builder.Build();

            //Assert
            edition.Isbn.Should().BeNull();
            edition.Translator.Should().BeNull();
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(long.MinValue)]
        public void Constructor_ShouldRejectNonPositiveBookId(long bookId)
        {
            //Arrange
            var builder = new BookEditionBuilder().SetBookId(bookId);

            //Acct
            Action act = () => builder.Build();

            //Assert
            act.Should().ThrowExactly<InvalidDomainException>();
        }

        [Theory]
        [InlineData(false, 1, 1, 1, 1)]
        [InlineData(false, 200, 50, 9999, int.MaxValue)]
        [InlineData(true, 1, 1, 1, 1)]
        [InlineData(true, 200, 50, 9999, int.MaxValue)]
        public void Edition_ShouldAcceptTextAndNumericBoundaries(bool edit, int textLength,
            int languageLength, int year, int positiveNumber)
        {
            //Arrange
            var publisher = new string('p', textLength);
            var translator = new string('t', textLength);
            var language = new string('l', languageLength);
            var builder = new BookEditionBuilder().SetBookId(long.MaxValue)
                .SetPublisher($"  {publisher}  ").SetTranslator($"  {translator}  ")
                .SetLanguage($"  {language}  ").SetPublicationYear(year)
                .SetEditionNumber(positiveNumber).SetPageCount(positiveNumber);
            var edition = edit ? new BookEditionBuilder().SetBookId(long.MaxValue).Build() : null;

            //Acct
            if (edit)
                edition!.Edit(null, $"  {publisher}  ", $"  {translator}  ", $"  {language}  ",
                    year, positiveNumber, positiveNumber, BookFormat.Paperback);
            else
                edition = builder.Build();

            //Assert
            edition.Should().NotBeNull();
            edition!.Publisher.Should().Be(publisher);
            edition.Translator.Should().Be(translator);
            edition.Language.Should().Be(language);
            edition.PublicationYear.Should().Be(year);
            edition.EditionNumber.Should().Be(positiveNumber);
            edition.PageCount.Should().Be(positiveNumber);
            edition.BookId.Should().Be(long.MaxValue);
        }

        [Theory]
        [InlineData(BookFormat.Paperback)]
        [InlineData(BookFormat.Hardcover)]
        [InlineData(BookFormat.Pocket)]
        public void Constructor_ShouldAcceptEachDefinedFormat(BookFormat format)
        {
            //Arrange
            var builder = new BookEditionBuilder().SetFormat(format);

            //Acct
            var edition = builder.Build();

            //Assert
            edition.Format.Should().Be(format);
        }

        public static IEnumerable<object[]> InvalidDetails()
        {
            foreach (var edit in new[] { false, true })
            foreach (var invalid in new[]
                     {
                         "NullPublisher", "EmptyPublisher", "BlankPublisher", "LongPublisher",
                         "EmptyTranslator", "BlankTranslator", "LongTranslator", "NullLanguage", "EmptyLanguage",
                         "BlankLanguage", "LongLanguage", "ZeroYear", "NegativeYear", "LongYear", "ZeroEdition",
                         "NegativeEdition", "ZeroPages", "NegativePages", "NegativeFormat", "UnknownFormat"
                     })
                yield return new object[] { edit, invalid };
        }

        [Theory]
        [MemberData(nameof(InvalidDetails))]
        public void Edition_ShouldRejectInvalidDetails_WithoutChangingExistingState(bool edit, string invalid)
        {
            //Arrange
            var edition = ExistingEdition();
            var publisher = invalid switch
            {
                "NullPublisher" => null, "EmptyPublisher" => "", "BlankPublisher" => " \t\r\n ",
                "LongPublisher" => new string('p', 201), _ => "Updated publisher"
            };
            var translator = invalid switch
            {
                "EmptyTranslator" => "", "BlankTranslator" => "   ",
                "LongTranslator" => new string('t', 201), _ => "Updated translator"
            };
            var language = invalid switch
            {
                "NullLanguage" => null, "EmptyLanguage" => "", "BlankLanguage" => "   ",
                "LongLanguage" => new string('l', 51), _ => "en"
            };
            var year = invalid switch { "ZeroYear" => 0, "NegativeYear" => -1, "LongYear" => 10000, _ => 2025 };
            var number = invalid switch { "ZeroEdition" => 0, "NegativeEdition" => -1, _ => 3 };
            var pages = invalid switch { "ZeroPages" => 0, "NegativePages" => -1, _ => 400 };
            var format = invalid switch
            {
                "NegativeFormat" => (BookFormat)(-1), "UnknownFormat" => (BookFormat)999,
                _ => BookFormat.Hardcover
            };
            var createdAt = edition.CreatedAt;

            //Acct
            // Null inputs deliberately exercise runtime domain guards.
            Action act = edit
                ? () => edition.Edit("9780306406157", publisher!, translator, language!, year, number, pages, format)
                : () => new BookEditionBuilder().SetIsbn("9780306406157").SetPublisher(publisher!)
                    .SetTranslator(translator).SetLanguage(language!).SetPublicationYear(year)
                    .SetEditionNumber(number).SetPageCount(pages).SetFormat(format).Build();

            //Assert
            act.Should().ThrowExactly<InvalidDomainException>();
            AssertOriginalEdition(edition, createdAt);
        }

        [Fact]
        public void Edit_ShouldUpdateAllEditableDetails_AndPreserveIdentityAndBookAssociation()
        {
            //Arrange
            var edition = ExistingEdition();
            var createdAt = edition.CreatedAt;

            //Acct
            edition.Edit("0-306-40615-2", "  Updated publisher  ", "  Updated translator  ", "  en  ",
                2025, 3, 400, BookFormat.Pocket);

            //Assert
            edition.Isbn.Should().Be("9780306406157");
            edition.Publisher.Should().Be("Updated publisher");
            edition.Translator.Should().Be("Updated translator");
            edition.Language.Should().Be("en");
            edition.PublicationYear.Should().Be(2025);
            edition.EditionNumber.Should().Be(3);
            edition.PageCount.Should().Be(400);
            edition.Format.Should().Be(BookFormat.Pocket);
            edition.Id.Should().Be(99);
            edition.BookId.Should().Be(42);
            edition.CreatedAt.Should().Be(createdAt);
        }

        [Fact]
        public void Edit_ShouldAllowRemovingOptionalIsbnAndTranslator()
        {
            //Arrange
            var edition = ExistingEdition();

            //Acct
            edition.Edit(null, "Publisher", null, "fa", 1403, 1, 100, BookFormat.Paperback);

            //Assert
            edition.Isbn.Should().BeNull();
            edition.Translator.Should().BeNull();
            edition.BookId.Should().Be(42);
        }

        public static IEnumerable<object?[]> ValidIsbns()
        {
            foreach (var operation in new[] { "Normalize", "Constructor", "Edit" })
            foreach (var pair in new (string? Input, string? Expected)[]
                     {
                         (null, null),
                         ("9780306406157", "9780306406157"),
                         (" 978-0-306-40615-7 ", "9780306406157"),
                         ("9790000000001", "9790000000001"),
                         ("0306406152", "9780306406157"),
                         ("0-8044-2957-x", "9780804429573"),
                         ("080442957X", "9780804429573")
                     })
                yield return new object?[] { operation, pair.Input, pair.Expected };
        }

        [Theory]
        [MemberData(nameof(ValidIsbns))]
        public void Isbn_ShouldNormalizeValidInput_InAllPublicEntryPoints(string operation, string? input,
            string? expected)
        {
            //Arrange
            var edition = ExistingEdition();

            //Acct
            string? result;
            if (operation == "Normalize") result = BookEdition.NormalizeIsbn(input);
            else if (operation == "Constructor") result = new BookEditionBuilder().SetIsbn(input).Build().Isbn;
            else
            {
                edition.Edit(input, "Publisher", null, "fa", 1403, 1, 100, BookFormat.Paperback);
                result = edition.Isbn;
            }

            //Assert
            result.Should().Be(expected);
        }

        public static IEnumerable<object[]> InvalidIsbns()
        {
            foreach (var operation in new[] { "Normalize", "Constructor", "Edit" })
            foreach (var isbn in new[]
                     {
                         "", "   ", "---", "9780306406158", "0306406153", "9770000000003",
                         "978030640615", "97803064061570", "030640615", "03064061522", "X306406152",
                         "978030640615X", "978030640615A", "۹۷۸۰۳۰۶۴۰۶۱۵۷", "٩٧٨٠٣٠٦٤٠٦١٥٧", "978\t0306406157"
                     })
                yield return new object[] { operation, isbn };
        }

        [Theory]
        [MemberData(nameof(InvalidIsbns))]
        public void Isbn_ShouldRejectInvalidInput_InAllPublicEntryPoints(string operation, string isbn)
        {
            //Arrange
            var edition = ExistingEdition();
            var createdAt = edition.CreatedAt;

            //Acct
            Action act = operation switch
            {
                "Normalize" => () => BookEdition.NormalizeIsbn(isbn),
                "Constructor" => () => new BookEditionBuilder().SetIsbn(isbn).Build(),
                _ => () => edition.Edit(isbn, "Updated", null, "en", 2025, 3, 400, BookFormat.Hardcover)
            };

            //Assert
            act.Should().ThrowExactly<InvalidDomainException>();
            AssertOriginalEdition(edition, createdAt);
        }

        [Fact]
        public void NormalizeIsbn_ShouldBeIdempotent_ForConvertedIsbn10()
        {
            //Arrange
            var canonical = BookEdition.NormalizeIsbn("0-8044-2957-x");

            //Acct
            var result = BookEdition.NormalizeIsbn(canonical);

            //Assert
            result.Should().Be("9780804429573");
            result.Should().Be(canonical);
        }

        [Fact]
        public void Edit_ShouldAllowSuccessfulUpdateAfterRejectedAttempt()
        {
            //Arrange
            var edition = ExistingEdition();
            var createdAt = edition.CreatedAt;
            Action invalidEdit = () => edition.Edit(null, "New", null, "en", 2025, 3, 400, (BookFormat)999);

            //Acct
            var error = Record.Exception(invalidEdit);

            //Assert
            error.Should().BeOfType<InvalidDomainException>();
            AssertOriginalEdition(edition, createdAt);

            //Acct
            edition.Edit(null, "Recovered", null, "en", 2025, 3, 400, BookFormat.Hardcover);

            //Assert
            edition.Publisher.Should().Be("Recovered");
            edition.Isbn.Should().BeNull();
            edition.Format.Should().Be(BookFormat.Hardcover);
            edition.BookId.Should().Be(42);
        }

        private static BookEdition ExistingEdition()
        {
            var edition = new BookEditionBuilder().SetBookId(42).SetIsbn("9790000000001")
                .SetTranslator("Original translator").Build();
            var property = typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id));
            Assert.NotNull(property);
            property.SetValue(edition, 99L);
            return edition;
        }

        private static void AssertOriginalEdition(BookEdition edition, DateTime createdAt)
        {
            edition.Id.Should().Be(99);
            edition.BookId.Should().Be(42);
            edition.CreatedAt.Should().Be(createdAt);
            edition.Isbn.Should().Be("9790000000001");
            edition.Publisher.Should().Be("Test Publisher");
            edition.Translator.Should().Be("Original translator");
            edition.Language.Should().Be("fa");
            edition.PublicationYear.Should().Be(1403);
            edition.EditionNumber.Should().Be(1);
            edition.PageCount.Should().Be(100);
            edition.Format.Should().Be(BookFormat.Paperback);
        }
    }
}