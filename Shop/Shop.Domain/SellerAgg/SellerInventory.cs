using Common.Domain;
using Common.Domain.Exceptions;

namespace Shop.Domain.SellerAgg
{
    public class SellerInventory : BaseEntity
    {
        public long SellerId { get; private set; }
        public long ProductId { get; private set; }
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

        private int? _discountPercentage;

        public int? DiscountPercentage
        {
            get => _discountPercentage;
            private set
            {
                if (value < 1)
                {
                    throw new InvalidDomainException("درصد تخفیف کالا نامعتبر است");
                }

                _discountPercentage = value;
            }
        }

        public bool IsActive { get; private set; }

        public SellerInventory(long sellerId, long productId, int count, double price, int? discountPercentage)
        {
            SellerId = sellerId;
            ProductId = productId;
            Count = count;
            Price = price;
            IsActive = false;
        }

        public void Edit(int count, double price, int? discountPercentage)
        {
            Count = count;
            Price = price;
        }

        public void SetActive()
        {
            IsActive = true;
        }

        public void SetNotActive()
        {
            IsActive = false;
        }
    }
}