using Common.Query.Pagination;
using Shop.Domain.Catalog.Reviews.Enums;

namespace Shop.Query.Comment.DTOs.Filter
{
    public class CommentFilterParam : PaginationParameters
    {
        public long? BookId { get; set; }
        public long? UserId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public CommentStatus? CommentStatus { get; set; }
    }
}