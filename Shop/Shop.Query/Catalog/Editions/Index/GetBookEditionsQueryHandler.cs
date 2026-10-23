using Shop.Query.Catalog.Editions.Shared;
using Shop.Query.Catalog.Editions.Shared.DTOs;
using Common.Query;
using Common.Query.Pagination;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Query.Shared;

namespace Shop.Query.Catalog.Editions.Index
{
    public sealed class GetBookEditionsQueryHandler : IQueryHandler<GetBookEditionsQuery, PagedResult<BookEditionDto>>
    {
        private readonly ShopContext _context;

        public GetBookEditionsQueryHandler(ShopContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<BookEditionDto>> Handle(GetBookEditionsQuery request,
            CancellationToken cancellationToken)
        {
            QueryInput.Id(request.BookId);
            return await ReadPaging.Read(EditionRead.Query(_context, bookId: request.BookId), request.Page,
                request.Take, cancellationToken);
        }
    }
}