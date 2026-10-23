using Shop.Query.Catalog.Reviews.Shared.DTOs;
using Shop.Domain.Catalog.Reviews.Enums;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Query.Security;

namespace Shop.Query.Catalog.Reviews.Shared
{
    internal static class CommentRead
    {
        public static IQueryable<CommentDto> Query(ShopContext context, QueryAccess access)
        {
            var admin = access.HasPermission(Shop.Domain.Identity.Roles.Enums.Permission.ManageCatalog);
            var userId = access.UserId;
            return from comment in context.Comments
                   join user in context.Users on comment.UserId equals user.Id
                   join book in context.Books on comment.BookId equals book.Id
                   where admin || comment.CommentStatus == CommentStatus.Accepted || comment.UserId == userId
                   select new CommentDto
                   {
                       Id = comment.Id,
                       CreatedAt = comment.CreatedAt,
                       BookID = comment.BookId,
                       UserId = comment.UserId,
                       Text = comment.Text,
                       CommentStatus = comment.CommentStatus,
                       ProductTitle = book.Title,
                       UserFullName = (user.Name ?? "") + " " + (user.Family ?? "")
                   };
        }
    }
}