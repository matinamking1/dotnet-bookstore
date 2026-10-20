using Common.Domain.Exceptions;

namespace Shop.Domain.Sales.Orders.Exceptions
{
    public sealed class PaidOrderCancellationDomainException : InvalidDomainException
    {
        public PaidOrderCancellationDomainException(string message) : base(message)
        {
        }
    }
}