using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Query.Comment.DTOs.Filter;

namespace Shop.Query.Comment.GetByFilter
{
    public class GetByFilterCommentQueryHandler : IQueryHandler<GetByFilterCommentQuery, CommentFilterResult>
    {
        private readonly ShopContext _shopContext;

        public GetByFilterCommentQueryHandler(ShopContext shopContext)
        {
            _shopContext = shopContext;
        }

        public async Task<CommentFilterResult> Handle(GetByFilterCommentQuery request,
            CancellationToken cancellationToken)
        {
            var result = _shopContext.Comments.AsQueryable();
            var @params = request.FilterParams;

            if (@params.UserId != null)
            {
                result = result.Where(x => x.UserId == @params.UserId);
            }

            if (@params.CommentStatus != null)
            {
                result = result.Where(x => x.CommentStatus == @params.CommentStatus);
            }

            if (@params.StartDate != null)
            {
                result = result.Where(x => x.CreatedAt.Date >= @params.StartDate.Value.Date);
            }

            if (@params.EndDate != null)
            {
                result = result.Where(x => x.CreatedAt.Date <= @params.EndDate.Value.Date);
            }

            var skip = (@params.PageId - 1) * @params.Take;

            var commentFilter = new CommentFilterResult
            {
                Data = await result
                    .OrderByDescending(x => x.CreatedAt).ThenByDescending(x => x.Id)
                    .Skip(skip)
                    .Take(@params.Take)
                    .Select(x => x.Map())
                    .ToListAsync(cancellationToken: cancellationToken),
                FilterParams = @params
            };

            commentFilter.GeneratePaging(result, @params.Take, @params.PageId);

            return commentFilter;
        }
    }
}