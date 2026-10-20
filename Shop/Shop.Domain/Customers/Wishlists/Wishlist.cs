using Common.Domain;
using Common.Domain.Exceptions;
using Shop.Domain.Marketplace.Listings.Enums;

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

        public WishlistItem Add(long bookId, long? editionId, decimal? maximumPrice,
            BookCondition? worstAcceptableCondition)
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
            return item;
        }

        public void Remove(long id)
        {
            DomainGuard.Id(id, nameof(id));
            var item = _items.FirstOrDefault(x => x.Id == id) ??
                       throw new InvalidDomainException("علاقه‌مندی وجود ندارد");
            _items.Remove(item);
            Version++;
        }
    }
}