using Common.Domain.Exceptions;

namespace Shop.Domain.Marketplace.Listings.Exceptions
{
    public sealed class ReservationNotFoundDomainException : InvalidDomainException
    {
        public ReservationNotFoundDomainException(string message) : base(message)
        {
        }
    }
}