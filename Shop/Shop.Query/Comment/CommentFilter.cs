using Shop.Query.Comment.DTOs;


namespace Shop.Query.Comment
{
    internal static class CommentFilter
    {
        public static CommentDto? Map(this Domain.CommentAgg.Comment? comment)
        {
            if (comment == null)
            {
                return null;
            }

            return new CommentDto
            {
                Id = comment.Id,
                CreatedAt = comment.CreatedAt,
                ProductID = comment.ProductId,
                UserId = comment.UserId,
                Text = comment.Text,
                CommentStatus = comment.CommentStatus
            };
        }
    }
}