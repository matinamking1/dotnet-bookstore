using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Query.Comment.DTOs;

namespace Shop.Query.Comment.GetById
{
    public record GetByIdCommentQuery : IQuery<CommentDto>
    {
        public long CommentId { get; set; }
    }

    public class GetByIdCommentQueryHandler : IQueryHandler<GetByIdCommentQuery, CommentDto>
    {
        private readonly ShopContext _shopContext;

        public GetByIdCommentQueryHandler(ShopContext shopContext)
        {
            _shopContext = shopContext;
        }

        public async Task<CommentDto> Handle(GetByIdCommentQuery request, CancellationToken cancellationToken)
        {
            var comment = await _shopContext.Comments
                .FirstOrDefaultAsync(x => x.Id == request.CommentId, cancellationToken: cancellationToken);

            return comment.Map();
        }
    }
}