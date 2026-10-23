using Shop.Query.Geography.States.Shared.DTOs;
using Common.Query;
using Common.Query.Pagination;

namespace Shop.Query.Geography.States.Index
{
    public sealed record GetStatesQuery(int Page = 1, int Take = 20) : IQuery<PagedResult<StateDto>>;
}