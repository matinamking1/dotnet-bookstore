using Common.Domain.Exceptions;

namespace Shop.Domain.Sales.Orders.Exceptions
{
    public sealed class OrderNotEditableDomainException : InvalidDomainException
    {
        public OrderNotEditableDomainException(string message) : base(message)
        {
        }
    }
}