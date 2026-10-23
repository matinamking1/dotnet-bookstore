using Shop.Query.Customers.Wallets.Show.DTOs;
using Common.Query;

namespace Shop.Query.Customers.Wallets.Show
{
    public sealed record GetWalletQuery(long UserId, int Page = 1, int Take = 20) : IQuery<WalletDto?>;
}