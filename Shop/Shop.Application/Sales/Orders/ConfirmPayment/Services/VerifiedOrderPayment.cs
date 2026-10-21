namespace Shop.Application.Sales.Orders.ConfirmPayment.Services
{
    public record VerifiedOrderPayment
    {
        public long OrderId { get; private set; }
        public string Reference { get; private set; }
        public decimal Amount { get; private set; }
        public string Currency { get; private set; }

        public VerifiedOrderPayment(long orderId, string reference, decimal amount, string currency)
        {
            OrderId = orderId;
            Reference = reference;
            Amount = amount;
            Currency = currency;
        }
    }
}