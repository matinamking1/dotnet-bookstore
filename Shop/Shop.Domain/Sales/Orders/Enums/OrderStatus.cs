namespace Shop.Domain.Sales.Orders.Enums
{
    public enum OrderStatus
    {
        Pending = 0,
        Finally = 1,
        Shipping = 2,
        Rejected = 3,
        AwaitingPayment = 4,
        Delivered = 5
    }
}
