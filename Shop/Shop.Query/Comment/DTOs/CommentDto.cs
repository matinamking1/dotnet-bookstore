using Common.Query;
using Shop.Domain.Catalog.Reviews.Enums;

namespace Shop.Query.Comment.DTOs
{
    public class CommentDto : AbstractDto
    {
        public long BookID { get; set; }
        public long UserId { get; set; }
        public string UserFullName { get; set; }
        public string ProductTitle { get; set; }
        public string Text { get; set; }
        public CommentStatus CommentStatus { get; set; }
    }
}