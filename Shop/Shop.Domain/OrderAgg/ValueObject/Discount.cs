namespace Shop.Domain.OrderAgg.ValueObject
{
    public record Discount
    {
        public string DiscountTitle { get; private set; }
        public double DiscountAmount { get; private set; }

        public Discount(string discountTitle, double discountAmount)
        {
            DiscountTitle = discountTitle;
            DiscountAmount = discountAmount;
        }
    }
}