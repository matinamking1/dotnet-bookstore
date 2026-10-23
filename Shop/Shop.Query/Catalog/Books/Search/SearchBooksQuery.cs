using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Domain.Catalog.Editions;
using Shop.Domain.Marketplace.Listings.Enums;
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
            var offset = Common.Query.Pagination.PageRequest.CalculateOffset(request.Page, request.Take);
            Shop.Query.Shared.QueryInput.Enum(request.Condition);
            foreach (var text in new[] { request.Text, request.Author, request.Publisher, request.Translator, request.Isbn })
                Shop.Query.Shared.QueryInput.Text(text);
            if (request.MaximumPrice.HasValue && (request.MaximumPrice <= 0 || decimal.Round(request.MaximumPrice.Value, 2) != request.MaximumPrice || request.MaximumPrice > 9999999999999999.99m))
                throw new ArgumentException("Invalid maximum price.");
            cancellationToken.ThrowIfCancellationRequested();
            var now = _time.GetUtcNow().UtcDateTime;
            var query = Shop.Query.Catalog.Books.OfferRead.Query(_context, now);
            if (!string.IsNullOrWhiteSpace(request.Text))
            {
                var text = request.Text.Trim();
                query = query.Where(x => x.Title.Contains(text));
            }
            if (!string.IsNullOrWhiteSpace(request.Author))
            {
                var author = request.Author.Trim();
                query = query.Where(x => _context.Books.Where(b => b.Id == x.BookId).Any(b => b.Authors.Any(link => _context.Authors.Any(a => a.Id == link.AuthorId && a.Name.Contains(author)))));
            }
            if (!string.IsNullOrWhiteSpace(request.Publisher))
                query = query.Where(x => x.Publisher.Contains(request.Publisher));
            if (!string.IsNullOrWhiteSpace(request.Translator))
                query = query.Where(x => x.Translator != null && x.Translator.Contains(request.Translator));
            if (request.Isbn != null)
            {
                var isbn = BookEdition.NormalizeIsbn(request.Isbn);
                query = query.Where(x => x.Isbn == isbn);
            }
            if (request.Condition.HasValue) query = query.Where(x => x.Condition == request.Condition);
            if (request.MaximumPrice.HasValue) query = query.Where(x => x.Price <= request.MaximumPrice);
            var total = await query.CountAsync(cancellationToken);
            var skip = offset;
            var items = await query.OrderBy(x => x.Price).ThenBy(x => x.ListingId).Skip(skip).Take(request.Take)
.ToListAsync(cancellationToken);
            return new BookSearchResult { TotalCount = total, Items = items };
        }
    }
}
