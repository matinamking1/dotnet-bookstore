using Shop.Query.Content.Sliders.Shared.DTOs;
using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Query.Shared;

namespace Shop.Query.Content.Sliders.Show
{
    public sealed class GetSliderByIdQueryHandler : IQueryHandler<GetSliderByIdQuery, SliderDto?>
    {
        private readonly ShopContext _context;


        public GetSliderByIdQueryHandler(ShopContext context)
        {
            _context = context;
        }

        public async Task<SliderDto?> Handle(GetSliderByIdQuery request, CancellationToken cancellationToken)
        {
            QueryInput.Id(request.Id);
            cancellationToken.ThrowIfCancellationRequested();
            return await _context.Sliders.Where(x => x.Id == request.Id)
                .Select(x => new SliderDto(x.Id, x.Title, x.ImageName, x.Link)).SingleOrDefaultAsync(cancellationToken);
        }
    }
}