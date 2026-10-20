using Common.Domain.Exceptions;

namespace Shop.Domain.Sales.Orders.Exceptions
{
    public sealed class OrderNotPayableDomainException : InvalidDomainException
    {
        public OrderNotPayableDomainException(string message) : base(message)
        {
        }
    }
}