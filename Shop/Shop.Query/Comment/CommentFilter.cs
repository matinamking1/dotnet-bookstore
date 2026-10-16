using Shop.Query.Comment.DTOs;


namespace Shop.Query.Comment
{
    internal static class CommentFilter
    {
        public static CommentDto? Map(this Domain.Catalog.Reviews.Comment? comment)
        {
            if (comment == null)
            {
                return null;
            }

            return new CommentDto
            {
                Id = comment.Id,
                CreatedAt = comment.CreatedAt,
                BookID = comment.BookId,
                UserId = comment.UserId,
                Text = comment.Text,
                CommentStatus = comment.CommentStatus
            };
        }
    }
}