using Shop.Domain.Sales.Orders.Exceptions;
using Common.Domain;
using Common.Domain.Exceptions;
using Shop.Domain.Sales.Orders.Enums;
using Shop.Domain.Sales.Orders.ValueObject;

namespace Shop.Domain.Sales.Orders
{
    public sealed class Order : AggregateRoot
    {
        public long UserId { get; private set; }
        public OrderStatus Status { get; private set; }
        public PaymentStatus PaymentStatus { get; private set; }
        public OrderAddress? Address { get; private set; }
        private readonly List<OrderItem> _orderItems = new();
        private readonly List<OrderShipment> _shipments = new();
        public IReadOnlyList<OrderItem> OrderItems => _orderItems.AsReadOnly();
        public IReadOnlyList<OrderShipment> Shipments => _shipments.AsReadOnly();
        public Discount? Discount { get; private set; }
        public ShippingMethod? ShippingMethod { get; private set; }
        public string? PaymentReference { get; private set; }
        public DateTime? ReservationExpiresAt { get; private set; }
        public long Version { get; private set; }
        public decimal Subtotal => _orderItems.Sum(x => x.TotalPrice);
        public decimal TotalPrice => Subtotal + (ShippingMethod?.ShippingCost ?? 0) - (Discount?.DiscountAmount ?? 0);
        public int ItemCount => _orderItems.Sum(x => x.Count);
        public DateTime? UpdatedAt { get; private set; }

        private Order()
        {
        }

        public Order(long userId)
        {
            UserId = DomainGuard.Id(userId, nameof(UserId));
            Status = OrderStatus.Pending;
        }

        public void AddItem(long listingId, decimal price, int count, PurchasedBook book)
        {
            ChangeOrderGuard();
            DomainGuard.Required(book, nameof(book));
            DomainGuard.Amount(price, nameof(price));
            DomainGuard.Positive(count, nameof(count));
            EnsureItemCount((long)ItemCount + count);
            DomainGuard.Amount(Subtotal + price * count, "جمع سفارش");
            var old = _orderItems.FirstOrDefault(x => x.ListingId == listingId);
            if (old != null)
            {
                if (old.Price != price || old.Book != book)
                    throw new InvalidDomainException("عرضه تغییر کرده است؛ آیتم را حذف و دوباره اضافه کنید");
                var total = (long)old.Count + count;
                if (total > int.MaxValue) throw new InvalidDomainException("تعداد بیش از حد مجاز است");
                DomainGuard.Amount(price * total, "جمع آیتم");
                old.ChangeCount((int)total);
            }
            else
            {
                DomainGuard.Amount(price * count, "جمع آیتم");
                _orderItems.Add(new OrderItem(Id, listingId, price, count, book));
            }

            Touch();
        }

        public void RemoveItem(long orderItemId)
        {
            ChangeOrderGuard();
            var item = CheckItem(orderItemId);
            if (Discount?.DiscountAmount > Subtotal - item.TotalPrice)
                throw new InvalidDomainException("ابتدا تخفیف سفارش را حذف کنید");
            _orderItems.Remove(item);
            Touch();
        }

        public void ChangeCountItem(long orderItemId, int count)
        {
            ChangeOrderGuard();
            var item = CheckItem(orderItemId);
            DomainGuard.Positive(count, nameof(count));
            EnsureItemCount((long)ItemCount - item.Count + count);
            DomainGuard.Amount(item.Price * count, "جمع آیتم");
            DomainGuard.Amount(Subtotal - item.TotalPrice + item.Price * count, "جمع سفارش");
            if (Discount?.DiscountAmount > Subtotal - item.TotalPrice + item.Price * count)
                throw new InvalidDomainException("تخفیف بیشتر از مبلغ کالاها است");
            item.ChangeCount(count);
            Touch();
        }

        public void IncreaseCountItem(long id, int count)
        {
            DomainGuard.Positive(count, nameof(count));
            var total = (long)CheckItem(id).Count + count;
            if (total > int.MaxValue) throw new InvalidDomainException("تعداد بیش از حد مجاز است");
            ChangeCountItem(id, (int)total);
        }

        public void DecreaseCountItem(long id, int count)
        {
            DomainGuard.Positive(count, nameof(count));
            ChangeCountItem(id, CheckItem(id).Count - count);
        }

        public void ApplyDiscount(Discount? discount)
        {
            ChangeOrderGuard();
            if (discount?.DiscountAmount > Subtotal) throw new InvalidDomainException("تخفیف بیشتر از جمع کالاها است");
            Discount = discount;
            Touch();
        }

        public void Checkout(OrderAddress address, ShippingMethod perSellerShipping, DateTime now, DateTime expiresAt)
        {
            ChangeOrderGuard();
            if (_orderItems.Count == 0) throw new InvalidDomainException("سبد خالی است");
            if (expiresAt <= now) throw new InvalidDomainException("زمان رزرو نامعتبر است");
            DomainGuard.Required(address, nameof(address));
            DomainGuard.Required(perSellerShipping, nameof(perSellerShipping));
            var sellerIds = _orderItems.Select(x => x.Book.SellerId).Distinct().ToArray();
            var shippingTotal =
                DomainGuard.Amount(perSellerShipping.ShippingCost * sellerIds.Length, "هزینه ارسال", true);
            DomainGuard.Amount(Subtotal + shippingTotal - (Discount?.DiscountAmount ?? 0), "مبلغ سفارش");
            Address = address.Copy();
            ShippingMethod = new ShippingMethod(perSellerShipping.ShippingType, shippingTotal);
            _shipments.AddRange(sellerIds.Select(id => new OrderShipment(Id, id, perSellerShipping.ShippingCost)));
            ReservationExpiresAt = expiresAt;
            Status = OrderStatus.AwaitingPayment;
            PaymentStatus = PaymentStatus.Pending;
            Touch();
        }

        public bool HasPayment(string reference, decimal amount) =>
            PaymentStatus == PaymentStatus.Paid && PaymentReference == reference && TotalPrice == amount;

        public void ConfirmPayment(string reference, decimal amount, DateTime now)
        {
            reference = DomainGuard.Text(reference, nameof(reference), 150);
            if (HasPayment(reference, amount)) return;
            if (Status != OrderStatus.AwaitingPayment || ReservationExpiresAt <= now || ReservationExpiresAt == null)
                throw new OrderNotPayableDomainException("سفارش قابل پرداخت نیست یا رزرو منقضی شده است");
            if (TotalPrice != amount) throw new PaymentAmountMismatchDomainException("مبلغ پرداخت با سفارش یکسان نیست");
            PaymentReference = reference;
            PaymentStatus = PaymentStatus.Paid;
            Status = OrderStatus.Finally;
            Touch();
        }

        public void Cancel()
        {
            if (Status == OrderStatus.Rejected) return;
            if (Status != OrderStatus.Pending && Status != OrderStatus.AwaitingPayment)
                throw new PaidOrderCancellationDomainException("لغو سفارش پرداخت‌شده نیازمند فرایند بازپرداخت است");
            Status = OrderStatus.Rejected;
            PaymentStatus = PaymentStatus.NotStarted;
            Touch();
        }

        public void Ship(long sellerId, string trackingCode)
        {
            if (PaymentStatus != PaymentStatus.Paid ||
                (Status != OrderStatus.Finally && Status != OrderStatus.Shipping))
                throw new InvalidDomainException("سفارش پرداخت نشده یا قابل ارسال نیست");
            Shipment(sellerId).Ship(trackingCode);
            Status = OrderStatus.Shipping;
            Touch();
        }

        public void Deliver(long sellerId)
        {
            if (Status != OrderStatus.Shipping) throw new InvalidDomainException("سفارش ارسال نشده است");
            Shipment(sellerId).Deliver();
            if (_shipments.All(x => x.Status == ShipmentStatus.Delivered)) Status = OrderStatus.Delivered;
            Touch();
        }

        private OrderShipment Shipment(long sellerId) => _shipments.FirstOrDefault(x => x.SellerId == sellerId)
                                                         ?? throw new InvalidDomainException(
                                                             "مرسوله فروشنده وجود ندارد");

        private OrderItem CheckItem(long id) => _orderItems.FirstOrDefault(x => x.Id == id)
                                                ?? throw new NullOrEmptyDomainException("آیتم سفارش وجود ندارد");

        private void ChangeOrderGuard()
        {
            if (Status != OrderStatus.Pending) throw new OrderNotEditableDomainException("فقط سبد باز قابل تغییر است");
        }

        private static void EnsureItemCount(long count)
        {
            if (count > int.MaxValue) throw new InvalidDomainException("مجموع تعداد اقلام بیش از حد مجاز است");
        }

        private void Touch()
        {
            Version++;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}