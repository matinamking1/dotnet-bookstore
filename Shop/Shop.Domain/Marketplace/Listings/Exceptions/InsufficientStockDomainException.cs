using Common.Domain.Exceptions;

namespace Shop.Domain.Marketplace.Listings.Exceptions
{
    public sealed class InsufficientStockDomainException : InvalidDomainException
    {
        public InsufficientStockDomainException(string message) : base(message)
        {
        }
    }
}