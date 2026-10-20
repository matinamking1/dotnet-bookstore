using Shop.Domain.Customers.Wallets;

namespace Test.Domain.Domain.Customers.Wallets.Builder
{
    internal sealed class WalletAccountBuilder
    {
        private long _userId = 1;

        public WalletAccountBuilder SetUserId(long userId)
        {
            _userId = userId;
            return this;
        }

        public WalletAccount Build()
        {
            return new WalletAccount(_userId);
        }
    }
}