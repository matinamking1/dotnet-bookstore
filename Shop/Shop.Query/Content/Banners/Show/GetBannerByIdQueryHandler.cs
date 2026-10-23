using Shop.Query.Content.Banners.Shared.DTOs;
using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Query.Shared;

namespace Shop.Query.Content.Banners.Show
{
    public sealed class GetBannerByIdQueryHandler : IQueryHandler<GetBannerByIdQuery, BannerDto?>
    {
        private readonly ShopContext _context;


        public GetBannerByIdQueryHandler(ShopContext context)
        {
            _context = context;
        }

        public async Task<BannerDto?> Handle(GetBannerByIdQuery request, CancellationToken cancellationToken)
        {
            QueryInput.Id(request.Id);
            cancellationToken.ThrowIfCancellationRequested();
            return await _context.Banners.Where(x => x.Id == request.Id)
                .Select(x => new BannerDto(x.Id, x.ImageName, x.Link, x.BannerPosition))
                .SingleOrDefaultAsync(cancellationToken);
        }
    }
}