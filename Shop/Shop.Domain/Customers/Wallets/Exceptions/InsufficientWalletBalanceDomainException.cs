using Common.Domain.Exceptions;

namespace Shop.Domain.Customers.Wallets.Exceptions
{
    public sealed class InsufficientWalletBalanceDomainException : InvalidDomainException
    {
        public InsufficientWalletBalanceDomainException(string message) : base(message)
        {
        }
    }
}