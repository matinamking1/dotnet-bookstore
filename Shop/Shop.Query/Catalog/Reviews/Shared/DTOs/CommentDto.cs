using Common.Query.Dtos;
using Shop.Domain.Catalog.Reviews.Enums;

namespace Shop.Query.Catalog.Reviews.Shared.DTOs
{
    public class CommentDto : BaseDto
    {
        public long BookID { get; set; }
        public long UserId { get; set; }
        public string UserFullName { get; set; } = string.Empty;
        public string ProductTitle { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
        public CommentStatus CommentStatus { get; set; }
    }
}