using Shop.Domain.Marketplace.Listings.Exceptions;
using Common.Domain;
using Common.Domain.Exceptions;

namespace Shop.Domain.Marketplace.Listings
{
    public sealed class Listing : AggregateRoot
    {
        public long SellerId { get; private set; }
        public long BookEditionId { get; private set; }
        public decimal Price { get; private set; }
        public int Count { get; private set; }
        public int? DiscountPercentage { get; private set; }
        public BookCondition Condition { get; private set; }
        public string ConditionDescription { get; private set; } = string.Empty;
        public string? ActualImageName { get; private set; }
        public bool IsActive { get; private set; }
        public long Version { get; private set; }
        private readonly List<StockReservation> _reservations = new();
        public IReadOnlyList<StockReservation> Reservations => _reservations.AsReadOnly();
        public decimal SalePrice => decimal.Round(Price * (100 - (DiscountPercentage ?? 0)) / 100m, 2, MidpointRounding.AwayFromZero);

        private Listing() { }

        public Listing(long sellerId, long bookEditionId, int count, decimal price,
            int? discountPercentage, BookCondition condition, string conditionDescription, string? actualImageName)
        {
            SellerId = DomainGuard.Id(sellerId, nameof(SellerId));
            BookEditionId = DomainGuard.Id(bookEditionId, nameof(BookEditionId));
            SetDetails(count, price, discountPercentage, condition, conditionDescription, actualImageName);
        }

        public void Edit(int count, decimal price, int? discountPercentage, BookCondition condition,
            string conditionDescription, string? actualImageName, DateTime now)
        {
            if (_reservations.Any(x => x.ExpiresAt > now))
                throw new ListingReservedDomainException("عرضه دارای رزرو فعال قابل ویرایش نیست");
            SetDetails(count, price, discountPercentage, condition, conditionDescription, actualImageName);
            Version++;
        }

        private void SetDetails(int count, decimal price, int? discountPercentage, BookCondition condition,
            string description, string? image)
        {
            if (count < 0) throw new InvalidDomainException("موجودی نمی‌تواند منفی باشد");
            DomainGuard.Amount(price, nameof(Price));
            if (discountPercentage is < 0 or > 99) throw new InvalidDomainException("تخفیف باید بین صفر و ۹۹ باشد");
            if (decimal.Round(price * (100 - (discountPercentage ?? 0)) / 100m, 2, MidpointRounding.AwayFromZero) <= 0)
                throw new InvalidDomainException("قیمت پس از تخفیف باید مثبت باشد");
            DomainGuard.EnumValue(condition);
            var validDescription = DomainGuard.Text(description, nameof(ConditionDescription), 2000);
            var validImage = image == null ? null : DomainGuard.Text(image, nameof(ActualImageName), 120);
            if (condition != BookCondition.New && validImage == null)
                throw new InvalidDomainException("کتاب دست‌دوم به عکس واقعی نیاز دارد");
            Count = count;
            Price = price;
            DiscountPercentage = discountPercentage;
            Condition = condition;
            ConditionDescription = validDescription;
            ActualImageName = validImage;
        }

        public void Activate(bool sellerAccepted)
        {
            if (!sellerAccepted) throw new InvalidDomainException("فروشنده تأیید نشده است");
            IsActive = true;
            Version++;
        }

        public void Deactivate()
        {
            IsActive = false;
            Version++;
        }

        public int AvailableCount(DateTime now) => Count - _reservations.Where(x => x.ExpiresAt > now).Sum(x => x.Quantity);

        public void Reserve(long orderId, int quantity, DateTime now, DateTime expiresAt)
        {
            DomainGuard.Id(orderId, nameof(orderId));
            DomainGuard.Positive(quantity, nameof(quantity));
            if (!IsActive || expiresAt <= now) throw new InvalidDomainException("عرضه یا زمان رزرو نامعتبر است");
            var previous = _reservations.FirstOrDefault(x => x.OrderId == orderId);
            if (previous != null && previous.ExpiresAt > now)
            {
                if (previous.Quantity == quantity && previous.ExpiresAt == expiresAt) return;
                throw new ListingReservedDomainException("این سفارش قبلاً رزرو شده است");
            }
            if (quantity > AvailableCount(now)) throw new InsufficientStockDomainException("موجودی کافی نیست");
            _reservations.RemoveAll(x => x.ExpiresAt <= now && x.OrderId != orderId);
            if (previous == null) _reservations.Add(new StockReservation(Id, orderId, quantity, expiresAt));
            else previous.Renew(quantity, expiresAt);
            Version++;
        }

        public void Release(long orderId)
        {
            if (_reservations.RemoveAll(x => x.OrderId == orderId) > 0) Version++;
        }

        public void CommitReservation(long orderId, DateTime now)
        {
            var reservation = _reservations.FirstOrDefault(x => x.OrderId == orderId)
                ?? throw new ReservationNotFoundDomainException("رزرو سفارش وجود ندارد");
            if (reservation.ExpiresAt <= now) throw new ReservationExpiredDomainException("رزرو منقضی شده است");
            if (Count < reservation.Quantity) throw new InsufficientStockDomainException("موجودی کافی نیست");
            Count -= reservation.Quantity;
            _reservations.Remove(reservation);
            Version++;
        }
    }

    public enum BookCondition { New, LikeNew, VeryGood, Good, Acceptable }

    public sealed class StockReservation
    {
        public long ListingId { get; private set; }
        public long OrderId { get; private set; }
        public int Quantity { get; private set; }
        public DateTime ExpiresAt { get; private set; }
        private StockReservation() { }
        internal StockReservation(long listingId, long orderId, int quantity, DateTime expiresAt)
        {
            ListingId = listingId;
            OrderId = orderId;
            Quantity = quantity;
            ExpiresAt = expiresAt;
        }

        internal void Renew(int quantity, DateTime expiresAt)
        {
            Quantity = quantity;
            ExpiresAt = expiresAt;
        }
    }
}
