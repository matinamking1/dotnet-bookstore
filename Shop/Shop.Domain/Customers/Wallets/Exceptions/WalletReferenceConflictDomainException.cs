using Common.Domain.Exceptions;

namespace Shop.Domain.Customers.Wallets.Exceptions
{
    public sealed class WalletReferenceConflictDomainException : InvalidDomainException
    {
        public WalletReferenceConflictDomainException(string message) : base(message)
        {
        }
    }
}