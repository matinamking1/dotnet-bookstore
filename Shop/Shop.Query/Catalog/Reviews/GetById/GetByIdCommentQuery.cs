using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Query.Comment.DTOs;
using Shop.Query.Security;
using Shop.Query.Shared;

namespace Shop.Query.Comment.GetById
{
    public record GetByIdCommentQuery : IQuery<CommentDto?>
    {
        public long CommentId { get; set; }
    }

    public class GetByIdCommentQueryHandler : IQueryHandler<GetByIdCommentQuery, CommentDto?>
    {
        private readonly ShopContext _context;
        private readonly QueryAccess _access;
        public GetByIdCommentQueryHandler(ShopContext context, QueryAccess access) { _context = context; _access = access; }
        public Task<CommentDto?> Handle(GetByIdCommentQuery request, CancellationToken cancellationToken)
        {
            QueryInput.Id(request.CommentId);
            cancellationToken.ThrowIfCancellationRequested();
            return CommentRead.Query(_context, _access).FirstOrDefaultAsync(x => x.Id == request.CommentId, cancellationToken);
        }
    }
}
