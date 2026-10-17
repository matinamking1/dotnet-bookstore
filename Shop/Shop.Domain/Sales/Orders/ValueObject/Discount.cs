using Common.Domain;

namespace Shop.Domain.Sales.Orders.ValueObject
{
    public sealed record Discount
    {
        public string DiscountTitle { get; private set; }
        public decimal DiscountAmount { get; private set; }
        public Discount(string discountTitle, decimal discountAmount)
        {
            DiscountTitle = DomainGuard.Text(discountTitle, nameof(DiscountTitle), 100);
            DiscountAmount = DomainGuard.Amount(discountAmount, nameof(DiscountAmount));
        }
    }
}
