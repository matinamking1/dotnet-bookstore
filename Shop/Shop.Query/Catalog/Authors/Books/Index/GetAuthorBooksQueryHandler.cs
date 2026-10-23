using Common.Query;
using Common.Query.Pagination;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Query.Catalog.Books;
using Shop.Query.Catalog.Books.Index.DTOs;
using Shop.Query.Shared;

namespace Shop.Query.Catalog.Authors.Books.Index
{
    public class GetAuthorBooksQueryHandler : IQueryHandler<GetAuthorBooksQuery, PagedResult<BookSummaryDto>>
    {
        private readonly ShopContext _context;
        public GetAuthorBooksQueryHandler(ShopContext context) => _context = context;

        public Task<PagedResult<BookSummaryDto>> Handle(GetAuthorBooksQuery request,
            CancellationToken cancellationToken)
        {
            QueryInput.Id(request.AuthorId);

            return ReadPaging.Read(
                _context.Books
                    .Where(x => x.Authors.Any(link => link.AuthorId == request.AuthorId))
                    .OrderBy(x => x.Id)
                    .Select(x => new BookSummaryDto(x.Id, x.Title, x.Slug.Value, x.ImageName)),
                request.Page,
                request.Take,
                cancellationToken
            );
        }
    }
}