using Common.Domain.Exceptions;

namespace Shop.Domain.Marketplace.Listings.Exceptions
{
    public sealed class ListingReservedDomainException : InvalidDomainException
    {
        public ListingReservedDomainException(string message) : base(message)
        {
        }
    }
}