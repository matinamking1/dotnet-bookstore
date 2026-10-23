using Common.Query;
using Common.Query.Pagination;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Query.Catalog.Authors.Index.DTOs;
using Shop.Query.Shared;

namespace Shop.Query.Catalog.Authors.Index
{
    public class GetAuthorsQueryHandler : IQueryHandler<GetAuthorsQuery, PagedResult<AuthorSummaryDto>>
    {
        private readonly ShopContext _context;
        public GetAuthorsQueryHandler(ShopContext context) => _context = context;

        public Task<PagedResult<AuthorSummaryDto>> Handle(GetAuthorsQuery request, CancellationToken cancellationToken)
        {
            QueryInput.Text(request.Text);
            var query = _context.Authors.AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.Text))
            {
                var text = request.Text.Trim();
                query = query.Where(x => x.Name.Contains(text));
            }

            return ReadPaging.Read(
                query.OrderBy(x => x.Name)
                    .ThenBy(x => x.Id)
                    .Select(x => new AuthorSummaryDto(x.Id, x.Name, x.Slug.Value)),
                request.Page,
                request.Take,
                cancellationToken
            );
        }
    }
}