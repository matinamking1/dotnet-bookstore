using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Domain.Catalog.Editions;
using Shop.Domain.Marketplace.Listings;
using Shop.Domain.Marketplace.Sellers.Enums;
using Shop.Infrastructure.Persistent.Ef;

namespace Shop.Query.Catalog
{
    public record SearchBooksQuery(string? Text = null, string? Author = null, string? Publisher = null,
        string? Translator = null, string? Isbn = null, BookCondition? Condition = null,
        decimal? MaximumPrice = null, int Page = 1, int Take = 20) : IQuery<BookSearchResult>;

    public class BookSearchResult
    {
        public int TotalCount { get; set; }
        public List<BookOfferDto> Items { get; set; } = new();
    }

    public class BookOfferDto
    {
        public long ListingId { get; set; }
        public long BookId { get; set; }
        public long BookEditionId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Isbn { get; set; }
        public string Publisher { get; set; } = string.Empty;
        public string? Translator { get; set; }
        public string ShopName { get; set; } = string.Empty;
        public string ImageName { get; set; } = string.Empty;
        public BookCondition Condition { get; set; }
        public decimal Price { get; set; }
        public int AvailableCount { get; set; }
    }

    public class SearchBooksQueryHandler : IQueryHandler<SearchBooksQuery, BookSearchResult>
    {
        private readonly ShopContext _context;
        private readonly TimeProvider _time;
        public SearchBooksQueryHandler(ShopContext context, TimeProvider time) { _context = context; _time = time; }

        public async Task<BookSearchResult> Handle(SearchBooksQuery request, CancellationToken cancellationToken)
        {
            if (request.Page < 1 || request.Take is < 1 or > 100 || request.MaximumPrice <= 0)
                throw new ArgumentException("فیلتر یا صفحه‌بندی نامعتبر است");
            var now = _time.GetUtcNow().UtcDateTime;
            var query = from listing in _context.Listings
                        join edition in _context.BookEditions on listing.BookEditionId equals edition.Id
                        join book in _context.Books on edition.BookId equals book.Id
                        join seller in _context.Sellers on listing.SellerId equals seller.Id
                        let available = listing.Count - listing.Reservations.Where(r => r.ExpiresAt > now).Sum(r => r.Quantity)
                        // SQL ROUND for non-negative prices matches the domain's AwayFromZero rule.
                        let price = Math.Round(listing.Price * (100 - (listing.DiscountPercentage ?? 0)) / 100m, 2)
                        where listing.IsActive && seller.SellerStatus == SellerStatus.Accepted && available > 0
                        select new { listing, edition, book, seller, available, price };
            if (!string.IsNullOrWhiteSpace(request.Text))
            {
                var text = request.Text.Trim();
                query = query.Where(x => x.book.Title.Contains(text));
            }
            if (!string.IsNullOrWhiteSpace(request.Author))
            {
                var author = request.Author.Trim();
                query = query.Where(x => x.book.Authors.Any(a => a.Name.Contains(author)));
            }
            if (!string.IsNullOrWhiteSpace(request.Publisher))
                query = query.Where(x => x.edition.Publisher.Contains(request.Publisher));
            if (!string.IsNullOrWhiteSpace(request.Translator))
                query = query.Where(x => x.edition.Translator != null && x.edition.Translator.Contains(request.Translator));
            if (request.Isbn != null)
            {
                var isbn = BookEdition.NormalizeIsbn(request.Isbn);
                query = query.Where(x => x.edition.Isbn == isbn);
            }
            if (request.Condition.HasValue) query = query.Where(x => x.listing.Condition == request.Condition);
            if (request.MaximumPrice.HasValue) query = query.Where(x => x.price <= request.MaximumPrice);
            var total = await query.CountAsync(cancellationToken);
            var skip = checked((request.Page - 1) * request.Take);
            var items = await query.OrderBy(x => x.price).ThenBy(x => x.listing.Id).Skip(skip).Take(request.Take)
                .Select(x => new BookOfferDto
                {
                    ListingId = x.listing.Id, BookId = x.book.Id, BookEditionId = x.edition.Id,
                    Title = x.book.Title, Isbn = x.edition.Isbn, Publisher = x.edition.Publisher,
                    Translator = x.edition.Translator, ShopName = x.seller.ShopName,
                    ImageName = x.listing.ActualImageName ?? x.book.ImageName,
                    Condition = x.listing.Condition, Price = x.price, AvailableCount = x.available
                }).ToListAsync(cancellationToken);
            return new BookSearchResult { TotalCount = total, Items = items };
        }
    }
}
