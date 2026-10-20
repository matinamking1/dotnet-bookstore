using Common.Domain.Exceptions;
using Shop.Domain.Marketplace.Listings.Enums;
using Shop.Domain.Shared.ValueObject;
using Test.Domain.Domain.Sales.Orders.Builder.ValueObject;

namespace Test.Domain.Domain.Sales.Orders.ValueObject
{
    public class PurchasedBookTests
    {
        [Fact]
        public void Constructor_ShouldPreserveAllSnapshotFields()
        {
            //Arrange
            var slug = new Slug("sample-book");
            var builder = new PurchasedBookBuilder().SetBookId(11).SetBookEditionId(12).SetSellerId(13)
                .SetTitle("Book").SetIsbn("9780306406157").SetPublisher("Publisher").SetTranslator("Translator")
                .SetShopName("Shop").SetSlug(slug).SetImageName("actual.jpg")
                .SetCondition(BookCondition.Good).SetConditionDescription("Used book");

            //Acct
            var book = builder.Build();

            //Assert
            Assert.Equal(11L, book.BookId);
            Assert.Equal(12L, book.BookEditionId);
            Assert.Equal(13L, book.SellerId);
            Assert.Equal("Book", book.Title);
            Assert.Equal("9780306406157", book.Isbn);
            Assert.Equal("Publisher", book.Publisher);
            Assert.Equal("Translator", book.Translator);
            Assert.Equal("Shop", book.ShopName);
            Assert.Equal(slug, book.Slug);
            Assert.Equal("actual.jpg", book.ImageName);
            Assert.Equal(BookCondition.Good, book.Condition);
            Assert.Equal("Used book", book.ConditionDescription);
        }

        [Theory]
        [InlineData(0L)]
        [InlineData(-1L)]
        [InlineData(long.MinValue)]
        public void Constructor_ShouldRejectInvalidBookId(long id)
        {
            //Arrange
            var builder = new PurchasedBookBuilder().SetBookId(id);

            //Acct
            Action action = () => builder.Build();

            //Assert
            Assert.Throws<InvalidDomainException>(action);
        }

        [Theory]
        [InlineData(0L)]
        [InlineData(-1L)]
        [InlineData(long.MinValue)]
        public void Constructor_ShouldRejectInvalidBookEditionId(long id)
        {
            //Arrange
            var builder = new PurchasedBookBuilder().SetBookEditionId(id);

            //Acct
            Action action = () => builder.Build();

            //Assert
            Assert.Throws<InvalidDomainException>(action);
        }

        [Theory]
        [InlineData(0L)]
        [InlineData(-1L)]
        [InlineData(long.MinValue)]
        public void Constructor_ShouldRejectInvalidSellerId(long id)
        {
            //Arrange
            var builder = new PurchasedBookBuilder().SetSellerId(id);

            //Acct
            Action action = () => builder.Build();

            //Assert
            Assert.Throws<InvalidDomainException>(action);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("\t\r\n")]
        public void Constructor_ShouldRejectMissingTitle(string? value)
        {
            //Arrange
            var builder = new PurchasedBookBuilder().SetTitle(value!);

            //Acct
            Action action = () => builder.Build();

            //Assert
            Assert.Throws<InvalidDomainException>(action);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(200)]
        public void Constructor_ShouldAcceptTitleLengthBoundariesAndTrim(int length)
        {
            //Arrange
            var value = new string('a', length);
            var builder = new PurchasedBookBuilder().SetTitle($"  {value}  ");

            //Acct
            var book = builder.Build();

            //Assert
            Assert.Equal(value, book.Title);
        }

        [Fact]
        public void Constructor_ShouldRejectOverlongTitle()
        {
            //Arrange
            var builder = new PurchasedBookBuilder().SetTitle(new string('a', 201));

            //Acct
            Action action = () => builder.Build();

            //Assert
            Assert.Throws<InvalidDomainException>(action);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("\t\r\n")]
        public void Constructor_ShouldRejectMissingPublisher(string? value)
        {
            //Arrange
            var builder = new PurchasedBookBuilder().SetPublisher(value!);

            //Acct
            Action action = () => builder.Build();

            //Assert
            Assert.Throws<InvalidDomainException>(action);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(200)]
        public void Constructor_ShouldAcceptPublisherLengthBoundariesAndTrim(int length)
        {
            //Arrange
            var value = new string('a', length);
            var builder = new PurchasedBookBuilder().SetPublisher($"  {value}  ");

            //Acct
            var book = builder.Build();

            //Assert
            Assert.Equal(value, book.Publisher);
        }

        [Fact]
        public void Constructor_ShouldRejectOverlongPublisher()
        {
            //Arrange
            var builder = new PurchasedBookBuilder().SetPublisher(new string('a', 201));

            //Acct
            Action action = () => builder.Build();

            //Assert
            Assert.Throws<InvalidDomainException>(action);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("\t\r\n")]
        public void Constructor_ShouldRejectMissingShopName(string? value)
        {
            //Arrange
            var builder = new PurchasedBookBuilder().SetShopName(value!);

            //Acct
            Action action = () => builder.Build();

            //Assert
            Assert.Throws<InvalidDomainException>(action);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(200)]
        public void Constructor_ShouldAcceptShopNameLengthBoundariesAndTrim(int length)
        {
            //Arrange
            var value = new string('a', length);
            var builder = new PurchasedBookBuilder().SetShopName($"  {value}  ");

            //Acct
            var book = builder.Build();

            //Assert
            Assert.Equal(value, book.ShopName);
        }

        [Fact]
        public void Constructor_ShouldRejectOverlongShopName()
        {
            //Arrange
            var builder = new PurchasedBookBuilder().SetShopName(new string('a', 201));

            //Acct
            Action action = () => builder.Build();

            //Assert
            Assert.Throws<InvalidDomainException>(action);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("\t\r\n")]
        public void Constructor_ShouldRejectMissingImageName(string? value)
        {
            //Arrange
            var builder = new PurchasedBookBuilder().SetImageName(value!);

            //Acct
            Action action = () => builder.Build();

            //Assert
            Assert.Throws<InvalidDomainException>(action);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(120)]
        public void Constructor_ShouldAcceptImageNameLengthBoundariesAndTrim(int length)
        {
            //Arrange
            var value = new string('a', length);
            var builder = new PurchasedBookBuilder().SetImageName($"  {value}  ");

            //Acct
            var book = builder.Build();

            //Assert
            Assert.Equal(value, book.ImageName);
        }

        [Fact]
        public void Constructor_ShouldRejectOverlongImageName()
        {
            //Arrange
            var builder = new PurchasedBookBuilder().SetImageName(new string('a', 121));

            //Acct
            Action action = () => builder.Build();

            //Assert
            Assert.Throws<InvalidDomainException>(action);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("\t\r\n")]
        public void Constructor_ShouldRejectMissingConditionDescription(string? value)
        {
            //Arrange
            var builder = new PurchasedBookBuilder().SetConditionDescription(value!);

            //Acct
            Action action = () => builder.Build();

            //Assert
            Assert.Throws<InvalidDomainException>(action);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(2000)]
        public void Constructor_ShouldAcceptConditionDescriptionLengthBoundariesAndTrim(int length)
        {
            //Arrange
            var value = new string('a', length);
            var builder = new PurchasedBookBuilder().SetConditionDescription($"  {value}  ");

            //Acct
            var book = builder.Build();

            //Assert
            Assert.Equal(value, book.ConditionDescription);
        }

        [Fact]
        public void Constructor_ShouldRejectOverlongConditionDescription()
        {
            //Arrange
            var builder = new PurchasedBookBuilder().SetConditionDescription(new string('a', 2001));

            //Acct
            Action action = () => builder.Build();

            //Assert
            Assert.Throws<InvalidDomainException>(action);
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("\t\r\n")]
        public void Constructor_ShouldRejectMissingTranslator(string? value)
        {
            //Arrange
            var builder = new PurchasedBookBuilder().SetTranslator(value!);

            //Acct
            Action action = () => builder.Build();

            //Assert
            Assert.Throws<InvalidDomainException>(action);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(200)]
        public void Constructor_ShouldAcceptTranslatorLengthBoundariesAndTrim(int length)
        {
            //Arrange
            var value = new string('a', length);
            var builder = new PurchasedBookBuilder().SetTranslator($"  {value}  ");

            //Acct
            var book = builder.Build();

            //Assert
            Assert.Equal(value, book.Translator);
        }

        [Fact]
        public void Constructor_ShouldRejectOverlongTranslator()
        {
            //Arrange
            var builder = new PurchasedBookBuilder().SetTranslator(new string('a', 201));

            //Acct
            Action action = () => builder.Build();

            //Assert
            Assert.Throws<InvalidDomainException>(action);
        }

        [Fact]
        public void Constructor_ShouldAcceptMissingOptionalIsbnAndTranslator()
        {
            //Arrange
            var builder = new PurchasedBookBuilder().SetIsbn(null).SetTranslator(null);

            //Acct
            var book = builder.Build();

            //Assert
            Assert.Null(book.Isbn);
            Assert.Null(book.Translator);
        }

        [Theory]
        [InlineData("978-0-306-40615-7", "9780306406157")]
        [InlineData(" 978 0 306 40615 7 ", "9780306406157")]
        [InlineData("0-306-40615-2", "9780306406157")]
        [InlineData("0-8044-2957-x", "9780804429573")]
        public void Constructor_ShouldNormalizeAndConvertValidIsbn(string isbn, string expected)
        {
            //Arrange
            var builder = new PurchasedBookBuilder().SetIsbn(isbn);

            //Acct
            var book = builder.Build();

            //Assert
            Assert.Equal(expected, book.Isbn);
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("9780306406158")]
        [InlineData("0306406153")]
        [InlineData("123")]
        [InlineData("abcdefghij")]
        [InlineData("۹۷۸۰۳۰۶۴۰۶۱۵۷")]
        [InlineData("1234567890128")]
        public void Constructor_ShouldRejectInvalidIsbn(string isbn)
        {
            //Arrange
            var builder = new PurchasedBookBuilder().SetIsbn(isbn);

            //Acct
            Action action = () => builder.Build();

            //Assert
            Assert.Throws<InvalidDomainException>(action);
        }

        [Fact]
        public void Constructor_ShouldRejectNullSlug()
        {
            //Arrange
            var builder = new PurchasedBookBuilder().SetSlug(null!);

            //Acct
            Action action = () => builder.Build();

            //Assert
            Assert.Throws<NullOrEmptyDomainException>(action);
        }

        [Fact]
        public void Constructor_ShouldPreserveStoredSlugWithoutRenormalizing()
        {
            //Arrange
            var slug = Slug.FromStoredValue("Legacy/Book.Title");
            var builder = new PurchasedBookBuilder().SetSlug(slug);

            //Acct
            var book = builder.Build();

            //Assert
            Assert.Equal(slug, book.Slug);
            Assert.Equal("Legacy/Book.Title", book.Slug.Value);
        }

        [Theory]
        [InlineData(BookCondition.New)]
        [InlineData(BookCondition.LikeNew)]
        [InlineData(BookCondition.VeryGood)]
        [InlineData(BookCondition.Good)]
        [InlineData(BookCondition.Acceptable)]
        public void Constructor_ShouldAcceptEveryDefinedCondition(BookCondition condition)
        {
            //Arrange
            var builder = new PurchasedBookBuilder().SetCondition(condition);

            //Acct
            var book = builder.Build();

            //Assert
            Assert.Equal(condition, book.Condition);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(5)]
        [InlineData(int.MaxValue)]
        public void Constructor_ShouldRejectUndefinedCondition(int value)
        {
            //Arrange
            var builder = new PurchasedBookBuilder().SetCondition((BookCondition)value);

            //Acct
            Action action = () => builder.Build();

            //Assert
            Assert.Throws<InvalidDomainException>(action);
        }

        [Fact]
        public void Equality_ShouldCompareIndependentSnapshotsByValue()
        {
            //Arrange
            var first = new PurchasedBookBuilder().SetIsbn("0-306-40615-2").Build();
            var second = new PurchasedBookBuilder().SetTitle("  Test Book  ").SetIsbn("9780306406157").Build();

            //Acct
            var equal = first == second;

            //Assert
            Assert.NotSame(first, second);
            Assert.True(equal);
            Assert.Equal(first, second);
            Assert.Equal(first.GetHashCode(), second.GetHashCode());
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(2)]
        [InlineData(3)]
        [InlineData(4)]
        [InlineData(5)]
        [InlineData(6)]
        [InlineData(7)]
        [InlineData(8)]
        [InlineData(9)]
        [InlineData(10)]
        [InlineData(11)]
        public void Equality_ShouldDistinguishDifferenceInEverySnapshotField(int field)
        {
            //Arrange
            var first = new PurchasedBookBuilder().Build();
            var builder = new PurchasedBookBuilder();
            switch (field)
            {
                case 0: builder.SetBookId(2); break;
                case 1: builder.SetBookEditionId(2); break;
                case 2: builder.SetSellerId(2); break;
                case 3: builder.SetTitle("Other"); break;
                case 4: builder.SetIsbn("9780306406157"); break;
                case 5: builder.SetPublisher("Other"); break;
                case 6: builder.SetTranslator("Other"); break;
                case 7: builder.SetShopName("Other"); break;
                case 8: builder.SetSlug(new Slug("other")); break;
                case 9: builder.SetImageName("other.jpg"); break;
                case 10: builder.SetCondition(BookCondition.Good); break;
                case 11: builder.SetConditionDescription("Other"); break;
            }

            var second = builder.Build();

            //Acct
            var equal = first == second;

            //Assert
            Assert.False(equal);
            Assert.NotEqual(first, second);
        }
    }
}