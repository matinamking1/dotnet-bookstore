using Microsoft.EntityFrameworkCore;
using Shop.Domain.Customers.Wallets;
using Shop.Infrastructure._Utilities;

namespace Shop.Infrastructure.Persistent.Ef.Customers
{
    internal class WalletRepository : BaseRepository<WalletAccount>, IWalletAccountRepository
    {
        public WalletRepository(ShopContext context) : base(context) { }
        public Task<WalletAccount?> GetByUser(long userId) =>
            Context.WalletAccounts.AsTracking().FirstOrDefaultAsync(x => x.UserId == userId);
    }
}
