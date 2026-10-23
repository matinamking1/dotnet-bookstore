using Shop.Query.Content.Sliders.Shared.DTOs;
using Common.Query;

namespace Shop.Query.Content.Sliders.Show
{
    public sealed record GetSliderByIdQuery(long Id) : IQuery<SliderDto?>;
}