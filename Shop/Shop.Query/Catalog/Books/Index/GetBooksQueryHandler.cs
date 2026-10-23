using Common.Query;
using Common.Query.Pagination;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Query.Catalog.Books.Index.DTOs;
using Shop.Query.Security;
using Shop.Query.Shared;

namespace Shop.Query.Catalog.Books.Index
{
    public sealed class GetBooksQueryHandler : IQueryHandler<GetBooksQuery, PagedResult<BookSummaryDto>>
    {
        private readonly ShopContext _context;
        private readonly QueryAccess _access;

        public GetBooksQueryHandler(ShopContext context, QueryAccess access)
        {
            _context = context;
            _access = access;
        }

        public async Task<PagedResult<BookSummaryDto>> Handle(GetBooksQuery request,
            CancellationToken cancellationToken)
        {
            _access.RequireAdministrator(Shop.Domain.Identity.Roles.Enums.Permission.ManageCatalog);
            QueryInput.Text(request.Text);
            cancellationToken.ThrowIfCancellationRequested();

            var query = _context.Books.AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.Text))
            {
                var text = request.Text.Trim();
                query = query.Where(x => x.Title.Contains(text));
            }

            return await ReadPaging.Read(
                query.OrderBy(x => x.Id)
                    .Select(x => new BookSummaryDto(x.Id, x.Title, x.Slug.Value, x.ImageName)),
                request.Page,
                request.Take,
                cancellationToken
            );
        }
    }
}