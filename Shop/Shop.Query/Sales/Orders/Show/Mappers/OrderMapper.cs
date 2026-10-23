using Shop.Query.Sales.Orders.Show.DTOs;
using Shop.Domain.Sales.Orders;

namespace Shop.Query.Sales.Orders.Show.Mappers
{
    internal static class OrderMapper
    {
        public static OrderDto? Map(Order? order, string userFullName)
        {
            if (order == null) return null;
            return new OrderDto
            {
                Id = order.Id,
                CreatedAt = order.CreatedAt,
                UpdatedAt = order.UpdatedAt,
                UserId = order.UserId,
                UserFullName = userFullName,
                OrderStatus = order.Status,
                PaymentStatus = order.PaymentStatus,
                TotalPrice = order.TotalPrice,
                Discount = order.Discount == null
                    ? null
                    : new DiscountDto(order.Discount.DiscountTitle, order.Discount.DiscountAmount),
                ShippingMethod = order.ShippingMethod == null
                    ? null
                    : new ShippingMethodDto(order.ShippingMethod.ShippingType, order.ShippingMethod.ShippingCost),
                OrderAddress = order.Address == null
                    ? null
                    : new OrderAddressDto(order.Address.CityId, order.Address.PostalCode,
                        order.Address.PostalAddress, order.Address.PhoneNumber, order.Address.Name,
                        order.Address.Family, order.Address.NationalCode),
                OrderItems = order.OrderItems.Select(item => new OrderItemDto
                {
                    Id = item.Id,
                    CreatedAt = item.CreatedAt,
                    OrderId = item.OrderId,
                    InventoryId = item.ListingId,
                    Price = item.Price,
                    Count = item.Count,
                    ShopName = item.Book.ShopName,
                    ProductOrderItem = new ProductOrderItemDto
                    {
                        Id = item.Book.BookId,
                        BookEditionId = item.Book.BookEditionId,
                        SellerId = item.Book.SellerId,
                        ProductTitle = item.Book.Title,
                        Slug = item.Book.Slug.Value,
                        ImageName = item.Book.ImageName,
                        Isbn = item.Book.Isbn,
                        Publisher = item.Book.Publisher,
                        Translator = item.Book.Translator,
                        Condition = item.Book.Condition,
                        ConditionDescription = item.Book.ConditionDescription
                    }
                }).ToList(),
                Shipments = order.Shipments.OrderBy(x => x.Id).Select(x =>
                    new OrderShipmentDto(x.Id, x.SellerId, x.ShippingCost, x.Status, x.TrackingCode)).ToList()
            };
        }
    }
}