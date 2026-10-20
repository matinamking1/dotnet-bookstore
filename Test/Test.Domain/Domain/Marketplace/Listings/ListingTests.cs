using Common.Domain;
using Common.Domain.Exceptions;
using Shop.Domain.Marketplace.Listings;
using Shop.Domain.Marketplace.Listings.Enums;
using Shop.Domain.Marketplace.Listings.Exceptions;
using Test.Domain.Domain.Marketplace.Listings.Builder;

namespace Test.Domain.Domain.Marketplace.Listings
{
    public class ListingTests
    {
        private static readonly DateTime Now = new(2026, 10, 20, 12, 0, 0, DateTimeKind.Utc);

        public static IEnumerable<object?[]> InvalidDetails()
        {
            yield return new object?[] { -1, 100m, null, BookCondition.New, "New", null };
            foreach (var price in new[] { 0m, -1m, 1.001m, 10000000000000000m })
                yield return new object?[] { 10, price, null, BookCondition.New, "New", null };
            foreach (var discount in new[] { -1, 100 })
                yield return new object?[] { 10, 100m, discount, BookCondition.New, "New", null };
            yield return new object?[] { 10, 0.01m, 99, BookCondition.New, "New", null };
            foreach (var condition in new[] { (BookCondition)(-1), (BookCondition)99 })
                yield return new object?[] { 10, 100m, null, condition, "New", null };
            foreach (var description in new[] { null, "", " ", new string('a', 2001) })
                yield return new object?[] { 10, 100m, null, BookCondition.New, description, null };
            foreach (var image in new[] { "", " ", new string('a', 121) })
                yield return new object?[] { 10, 100m, null, BookCondition.New, "New", image };
            foreach (var condition in Enum.GetValues<BookCondition>().Where(x => x != BookCondition.New))
                yield return new object?[] { 10, 100m, null, condition, "Used", null };
        }

        [Fact]
        public void Constructor_ShouldCreateInactiveListingWithValidDefaults()
        {
            //Arrange
            var before = DateTime.UtcNow;

            //Acct
            var listing = new ListingBuilder().Build();

            //Assert
            Assert.Equal(1L, listing.SellerId);
            Assert.Equal(1L, listing.BookEditionId);
            Assert.Equal(10, listing.Count);
            Assert.Equal(100000m, listing.Price);
            Assert.Null(listing.DiscountPercentage);
            Assert.Equal(BookCondition.New, listing.Condition);
            Assert.Equal("New book", listing.ConditionDescription);
            Assert.Null(listing.ActualImageName);
            Assert.False(listing.IsActive);
            Assert.Equal(0L, listing.Version);
            Assert.Empty(listing.Reservations);
            Assert.InRange(listing.CreatedAt, before, DateTime.UtcNow);
        }

        [Theory]
        [InlineData(0L, 1L)]
        [InlineData(-1L, 1L)]
        [InlineData(1L, 0L)]
        [InlineData(1L, -1L)]
        public void Constructor_ShouldRejectInvalidReferences(long sellerId, long editionId)
        {
            //Arrange
            var builder = new ListingBuilder().SetSellerId(sellerId).SetBookEditionId(editionId);

            //Acct
            Action action = () => builder.Build();

            //Assert
            Assert.Throws<InvalidDomainException>(action);
        }

        [Theory]
        [MemberData(nameof(InvalidDetails))]
        public void Constructor_ShouldRejectInvalidDetails(int count, decimal price, int? discount,
            BookCondition condition, string? description, string? image)
        {
            //Arrange
            var builder = new ListingBuilder().SetCount(count).SetPrice(price).SetDiscountPercentage(discount)
                .SetCondition(condition).SetConditionDescription(description!).SetActualImageName(image);

            //Acct
            Action action = () => builder.Build();

            //Assert
            Assert.Throws<InvalidDomainException>(action);
        }

        [Theory]
        [InlineData(BookCondition.New)]
        [InlineData(BookCondition.LikeNew)]
        [InlineData(BookCondition.VeryGood)]
        [InlineData(BookCondition.Good)]
        [InlineData(BookCondition.Acceptable)]
        public void Constructor_ShouldAcceptDefinedConditionsAndTrimDetails(BookCondition condition)
        {
            //Arrange
            var builder = new ListingBuilder().SetCondition(condition)
                .SetConditionDescription("  Book condition  ").SetActualImageName("  actual.jpg  ");

            //Acct
            var listing = builder.Build();

            //Assert
            Assert.Equal(condition, listing.Condition);
            Assert.Equal("Book condition", listing.ConditionDescription);
            Assert.Equal("actual.jpg", listing.ActualImageName);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(int.MaxValue)]
        public void Constructor_ShouldAcceptStockBoundaries(int count)
        {
            //Arrange
            var builder = new ListingBuilder().SetCount(count);

            //Acct
            var listing = builder.Build();

            //Assert
            Assert.Equal(count, listing.Count);
            Assert.Equal(count, listing.AvailableCount(Now));
        }

        [Fact]
        public void Constructor_ShouldAcceptMaximumTextLengthsAndPrice()
        {
            //Arrange
            var description = new string('a', 2000);
            var image = new string('b', 120);

            //Acct
            var listing = new ListingBuilder().SetConditionDescription(description).SetActualImageName(image)
                .SetPrice(9999999999999999.99m).Build();

            //Assert
            Assert.Equal(description, listing.ConditionDescription);
            Assert.Equal(image, listing.ActualImageName);
            Assert.Equal(9999999999999999.99m, listing.SalePrice);
        }

        public static TheoryData<decimal, int?, decimal> SalePrices => new()
        {
            { 100m, null, 100m }, { 100m, 0, 100m }, { 100m, 99, 1m },
            { 1.01m, 50, 0.51m }, { 0.01m, null, 0.01m }
        };

        [Theory]
        [MemberData(nameof(SalePrices))]
        public void SalePrice_ShouldApplyDiscountAndRoundAwayFromZero(decimal price, int? discount, decimal expected)
        {
            //Arrange
            var listing = new ListingBuilder().SetPrice(price).SetDiscountPercentage(discount).Build();

            //Acct
            var salePrice = listing.SalePrice;

            //Assert
            Assert.Equal(expected, salePrice);
            Assert.Equal(0L, listing.Version);
        }

        [Fact]
        public void Edit_ShouldReplaceDetailsAndPreserveIdentity()
        {
            //Arrange
            var listing = new ListingBuilder().Build();
            var createdAt = listing.CreatedAt;

            //Acct
            listing.Edit(0, 200m, 25, BookCondition.Good, " Used ", " photo.jpg ", Now);

            //Assert
            Assert.Equal(0, listing.Count);
            Assert.Equal(200m, listing.Price);
            Assert.Equal(25, listing.DiscountPercentage);
            Assert.Equal(150m, listing.SalePrice);
            Assert.Equal(BookCondition.Good, listing.Condition);
            Assert.Equal("Used", listing.ConditionDescription);
            Assert.Equal("photo.jpg", listing.ActualImageName);
            Assert.Equal(1L, listing.SellerId);
            Assert.Equal(1L, listing.BookEditionId);
            Assert.Equal(createdAt, listing.CreatedAt);
            Assert.Equal(1L, listing.Version);
        }

        [Theory]
        [MemberData(nameof(InvalidDetails))]
        public void Edit_ShouldPreserveStateWhenDetailsAreInvalid(int count, decimal price, int? discount,
            BookCondition condition, string? description, string? image)
        {
            //Arrange
            var listing = new ListingBuilder().Build();
            var before = Snapshot(listing);

            //Acct
            Action action = () => listing.Edit(count, price, discount, condition, description!, image, Now);

            //Assert
            Assert.Throws<InvalidDomainException>(action);
            Assert.Equal(before, Snapshot(listing));
        }

        [Fact]
        public void Edit_ShouldRejectChangesWhileReservationIsActive()
        {
            //Arrange
            var listing = ActiveListing();
            listing.Reserve(1, 2, Now, Now.AddMinutes(10));
            var before = Snapshot(listing);

            //Acct
            Action action = () => listing.Edit(20, 200m, null, BookCondition.New, "New", null, Now);

            //Assert
            Assert.Throws<ListingReservedDomainException>(action);
            Assert.Equal(before, Snapshot(listing));
        }

        [Theory]
        [InlineData(10)]
        [InlineData(11)]
        public void Edit_ShouldAllowChangesWhenReservationsHaveExpired(int minutes)
        {
            //Arrange
            var listing = ActiveListing();
            listing.Reserve(1, 2, Now, Now.AddMinutes(10));
            var version = listing.Version;

            //Acct
            listing.Edit(1, 200m, null, BookCondition.New, "New", null, Now.AddMinutes(minutes));

            //Assert
            Assert.Equal(1, listing.Count);
            Assert.Equal(version + 1, listing.Version);
            Assert.Equal(1, listing.AvailableCount(Now.AddMinutes(minutes)));
        }

        [Fact]
        public void Activate_ShouldEnableListingAndIncrementVersion()
        {
            //Arrange
            var listing = new ListingBuilder().Build();

            //Acct
            listing.Activate(true);

            //Assert
            Assert.True(listing.IsActive);
            Assert.Equal(1L, listing.Version);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void Activate_ShouldPreserveStateWhenSellerIsNotAccepted(bool alreadyActive)
        {
            //Arrange
            var listing = new ListingBuilder().Build();
            if (alreadyActive) listing.Activate(true);
            var before = Snapshot(listing);

            //Acct
            Action action = () => listing.Activate(false);

            //Assert
            Assert.Throws<InvalidDomainException>(action);
            Assert.Equal(before, Snapshot(listing));
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void Deactivate_ShouldDisableListingAndIncrementVersion(bool alreadyActive)
        {
            //Arrange
            var listing = new ListingBuilder().Build();
            if (alreadyActive) listing.Activate(true);
            var version = listing.Version;

            //Acct
            listing.Deactivate();

            //Assert
            Assert.False(listing.IsActive);
            Assert.Equal(version + 1, listing.Version);
        }

        [Theory]
        [InlineData(0L)]
        [InlineData(42L)]
        public void Reserve_ShouldCreateOwnedReservationWithoutReducingPhysicalStock(long listingId)
        {
            //Arrange
            var listing = ActiveListing();
            var property = typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id));
            Assert.NotNull(property);
            property.SetValue(listing, listingId);
            var version = listing.Version;

            //Acct
            listing.Reserve(7, 3, Now, Now.AddMinutes(10));

            //Assert
            var reservation = Assert.Single(listing.Reservations);
            Assert.Equal(listingId, reservation.ListingId);
            Assert.Equal(7L, reservation.OrderId);
            Assert.Equal(3, reservation.Quantity);
            Assert.Equal(Now.AddMinutes(10), reservation.ExpiresAt);
            Assert.Equal(10, listing.Count);
            Assert.Equal(7, listing.AvailableCount(Now));
            Assert.Equal(version + 1, listing.Version);
        }

        [Theory]
        [InlineData(0L, 1)]
        [InlineData(-1L, 1)]
        [InlineData(1L, 0)]
        [InlineData(1L, -1)]
        public void Reserve_ShouldRejectInvalidOrderOrQuantity(long orderId, int quantity)
        {
            //Arrange
            var listing = ActiveListing();
            var before = Snapshot(listing);

            //Acct
            Action action = () => listing.Reserve(orderId, quantity, Now, Now.AddMinutes(10));

            //Assert
            Assert.Throws<InvalidDomainException>(action);
            Assert.Equal(before, Snapshot(listing));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Reserve_ShouldRejectNonFutureExpiry(int offset)
        {
            //Arrange
            var listing = ActiveListing();
            var before = Snapshot(listing);

            //Acct
            Action action = () => listing.Reserve(1, 1, Now, Now.AddMinutes(offset));

            //Assert
            Assert.Throws<InvalidDomainException>(action);
            Assert.Equal(before, Snapshot(listing));
        }

        [Fact]
        public void Reserve_ShouldRejectInactiveListing()
        {
            //Arrange
            var listing = new ListingBuilder().Build();
            var before = Snapshot(listing);

            //Acct
            Action action = () => listing.Reserve(1, 1, Now, Now.AddMinutes(10));

            //Assert
            Assert.Throws<InvalidDomainException>(action);
            Assert.Equal(before, Snapshot(listing));
        }

        [Theory]
        [InlineData(0, 1)]
        [InlineData(10, 11)]
        public void Reserve_ShouldRejectQuantityExceedingAvailableStock(int stock, int quantity)
        {
            //Arrange
            var listing = new ListingBuilder().SetCount(stock).Build();
            listing.Activate(true);
            var before = Snapshot(listing);

            //Acct
            Action action = () => listing.Reserve(1, quantity, Now, Now.AddMinutes(10));

            //Assert
            Assert.Throws<InsufficientStockDomainException>(action);
            Assert.Equal(before, Snapshot(listing));
        }

        [Fact]
        public void Reserve_ShouldAccountForOtherOrdersAndAllowExactRemainingStock()
        {
            //Arrange
            var listing = ActiveListing();
            listing.Reserve(1, 4, Now, Now.AddMinutes(10));

            //Acct
            listing.Reserve(2, 6, Now, Now.AddMinutes(10));

            //Assert
            Assert.Equal(0, listing.AvailableCount(Now));
            Assert.Equal(10, listing.Count);
            Assert.Equal(2, listing.Reservations.Count);
            Assert.Equal(3L, listing.Version);
        }

        [Fact]
        public void Reserve_ShouldPreserveExistingReservationsWhenStockIsInsufficient()
        {
            //Arrange
            var listing = ActiveListing();
            listing.Reserve(1, 4, Now, Now.AddMinutes(10));
            var before = Snapshot(listing);

            //Acct
            Action action = () => listing.Reserve(2, 7, Now, Now.AddMinutes(10));

            //Assert
            Assert.Throws<InsufficientStockDomainException>(action);
            Assert.Equal(before, Snapshot(listing));
        }

        [Fact]
        public void Reserve_ShouldBeIdempotentForIdenticalActiveReservation()
        {
            //Arrange
            var listing = ActiveListing();
            listing.Reserve(1, 10, Now, Now.AddMinutes(10));
            var reservation = Assert.Single(listing.Reservations);
            var before = Snapshot(listing);

            //Acct
            listing.Reserve(1, 10, Now, Now.AddMinutes(10));

            //Assert
            Assert.Equal(before, Snapshot(listing));
            Assert.Same(reservation, Assert.Single(listing.Reservations));
        }

        [Theory]
        [InlineData(3, 10)]
        [InlineData(2, 11)]
        public void Reserve_ShouldRejectChangesToExistingActiveReservation(int quantity, int expiry)
        {
            //Arrange
            var listing = ActiveListing();
            listing.Reserve(1, 2, Now, Now.AddMinutes(10));
            var before = Snapshot(listing);

            //Acct
            Action action = () => listing.Reserve(1, quantity, Now, Now.AddMinutes(expiry));

            //Assert
            Assert.Throws<ListingReservedDomainException>(action);
            Assert.Equal(before, Snapshot(listing));
        }

        [Fact]
        public void Reserve_ShouldRenewExpiredReservationAndRemoveOtherExpiredReservations()
        {
            //Arrange
            var listing = ActiveListing();
            listing.Reserve(1, 2, Now, Now.AddMinutes(10));
            listing.Reserve(2, 3, Now, Now.AddMinutes(10));
            var original = listing.Reservations[0];
            var version = listing.Version;

            //Acct
            listing.Reserve(1, 10, Now.AddMinutes(10), Now.AddMinutes(20));

            //Assert
            var renewed = Assert.Single(listing.Reservations);
            Assert.Same(original, renewed);
            Assert.Equal(10, renewed.Quantity);
            Assert.Equal(Now.AddMinutes(20), renewed.ExpiresAt);
            Assert.Equal(0, listing.AvailableCount(Now.AddMinutes(10)));
            Assert.Equal(version + 1, listing.Version);
        }

        [Fact]
        public void Reserve_ShouldRemoveExpiredReservationsWhenAddingAnotherOrder()
        {
            //Arrange
            var listing = ActiveListing();
            listing.Reserve(1, 10, Now, Now.AddMinutes(10));

            //Acct
            listing.Reserve(2, 10, Now.AddMinutes(10), Now.AddMinutes(20));

            //Assert
            Assert.Equal(2L, Assert.Single(listing.Reservations).OrderId);
            Assert.Equal(0, listing.AvailableCount(Now.AddMinutes(10)));
        }

        [Theory]
        [InlineData(9, 7)]
        [InlineData(10, 10)]
        [InlineData(11, 10)]
        public void AvailableCount_ShouldIgnoreReservationsAtOrAfterExpiryWithoutMutatingState(int minutes,
            int expected)
        {
            //Arrange
            var listing = ActiveListing();
            listing.Reserve(1, 3, Now, Now.AddMinutes(10));
            var before = Snapshot(listing);

            //Acct
            var available = listing.AvailableCount(Now.AddMinutes(minutes));

            //Assert
            Assert.Equal(expected, available);
            Assert.Equal(before, Snapshot(listing));
        }

        [Fact]
        public void Release_ShouldRemoveOnlyRequestedReservationAndRestoreAvailability()
        {
            //Arrange
            var listing = ActiveListing();
            listing.Reserve(1, 3, Now, Now.AddMinutes(10));
            listing.Reserve(2, 2, Now, Now.AddMinutes(10));
            var version = listing.Version;

            //Acct
            listing.Release(1);

            //Assert
            Assert.Equal(2L, Assert.Single(listing.Reservations).OrderId);
            Assert.Equal(8, listing.AvailableCount(Now));
            Assert.Equal(10, listing.Count);
            Assert.Equal(version + 1, listing.Version);
        }

        [Theory]
        [InlineData(-1L)]
        [InlineData(0L)]
        [InlineData(99L)]
        public void Release_ShouldDoNothingForMissingOrder(long orderId)
        {
            //Arrange
            var listing = ActiveListing();
            listing.Reserve(1, 3, Now, Now.AddMinutes(10));
            var before = Snapshot(listing);

            //Acct
            listing.Release(orderId);

            //Assert
            Assert.Equal(before, Snapshot(listing));
        }

        [Fact]
        public void Release_ShouldBeIdempotent()
        {
            //Arrange
            var listing = ActiveListing();
            listing.Reserve(1, 3, Now, Now.AddMinutes(10));
            listing.Release(1);
            var before = Snapshot(listing);

            //Acct
            listing.Release(1);

            //Assert
            Assert.Equal(before, Snapshot(listing));
            Assert.Equal(10, listing.AvailableCount(Now));
        }

        [Fact]
        public void CommitReservation_ShouldReduceStockAndKeepOtherReservations()
        {
            //Arrange
            var listing = ActiveListing();
            listing.Reserve(1, 3, Now, Now.AddMinutes(10));
            listing.Reserve(2, 2, Now, Now.AddMinutes(10));
            var version = listing.Version;

            //Acct
            listing.CommitReservation(1, Now);

            //Assert
            Assert.Equal(7, listing.Count);
            Assert.Equal(5, listing.AvailableCount(Now));
            Assert.Equal(2L, Assert.Single(listing.Reservations).OrderId);
            Assert.Equal(version + 1, listing.Version);
        }

        [Fact]
        public void CommitReservation_ShouldAllowCommittingEntireStock()
        {
            //Arrange
            var listing = ActiveListing();
            listing.Reserve(1, 10, Now, Now.AddMinutes(10));

            //Acct
            listing.CommitReservation(1, Now);

            //Assert
            Assert.Equal(0, listing.Count);
            Assert.Empty(listing.Reservations);
            Assert.Equal(0, listing.AvailableCount(Now));
        }

        [Fact]
        public void CommitReservation_ShouldRejectSecondCommitWithoutReducingStockAgain()
        {
            //Arrange
            var listing = ActiveListing();
            listing.Reserve(1, 3, Now, Now.AddMinutes(10));
            listing.CommitReservation(1, Now);
            var before = Snapshot(listing);

            //Acct
            Action action = () => listing.CommitReservation(1, Now);

            //Assert
            Assert.Throws<ReservationNotFoundDomainException>(action);
            Assert.Equal(before, Snapshot(listing));
        }

        [Theory]
        [InlineData(-1L)]
        [InlineData(0L)]
        [InlineData(99L)]
        public void CommitReservation_ShouldRejectMissingOrderAndPreserveState(long orderId)
        {
            //Arrange
            var listing = ActiveListing();
            listing.Reserve(1, 3, Now, Now.AddMinutes(10));
            var before = Snapshot(listing);

            //Acct
            Action action = () => listing.CommitReservation(orderId, Now);

            //Assert
            Assert.Throws<ReservationNotFoundDomainException>(action);
            Assert.Equal(before, Snapshot(listing));
        }

        [Theory]
        [InlineData(10)]
        [InlineData(11)]
        public void CommitReservation_ShouldRejectExpiredReservation(int minutes)
        {
            //Arrange
            var listing = ActiveListing();
            listing.Reserve(1, 3, Now, Now.AddMinutes(10));
            var before = Snapshot(listing);

            //Acct
            Action action = () => listing.CommitReservation(1, Now.AddMinutes(minutes));

            //Assert
            Assert.Throws<ReservationExpiredDomainException>(action);
            Assert.Equal(before, Snapshot(listing));
        }

        [Fact]
        public void Deactivate_ShouldPreserveExistingReservationForCommit()
        {
            //Arrange
            var listing = ActiveListing();
            listing.Reserve(1, 3, Now, Now.AddMinutes(10));
            listing.Deactivate();
            var version = listing.Version;

            //Acct
            listing.CommitReservation(1, Now);

            //Assert
            Assert.False(listing.IsActive);
            Assert.Equal(7, listing.Count);
            Assert.Empty(listing.Reservations);
            Assert.Equal(version + 1, listing.Version);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        public void Reservations_ShouldPreventExternalCollectionMutation(int operation)
        {
            //Arrange
            var listing = ActiveListing();
            listing.Reserve(1, 3, Now, Now.AddMinutes(10));
            var collection = Assert.IsAssignableFrom<IList<StockReservation>>(listing.Reservations);
            var before = Snapshot(listing);

            //Acct
            Action action = operation == 0 ? () => collection.Clear() : () => collection.RemoveAt(0);

            //Assert
            Assert.True(collection.IsReadOnly);
            Assert.Throws<NotSupportedException>(action);
            Assert.Equal(before, Snapshot(listing));
        }

        private static Listing ActiveListing()
        {
            var listing = new ListingBuilder().Build();
            listing.Activate(true);
            return listing;
        }

        private static object?[] Snapshot(Listing listing) => new object?[]
        {
            listing.Id, listing.CreatedAt, listing.SellerId, listing.BookEditionId,
            listing.Count, listing.Price, listing.DiscountPercentage, listing.Condition,
            listing.ConditionDescription, listing.ActualImageName, listing.IsActive, listing.Version,
            string.Join(";", listing.Reservations.Select(x =>
                $"{x.ListingId}:{x.OrderId}:{x.Quantity}:{x.ExpiresAt:O}"))
        };
    }
}