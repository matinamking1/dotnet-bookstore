using Common.Domain;
using Common.Domain.Exceptions;
using Shop.Domain.Customers.Wishlists;
using Shop.Domain.Marketplace.Listings.Enums;
using Test.Domain.Domain.Customers.Wishlists.Builder;

namespace Test.Domain.Domain.Customers.Wishlists
{
    public class WishlistTests
    {
        [Theory]
        [InlineData(1)]
        [InlineData(long.MaxValue)]
        public void Constructor_ShouldCreateEmptyWishlist_ForPositiveUserId(long userId)
        {
            //Arrange
            var builder = new WishlistBuilder().SetUserId(userId);

            //Acct
            var wishlist = builder.Build();

            //Assert
            Assert.Equal(userId, wishlist.UserId);
            Assert.Equal(0L, wishlist.Id);
            Assert.Equal(0L, wishlist.Version);
            Assert.Empty(wishlist.Items);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(long.MinValue)]
        public void Constructor_ShouldRejectNonPositiveUserId(long userId)
        {
            //Arrange
            var builder = new WishlistBuilder().SetUserId(userId);

            //Acct
            Action act = () => builder.Build();

            //Assert
            Assert.Throws<InvalidDomainException>(act);
        }

        public static IEnumerable<object?[]> OptionalFilters()
        {
            foreach (var edition in new long?[] { null, 20 })
            foreach (var price in new decimal?[] { null, 123.45m })
            foreach (var condition in new BookCondition?[]
                         { null, BookCondition.Good })
                yield return new object?[] { edition, price, condition };
        }

        [Theory]
        [MemberData(nameof(OptionalFilters))]
        public void Add_ShouldCopyOptionalFilters_AssignOwnerAndIncrementVersion(long? edition, decimal? price,
            BookCondition? condition)
        {
            //Arrange
            var wishlist = new WishlistBuilder().Build();
            AssignId(wishlist, 42);
            var createdAt = wishlist.CreatedAt;

            //Acct
            var item = wishlist.Add(10, edition, price, condition);

            //Assert
            Assert.Same(item, Assert.Single(wishlist.Items));
            Assert.Equal(42L, item.WishlistId);
            Assert.Equal(10L, item.BookId);
            Assert.Equal(edition, item.BookEditionId);
            Assert.Equal(price, item.MaximumPrice);
            Assert.Equal(condition, item.WorstAcceptableCondition);
            Assert.Equal(0L, item.Id);
            Assert.NotEqual(default, item.CreatedAt);
            Assert.Equal(1L, wishlist.Version);
            Assert.Equal(createdAt, wishlist.CreatedAt);
        }

        public static IEnumerable<object[]> ValidPriceBoundaries()
        {
            yield return new object[] { 0.01m };
            yield return new object[] { 9999999999999999.99m };
        }

        [Theory]
        [MemberData(nameof(ValidPriceBoundaries))]
        public void Add_ShouldAcceptBoundaryIdsAndPositivePrice(decimal price)
        {
            //Arrange
            var wishlist = new WishlistBuilder().Build();

            //Acct
            var item = wishlist.Add(long.MaxValue, long.MaxValue, price, null);

            //Assert
            Assert.Equal(long.MaxValue, item.BookId);
            Assert.Equal(long.MaxValue, item.BookEditionId);
            Assert.Equal(price, item.MaximumPrice);
            Assert.Equal(0L, item.WishlistId);
        }

        [Theory]
        [InlineData(BookCondition.New)]
        [InlineData(BookCondition.LikeNew)]
        [InlineData(BookCondition.VeryGood)]
        [InlineData(BookCondition.Good)]
        [InlineData(BookCondition.Acceptable)]
        public void Add_ShouldAcceptEveryDefinedCondition(BookCondition condition)
        {
            //Arrange
            var wishlist = new WishlistBuilder().Build();

            //Acct
            var item = wishlist.Add(10, null, null, condition);

            //Assert
            Assert.Equal(condition, item.WorstAcceptableCondition);
        }

        [Theory]
        [InlineData("ZeroBook")]
        [InlineData("NegativeBook")]
        [InlineData("ZeroEdition")]
        [InlineData("NegativeEdition")]
        [InlineData("ZeroPrice")]
        [InlineData("NegativePrice")]
        [InlineData("FractionalPrice")]
        [InlineData("TooLargePrice")]
        [InlineData("NegativeCondition")]
        [InlineData("UndefinedCondition")]
        public void Add_ShouldRejectInvalidFilters_WithoutChangingExistingState(string invalid)
        {
            //Arrange
            var wishlist = new WishlistBuilder().Build();
            var existing = wishlist.Add(1, null, null, null);
            var bookId = invalid switch { "ZeroBook" => 0, "NegativeBook" => -1, _ => 10 };
            long? edition = invalid switch { "ZeroEdition" => 0, "NegativeEdition" => -1, _ => null };
            decimal? price = invalid switch
            {
                "ZeroPrice" => 0m, "NegativePrice" => -1m, "FractionalPrice" => 0.001m,
                "TooLargePrice" => 10000000000000000m, _ => null
            };
            var condition = invalid switch
            {
                "NegativeCondition" => (BookCondition?)(-1),
                "UndefinedCondition" => (BookCondition?)999,
                _ => null
            };
            var version = wishlist.Version;

            //Acct
            Action act = () => wishlist.Add(bookId, edition, price, condition);

            //Assert
            Assert.Throws<InvalidDomainException>(act);
            Assert.Same(existing, Assert.Single(wishlist.Items));
            Assert.Equal(version, wishlist.Version);
        }

        [Theory]
        [InlineData(null)]
        [InlineData(20L)]
        public void Add_ShouldRejectDuplicateBookAndEdition_EvenWithDifferentFilters(long? edition)
        {
            //Arrange
            var wishlist = new WishlistBuilder().Build();
            var existing = wishlist.Add(10, edition, 100m, null);
            var version = wishlist.Version;

            //Acct
            Action act = () => wishlist.Add(10, edition, 200m,
                BookCondition.Good);

            //Assert
            Assert.Throws<InvalidDomainException>(act);
            Assert.Same(existing, Assert.Single(wishlist.Items));
            Assert.Equal(100m, existing.MaximumPrice);
            Assert.Null(existing.WorstAcceptableCondition);
            Assert.Equal(version, wishlist.Version);
        }

        [Fact]
        public void Add_ShouldAllowDifferentEditionsOrBooks_AndGeneralBookPreference()
        {
            //Arrange
            var wishlist = new WishlistBuilder().Build();

            //Acct
            wishlist.Add(10, null, null, null);
            wishlist.Add(10, 20, null, null);
            wishlist.Add(10, 30, null, null);
            wishlist.Add(11, null, null, null);

            //Assert
            Assert.Equal(4, wishlist.Items.Count);
            Assert.Equal(4L, wishlist.Version);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(999)]
        public void Remove_ShouldRejectInvalidOrMissingId_WithoutChangingState(long id)
        {
            //Arrange
            var wishlist = new WishlistBuilder().Build();
            var first = wishlist.Add(10, null, null, null);
            var second = wishlist.Add(20, null, null, null);
            AssignId(first, 101);
            AssignId(second, 102);
            var version = wishlist.Version;

            //Acct
            Action act = () => wishlist.Remove(id);

            //Assert
            Assert.Throws<InvalidDomainException>(act);
            Assert.Equal(new[] { first, second }, wishlist.Items);
            Assert.Equal(version, wishlist.Version);
        }

        [Fact]
        public void Remove_ShouldRemoveOnlySelectedItem_AndAllowAddingThePreferenceAgain()
        {
            //Arrange
            var wishlist = new WishlistBuilder().Build();
            var first = wishlist.Add(10, null, null, null);
            var second = wishlist.Add(20, null, null, null);
            AssignId(first, 101);
            AssignId(second, 102);

            //Acct
            wishlist.Remove(101);

            //Assert
            Assert.Same(second, Assert.Single(wishlist.Items));
            Assert.Equal(3L, wishlist.Version);

            //Acct
            Action repeat = () => wishlist.Remove(101);

            //Assert
            Assert.Throws<InvalidDomainException>(repeat);
            Assert.Equal(3L, wishlist.Version);

            //Acct
            var replacement = wishlist.Add(10, null, null, null);

            //Assert
            Assert.NotSame(first, replacement);
            Assert.Equal(2, wishlist.Items.Count);
            Assert.Equal(4L, wishlist.Version);
        }

        [Theory]
        [InlineData(10, 20, 99, BookCondition.New, true)]
        [InlineData(10, 20, 100, BookCondition.Good, true)]
        [InlineData(11, 20, 99, BookCondition.New, false)]
        [InlineData(10, 21, 99, BookCondition.New, false)]
        [InlineData(10, 20, 101, BookCondition.New, false)]
        [InlineData(10, 20, 99, BookCondition.Acceptable, false)]
        public void Matches_ShouldApplyAllFilters_WithoutChangingWishlist(long book, long edition, int price,
            BookCondition condition, bool expected)
        {
            //Arrange
            var wishlist = new WishlistBuilder().Build();
            var item = wishlist.Add(10, 20, 100m, BookCondition.Good);
            var version = wishlist.Version;

            //Acct
            var result = item.Matches(book, edition, price, condition);

            //Assert
            Assert.Equal(expected, result);
            Assert.Equal(version, wishlist.Version);
            Assert.Same(item, Assert.Single(wishlist.Items));
        }

        [Theory]
        [InlineData(20, 100, BookCondition.New)]
        [InlineData(30, 10000, BookCondition.Acceptable)]
        public void Matches_ShouldTreatAbsentFiltersAsUnrestricted_WhileStillCheckingBook(long edition, int price,
            BookCondition condition)
        {
            //Arrange
            var wishlist = new WishlistBuilder().Build();
            var item = wishlist.Add(10, null, null, null);

            //Acct
            var matchingBook = item.Matches(10, edition, price, condition);
            var differentBook = item.Matches(11, edition, price, condition);

            //Assert
            Assert.True(matchingBook);
            Assert.False(differentBook);
        }

        [Fact]
        public void Items_ShouldRejectExternalMutation_AndReflectRootChanges()
        {
            //Arrange
            var wishlist = new WishlistBuilder().Build();
            var items = wishlist.Items;

            //Acct
            var added = wishlist.Add(10, null, null, null);
            Action clear = () => ((IList<WishlistItem>)items).Clear();

            //Assert
            Assert.Same(added, Assert.Single(items));
            Assert.Throws<NotSupportedException>(clear);
            Assert.Equal(1L, wishlist.Version);
        }

        private static void AssignId(BaseEntity entity, long id)
        {
            var property = typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id));
            Assert.NotNull(property);
            property.SetValue(entity, id);
        }
    }
}