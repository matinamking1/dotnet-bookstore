using Microsoft.EntityFrameworkCore;
using Shop.Domain.Sales.Orders;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Query.Orders.DTOs;
using Shop.Query.Orders.DTOs.Filter;

namespace Shop.Query.Orders
{
    internal static class OrderMapper
    {
        public static OrderDto? Map(this Order? order)
        {
            if (order == null)
            {
                return null;
            }

            return new OrderDto
            {
                Id = order.Id,
                UserId = order.UserId,
                OrderStatus = order.Status,
                Discount = order.Discount,
                OrderAddress = order.Address,
                ShippingMethod = order.ShippingMethod,
                OrderItems = order.OrderItems.MapItems(),
                CreatedAt = order.CreatedAt,
                UpdatedAt = order.UpdatedAt
            };
        }

        public static OrderFilterDto MapFilter(this Order order, ShopContext context)
        {
            var userFullName = context.Users
                .Where(x => x.Id == order.UserId)
                .Select(x => $"{x.Name} {x.Family}")
                .First();

            var cityId = order.Address?.CityId;
            var cityName = "";
            var stateName = "";

            if (cityId != null)
            {
                var city = context.Cities.FirstOrDefault(x => x.Id == cityId);
                var state = context.States.FirstOrDefault(x => city != null && x.Id == city.StateId);

                cityName = city?.Name ?? "";
                stateName = state?.Name ?? "";
            }

            return new OrderFilterDto
            {
                OrderStatus = order.Status,
                Id = order.Id,
                CreatedAt = order.CreatedAt,
                City = cityName,
                ShipingType = order.ShippingMethod?.ShipingType,
                State = stateName,
                TotalItemCount = order.ItemCount,
                TotalPrice = order.TotalPrice,
                UserFullName = userFullName,
                UserId = order.UserId
            };
        }

        public static OrderItemDto MapItem(this Order order)
        {
            return new OrderItemDto
            {
            };
        }

        public static List<OrderItemDto> MapItems(this IReadOnlyList<OrderItem> orderItems)
        {
            var orderItemsDto = new List<OrderItemDto>();

            foreach (var orderItem in orderItems)
            {
                orderItemsDto.Add(new OrderItemDto
                {
                    Id = orderItem.Id,
                    Count = orderItem.Count,
                    CreatedAt = orderItem.CreatedAt,
                    InventoryId = orderItem.ListingId,
                    OrderId = orderItem.OrderId,
                    Price = orderItem.Price,
                    ShopName = orderItem.Book.ShopName,
                    ProductOrderItem = new ProductOrderItemDto { Id = orderItem.Book.BookId, ProductTitle = orderItem.Book.Title, Slug = orderItem.Book.Slug, ImageName = orderItem.Book.ImageName }
                });
            }
            return orderItemsDto;
        }
    }
}