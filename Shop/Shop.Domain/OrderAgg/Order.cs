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
        public IReadOnlyList<OrderItem> OrderItems => _orderItems;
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
            ChangeOrderGuard();

            var oldOrderItem = _orderItems.FirstOrDefault(x => x.InventoryId == orderItem.InventoryId);

            if (oldOrderItem != null)
            {
                oldOrderItem.ChangeCount(oldOrderItem.Count + orderItem.Count);
                return;
            }

            _orderItems.Add(orderItem);
        }

        public void RemoveItem(long orderItemId)
        {
            ChangeOrderGuard();

            var orderItem = CheckItem(orderItemId);

            _orderItems.Remove(orderItem);
        }

        public void ChangeCountItem(long orderItemId, int count)
        {
            ChangeOrderGuard();

            var orderItem = CheckItem(orderItemId);

            orderItem.ChangeCount(count);
        }

        public void DecreaseCountItem(long orderItemId, int count)
        {
            ChangeOrderGuard();

            var orderItem = CheckItem(orderItemId);

            orderItem.DecreaseCount(count);
        }

        public void IncreaseCountItem(long orderItemId, int count)
        {
            ChangeOrderGuard();

            var orderItem = CheckItem(orderItemId);

            orderItem.IncreaseCount(count);
        }

        public void ChangeStatus(OrderStatus status)
        {
            Status = status;
            UpdatedAt = DateTime.Now;
        }

        public void Checkout(long UserGeneralInformationId)
        {
            ChangeOrderGuard();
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

        private void ChangeOrderGuard()
        {
            if (Status == OrderStatus.Pending)
            {
                throw new InvalidDomainException();
            }
        }
    }
}