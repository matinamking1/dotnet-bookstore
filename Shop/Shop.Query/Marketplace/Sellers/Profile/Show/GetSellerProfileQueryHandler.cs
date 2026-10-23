using Shop.Query.Marketplace.Sellers.Profile.Show.DTOs;
using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Query.Security;

namespace Shop.Query.Marketplace.Sellers.Profile.Show
{
    public sealed class GetSellerProfileQueryHandler : IQueryHandler<GetSellerProfileQuery, SellerProfileDto?>
    {
        private readonly ShopContext _context;
        private readonly QueryAccess _access;

        public GetSellerProfileQueryHandler(ShopContext context, QueryAccess access)
        {
            _context = context;
            _access = access;
        }

        public async Task<SellerProfileDto?> Handle(GetSellerProfileQuery request, CancellationToken cancellationToken)
        {
            _access.RequireSeller(request.SellerId);
            cancellationToken.ThrowIfCancellationRequested();
            return await _context.Sellers.Where(x => x.Id == request.SellerId)
                .Select(x => new SellerProfileDto(x.Id, x.UserId, x.NationalCode, x.ShopName, x.SellerStatus))
                .SingleOrDefaultAsync(cancellationToken);
        }
    }
}