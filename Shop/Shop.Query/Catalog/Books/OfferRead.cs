using Shop.Domain.Marketplace.Sellers.Enums;
using Shop.Infrastructure.Persistent.Ef;

namespace Shop.Query.Catalog.Books
{
    internal static class OfferRead
    {
        public static IQueryable<BookOfferDto> Query(ShopContext context, DateTime now, bool availableOnly = true)
        {
            var query = from listing in context.Listings
                        join edition in context.BookEditions on listing.BookEditionId equals edition.Id
                        join book in context.Books on edition.BookId equals book.Id
                        join seller in context.Sellers on listing.SellerId equals seller.Id
                        let available = listing.Count - listing.Reservations.Where(x => x.ExpiresAt > now).Sum(x => x.Quantity)
                        where listing.IsActive && seller.SellerStatus == SellerStatus.Accepted
                        select new BookOfferDto
                        {
                            ListingId = listing.Id, BookId = book.Id, BookEditionId = edition.Id,
                            Title = book.Title, Isbn = edition.Isbn, Publisher = edition.Publisher, Translator = edition.Translator,
                            ShopName = seller.ShopName, ImageName = listing.ActualImageName ?? book.ImageName,
                            Condition = listing.Condition, Price = Math.Round(listing.Price * (100 - (listing.DiscountPercentage ?? 0)) / 100m, 2),
                            AvailableCount = available
                        };
            return availableOnly ? query.Where(x => x.AvailableCount > 0) : query;
        }
    }
}
