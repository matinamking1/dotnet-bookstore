using Common.Domain;
using Common.Domain.Exceptions;

namespace Shop.Domain.OrderAgg
{
    public class OrderItem : BaseEntity
    {
        public long OrderId { get; internal set; }
        public long InventoryId { get; private set; }
        private double _price;

        public double Price
        {
            get => _price;
            private set
            {
                if (value < 1)
                {
                    throw new InvalidDomainException("مبلغ کالا نامعتبر است");
                }

                _price = value;
            }
        }

        private int _count;

        public int Count
        {
            get => _count;
            private set
            {
                if (value < 1)
                {
                    throw new InvalidDomainException("تعداد کالا نامعتبر است");
                }

                _count = value;
            }
        }

        public double TotalPrice => Count * Price;

        public OrderItem(long orderId, long inventoryId, double price, int count)
        {
            OrderId = orderId;
            InventoryId = inventoryId;
            Price = price;
            Count = count;
        }

        public void ChangeCount(int newCount)
        {
            Count = newCount;
        }

        public void IncreaseCount(int newCount)
        {
            Count += newCount;
        }

        public void DecreaseCount(int newCount)
        {
            Count -= newCount;
        }

        public void SetPrice(double price)
        {
            Price = price;
        }
    }
}