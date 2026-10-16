using Shop.Domain.Catalog.Reviews;
using Shop.Domain.Catalog.Reviews.Repository;
using Shop.Infrastructure.Persistent.Ef.Shared;

namespace Shop.Infrastructure.Persistent.Ef.Catalog.Reviews
{
    public class CommentRepository : BaseRepository<Comment>, ICommentRepository
    {
        public CommentRepository(ShopContext context) : base(context)
        {
        }
    }
}