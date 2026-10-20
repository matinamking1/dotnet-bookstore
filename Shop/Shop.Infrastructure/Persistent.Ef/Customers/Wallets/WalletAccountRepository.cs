using Microsoft.EntityFrameworkCore;
using Shop.Domain.Customers.Wallets;
using Shop.Domain.Customers.Wallets.Repository;
using Shop.Infrastructure.Persistent.Ef.Shared;

namespace Shop.Infrastructure.Persistent.Ef.Customers.Wallets
{
    internal class WalletAccountRepository : BaseRepository<WalletAccount>, IWalletAccountRepository
    {
        public WalletAccountRepository(ShopContext context) : base(context) { }
        public Task<WalletAccount?> GetByUser(long userId, CancellationToken cancellationToken = default) =>
            Context.WalletAccounts.AsTracking().FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);
    }
}
