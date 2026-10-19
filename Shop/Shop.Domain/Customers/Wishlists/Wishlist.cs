using Common.Domain;
using Common.Domain.Exceptions;
using Common.Domain.Repository;
using Shop.Domain.Marketplace.Listings;

namespace Shop.Domain.Customers.Wishlists
{
    public sealed class Wishlist : AggregateRoot
    {
        public long UserId { get; private set; }
        public long Version { get; private set; }
        private readonly List<WishlistItem> _items = new();
        public IReadOnlyList<WishlistItem> Items => _items.AsReadOnly();

        private Wishlist()
        {
        }

        public Wishlist(long userId) => UserId = DomainGuard.Id(userId, nameof(UserId));

        public Guid Add(long bookId, long? editionId, decimal? maximumPrice, BookCondition? worstAcceptableCondition)
        {
            DomainGuard.Id(bookId, nameof(bookId));
            if (editionId.HasValue) DomainGuard.Id(editionId.Value, nameof(editionId));
            if (maximumPrice.HasValue) DomainGuard.Amount(maximumPrice.Value, nameof(maximumPrice));
            if (worstAcceptableCondition.HasValue) DomainGuard.EnumValue(worstAcceptableCondition.Value);
            if (_items.Any(x => x.BookId == bookId && x.BookEditionId == editionId))
                throw new InvalidDomainException("کتاب یا نسخه قبلاً در علاقه‌مندی ثبت شده است");
            var item = new WishlistItem(Id, bookId, editionId, maximumPrice, worstAcceptableCondition);
            _items.Add(item);
            Version++;
            return item.Id;
        }

        public void Remove(Guid id)
        {
            var item = _items.FirstOrDefault(x => x.Id == id) ??
                       throw new InvalidDomainException("علاقه‌مندی وجود ندارد");
            _items.Remove(item);
            Version++;
        }
    }

    public sealed class WishlistItem
    {
        public long WishlistId { get; private set; }
        public Guid Id { get; private set; }
        public long BookId { get; private set; }
        public long? BookEditionId { get; private set; }
        public decimal? MaximumPrice { get; private set; }
        public BookCondition? WorstAcceptableCondition { get; private set; }

        private WishlistItem()
        {
        }

        internal WishlistItem(long wishlistId, long bookId, long? editionId, decimal? maximumPrice,
            BookCondition? condition)
        {
            WishlistId = wishlistId;
            Id = Guid.NewGuid();
            BookId = bookId;
            BookEditionId = editionId;
            MaximumPrice = maximumPrice;
            WorstAcceptableCondition = condition;
        }

        public bool Matches(long bookId, long editionId, decimal price, BookCondition condition) =>
            BookId == bookId && (!BookEditionId.HasValue || BookEditionId == editionId) &&
            (!MaximumPrice.HasValue || price <= MaximumPrice) &&
            (!WorstAcceptableCondition.HasValue || condition <= WorstAcceptableCondition);
    }

    public interface IWishlistRepository : IBaseRepository<Wishlist>
    {
        Task<Wishlist?> GetByUser(long userId, CancellationToken cancellationToken = default);
    }
}