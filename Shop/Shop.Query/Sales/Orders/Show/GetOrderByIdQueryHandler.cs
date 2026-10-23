using Shop.Query.Sales.Orders.Show.DTOs;
using Shop.Query.Sales.Orders.Show.Mappers;
using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Query.Security;
using Shop.Query.Shared;

namespace Shop.Query.Sales.Orders.Show
{
    public sealed class GetOrderByIdQueryHandler : IQueryHandler<GetOrderByIdQuery, OrderDto?>
    {
        private readonly ShopContext _context;
        private readonly QueryAccess _access;

        public GetOrderByIdQueryHandler(ShopContext context, QueryAccess access)
        {
            _context = context;
            _access = access;
        }

        public async Task<OrderDto?> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
        {
            QueryInput.Id(request.OrderId);
            _access.RequireUser(request.UserId, Shop.Domain.Identity.Roles.Enums.Permission.ManageOrders);
            cancellationToken.ThrowIfCancellationRequested();
            var order = await _context.Orders.AsNoTracking().AsSplitQuery()
                .SingleOrDefaultAsync(x => x.Id == request.OrderId && x.UserId == request.UserId, cancellationToken);
            if (order == null) return null;
            var name = await _context.Users.Where(x => x.Id == request.UserId)
                .Select(x => (x.Name ?? "") + " " + (x.Family ?? "")).SingleAsync(cancellationToken);
            return OrderMapper.Map(order, name.Trim());
        }
    }
}