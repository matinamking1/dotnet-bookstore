using Common.Query;
using Common.Query.Pagination;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Query.Security;
using Shop.Query.Shared;

namespace Shop.Query.Catalog.Books
{
    public sealed record GetBooksQuery(int Page=1, int Take=20, string? Text=null) : IQuery<PagedResult<BookSummaryDto>>;
    public sealed record BookSummaryDto(long Id, string Title, string Slug, string ImageName);
    public sealed class GetBooksQueryHandler : IQueryHandler<GetBooksQuery, PagedResult<BookSummaryDto>>
    {
        private readonly ShopContext _context;
        private readonly QueryAccess _access;
        
        public GetBooksQueryHandler(ShopContext context, QueryAccess access) { _context = context; _access = access; }
        public async Task<PagedResult<BookSummaryDto>> Handle(GetBooksQuery request, CancellationToken cancellationToken)
        {
            _access.RequireAdministrator(); QueryInput.Text(request.Text);
            var query=_context.Books.AsQueryable();
            if (!string.IsNullOrWhiteSpace(request.Text)) query=query.Where(x => x.Title.Contains(request.Text));
            return await ReadPaging.Read(query.OrderBy(x => x.Id).Select(x => new BookSummaryDto(x.Id,x.Title,x.Slug.Value,x.ImageName)), request.Page,request.Take,cancellationToken);
        }
    }
}
