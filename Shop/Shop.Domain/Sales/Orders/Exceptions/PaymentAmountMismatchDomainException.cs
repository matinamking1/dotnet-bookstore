using Common.Domain.Exceptions;

namespace Shop.Domain.Sales.Orders.Exceptions
{
    public sealed class PaymentAmountMismatchDomainException : InvalidDomainException
    {
        public PaymentAmountMismatchDomainException(string message) : base(message)
        {
        }
    }
}