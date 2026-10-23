using Shop.Query.Customers.Users.Index.DTOs;
using Common.Query;
using Common.Query.Pagination;

namespace Shop.Query.Customers.Users.Index
{
    public sealed record GetUsersQuery(int Page = 1, int Take = 20, string? Text = null)
        : IQuery<PagedResult<UserSummaryDto>>;
}