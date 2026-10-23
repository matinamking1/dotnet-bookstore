using Common.Query;
using Common.Query.Pagination;
using Shop.Query.Shared;
using Shop.Domain.Catalog.Editions;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Query.Catalog.Books.Index.Search.DTOs;

namespace Shop.Query.Catalog.Books.Index.Search
{
    public class SearchBooksQueryHandler : IQueryHandler<SearchBooksQuery, PagedResult<BookOfferDto>>
    {
        private readonly ShopContext _context;
        private readonly TimeProvider _time;

        public SearchBooksQueryHandler(ShopContext context, TimeProvider time)
        {
            _context = context;
            _time = time;
        }

        public async Task<PagedResult<BookOfferDto>> Handle(SearchBooksQuery request,
            CancellationToken cancellationToken)
        {
            PageRequest.CalculateOffset(request.Page, request.Take);

            Shared.QueryInput.Enum(request.Condition);

            foreach (var text in new[]
                         { request.Text, request.Author, request.Publisher, request.Translator, request.Isbn })
                Shared.QueryInput.Text(text);

            if (request.MaximumPrice.HasValue && (request.MaximumPrice <= 0 ||
                                                  decimal.Round(request.MaximumPrice.Value, 2) !=
                                                  request.MaximumPrice || request.MaximumPrice > 9999999999999999.99m))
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
                query = query.Where(x => _context.Books.Where(b => b.Id == x.BookId).Any(b =>
                    b.Authors.Any(link =>
                        _context.Authors.Any(a => a.Id == link.AuthorId && a.Name.Contains(author)))));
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

            return await ReadPaging.Read(
                query.OrderBy(x => x.Price).ThenBy(x => x.ListingId),
                request.Page, request.Take, cancellationToken);
        }
    }
}
