using Shop.Query.Content.Sliders.Shared.DTOs;
using Common.Query;
using Common.Query.Pagination;

namespace Shop.Query.Content.Sliders.Index
{
    public sealed record GetSlidersQuery(int Page = 1, int Take = 20) : IQuery<PagedResult<SliderDto>>;
}