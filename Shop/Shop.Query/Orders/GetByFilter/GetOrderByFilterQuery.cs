using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Query.Orders.DTOs.Filter;
using Shop.Domain.Sales.Orders;

namespace Shop.Query.Orders.GetByFilter
{
    public class GetOrderByFilterQuery : AbstractQueryFilter<OrderFilterResult, OrderFilterParam>
    {
        public GetOrderByFilterQuery(OrderFilterParam filterParams) : base(filterParams)
        {
        }
    }

    public class GetOrderByFilterQueryHandler : IQueryHandler<GetOrderByFilterQuery, OrderFilterResult>
    {
        private readonly ShopContext _shopContext;

        public GetOrderByFilterQueryHandler(ShopContext shopContext)
        {
            _shopContext = shopContext;
        }

        public async Task<OrderFilterResult> Handle(GetOrderByFilterQuery request, CancellationToken cancellationToken)
        {
            var result = _shopContext.Orders.AsQueryable();
            var @params = request.FilterParams;

            if (@params.UserId != null)
            {
                result = result.Where(x => x.UserId == @params.UserId);
            }

            if (@params.OrderStatus != null)
            {
                result = result.Where(x => x.Status == @params.OrderStatus);
            }

            if (@params.StartDate != null)
            {
                result = result.Where(x => x.CreatedAt.Date >= @params.StartDate.Value.Date);
            }

            if (@params.EndDate != null)
            {
                result = result.Where(x => x.CreatedAt.Date <= @params.EndDate.Value.Date);
            }

            var skip = (@params.PageId - 1) * @params.Take;

            var commentFilter = new OrderFilterResult
            {
                Data = await result
                    .OrderByDescending(x => x.CreatedAt).ThenByDescending(x => x.Id)
                    .Skip(skip)
                    .Take(@params.Take)
                    .Select(x => new OrderFilterDto
                    {
                        Id = x.Id,
                        CreatedAt = x.CreatedAt,
                        UserId = x.UserId,
                        UserFullName = _shopContext.Users.Where(u => u.Id == x.UserId)
                            .Select(u => (u.Name ?? "") + " " + (u.Family ?? "")).FirstOrDefault() ?? "",
                        OrderStatus = x.Status,
                        TotalItemCount = x.OrderItems.Sum(i => i.Count),
                        TotalPrice = x.OrderItems.Sum(i => i.Price * i.Count)
                            + (x.ShippingMethod == null ? 0 : x.ShippingMethod.ShippingCost)
                            - (x.Discount == null ? 0 : x.Discount.DiscountAmount),
                        ShipingType = x.ShippingMethod == null ? null : x.ShippingMethod.ShipingType,
                        City = _shopContext.Cities.Where(c => x.Address != null && c.Id == x.Address.CityId)
                            .Select(c => c.Name).FirstOrDefault(),
                        State = (from c in _shopContext.Cities
                                 join state in _shopContext.States on c.StateId equals state.Id
                                 where x.Address != null && c.Id == x.Address.CityId
                                 select state.Name).FirstOrDefault()
                    })
                    .ToListAsync(cancellationToken),
                FilterParams = @params
            };

            commentFilter.GeneratePaging(result, @params.Take, @params.PageId);

            return commentFilter;
        }
    }
}

