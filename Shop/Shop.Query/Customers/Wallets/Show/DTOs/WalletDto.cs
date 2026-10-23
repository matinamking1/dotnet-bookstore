using Shop.Infrastructure.Persistence;
using System.Data;
using System.Data.Common;
using Shop.Infrastructure.Persistent.Dapper;
using Shop.Domain.Customers.Wallets.Enums;

namespace Shop.Query.Customers.Wallets.Show.DTOs
{
    public sealed class WalletDto
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public decimal Balance { get; set; }
        public string Currency => "IRR";
        public int TotalCount { get; set; }
        public IReadOnlyList<WalletEntryDto> Entries { get; set; } = Array.Empty<WalletEntryDto>();
    }
}
