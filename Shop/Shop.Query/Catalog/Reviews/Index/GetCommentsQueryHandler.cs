using Shop.Query.Catalog.Reviews.Index.DTOs;
using Shop.Query.Catalog.Reviews.Shared;
using Common.Query;
using Common.Query.Pagination;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Query.Security;
using Shop.Query.Shared;

namespace Shop.Query.Catalog.Reviews.Index
{
    public class GetCommentsQueryHandler : IQueryHandler<GetCommentsQuery, CommentFilterResult>
    {
        private readonly ShopContext _context;
        private readonly QueryAccess _access;

        public GetCommentsQueryHandler(ShopContext context, QueryAccess access)
        {
            _context = context;
            _access = access;
        }

        public async Task<CommentFilterResult> Handle(GetCommentsQuery request, CancellationToken cancellationToken)
        {
            var filter = request.FilterParams ?? throw new ArgumentNullException(nameof(request.FilterParams));
            var skip = PageRequest.CalculateOffset(filter.PageId, filter.Take);
            QueryInput.Enum(filter.CommentStatus);
            QueryInput.Dates(filter.StartDate, filter.EndDate);
            if (filter.UserId.HasValue) QueryInput.Id(filter.UserId.Value);
            if (filter.BookId.HasValue) QueryInput.Id(filter.BookId.Value);
            cancellationToken.ThrowIfCancellationRequested();
            var query = CommentRead.Query(_context, _access);
            if (filter.UserId.HasValue) query = query.Where(x => x.UserId == filter.UserId);
            if (filter.BookId.HasValue) query = query.Where(x => x.BookID == filter.BookId);
            if (filter.CommentStatus.HasValue) query = query.Where(x => x.CommentStatus == filter.CommentStatus);
            if (filter.StartDate.HasValue)
            {
                var start = filter.StartDate.Value.Date;
                query = query.Where(x => x.CreatedAt >= start);
            }

            if (filter.EndDate.HasValue && filter.EndDate.Value.Date < DateTime.MaxValue.Date)
            {
                var end = filter.EndDate.Value.Date.AddDays(1);
                query = query.Where(x => x.CreatedAt < end);
            }

            var count = await query.CountAsync(cancellationToken);
            var result = new CommentFilterResult
            {
                FilterParams = filter,
                Data = await query.OrderByDescending(x => x.CreatedAt).ThenByDescending(x => x.Id)
                    .Skip(skip).Take(filter.Take).ToListAsync(cancellationToken)
            };
            result.SetPagination(count, filter.Take, filter.PageId);
            return result;
        }
    }
}