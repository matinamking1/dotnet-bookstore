using Common.Domain.Exceptions;

namespace Shop.Domain.Marketplace.Listings.Exceptions
{
    public sealed class ReservationExpiredDomainException : InvalidDomainException
    {
        public ReservationExpiredDomainException(string message) : base(message)
        {
        }
    }
}