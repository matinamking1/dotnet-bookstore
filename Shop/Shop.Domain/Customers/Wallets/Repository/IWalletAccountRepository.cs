using Common.Domain.Repository;

namespace Shop.Domain.Customers.Wallets.Repository
{
    public interface IWalletAccountRepository : IBaseRepository<WalletAccount>
    {
        public Task<WalletAccount?> GetByUser(long userId, CancellationToken cancellationToken = default);
    }
}