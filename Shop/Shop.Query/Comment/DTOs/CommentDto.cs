using Common.Query;
using Shop.Domain.CommentAgg.Enums;

namespace Shop.Query.Comment.DTOs
{
    public class CommentDto : AbstractBaseDto
    {
        public long ProductID { get; set; }
        public long UserId { get; set; }
        public string UserFullName { get; set; }
        public string ProductTitle { get; set; }
        public string Text { get; set; }
        public CommentStatus CommentStatus { get; set; }
    }
}