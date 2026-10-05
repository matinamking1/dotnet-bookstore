using Common.Domain;
using Common.Domain.Exceptions;
using Shop.Domain.OrderAgg.Enums;
using Shop.Domain.OrderAgg.ValueObject;

namespace Shop.Domain.OrderAgg
{
    public class Order : AggregateRoot
    {
        public long UserId { get; private set; }
        public OrderStatus Status { get; private set; }
        public long UserGeneralInformationId { get; private set; }
        private readonly List<OrderItem> _orderItems = new();
        public IReadOnlyCollection<OrderItem> OrderItems => _orderItems;
        public Discount? Discount { get; private set; }
        public ShippingMethod? ShippingMethod { get; private set; }

        public double TotalPrice
        {
            get
            {
                var price = _orderItems.Sum(x => x.TotalPrice);

                if (ShippingMethod != null)
                {
                    price += ShippingMethod.ShippingCost;
                }

                if (Discount != null)
                {
                    price -= Discount.DiscountAmount;
                }

                return price;
            }
        }

        public int ItemCount => _orderItems.Count;
        public DateTime? UpdatedAt { get; private set; }

        public Order(long userId)
        {
            UserId = userId;
            Status = OrderStatus.Pending;
        }

        public void AddItem(OrderItem orderItem)
        {
            if (_orderItems.Any(x => x.InventoryId == orderItem.InventoryId))
            {
                throw new InvalidDomainException("نمتوان یک محصول را دوبار اضافه کرد");
            }

            _orderItems.Add(orderItem);
        }

        public void RemoveItem(long orderItemId)
        {
            var orderItem = CheckItem(orderItemId);

            _orderItems.Remove(orderItem);
        }

        public void ChangeCountItem(long orderItemId, int count)
        {
            var orderItem = CheckItem(orderItemId);

            orderItem.ChangeCount(count);

            _orderItems.Remove(orderItem);
            _orderItems.Add(orderItem);
        }

        public void ChangeStatus(OrderStatus status)
        {
            Status = status;
            UpdatedAt = DateTime.Now;
        }

        public void Checkout(long UserGeneralInformationId)
        {
            UserGeneralInformationId = UserGeneralInformationId;
        }

        private OrderItem CheckItem(long orderItemId)
        {
            var orderItem = _orderItems.FirstOrDefault(x => x.Id == orderItemId);

            if (orderItem == null)
            {
                throw new NullOrEmptyDomainException("این آیتم وجود ندارد");
            }

            return orderItem;
        }
    }
}