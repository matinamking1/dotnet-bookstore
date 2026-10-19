using Common.Domain.Exceptions;

namespace Shop.Domain.Customers.Wallets.Exceptions
{
    public sealed class WalletTransactionNotFoundDomainException : InvalidDomainException
    {
        public WalletTransactionNotFoundDomainException(string message) : base(message)
        {
        }
    }
}