using Shop.Query.Catalog.Reviews.Shared;
using Shop.Query.Catalog.Reviews.Shared.DTOs;
using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Query.Security;
using Shop.Query.Shared;

namespace Shop.Query.Catalog.Reviews.Show
{
    public class GetCommentByIdQueryHandler : IQueryHandler<GetCommentByIdQuery, CommentDto?>
    {
        private readonly ShopContext _context;
        private readonly QueryAccess _access;

        public GetCommentByIdQueryHandler(ShopContext context, QueryAccess access)
        {
            _context = context;
            _access = access;
        }

        public Task<CommentDto?> Handle(GetCommentByIdQuery request, CancellationToken cancellationToken)
        {
            QueryInput.Id(request.CommentId);
            cancellationToken.ThrowIfCancellationRequested();
            return CommentRead.Query(_context, _access)
                .FirstOrDefaultAsync(x => x.Id == request.CommentId, cancellationToken);
        }
    }
}