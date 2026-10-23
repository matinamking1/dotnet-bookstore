using Shop.Infrastructure.Persistence;
using System.Data;
using System.Data.Common;
using Shop.Infrastructure.Persistent.Dapper;
using Shop.Domain.Customers.Wallets.Enums;

namespace Shop.Query.Customers.Wallets.Show.DTOs
{
    public sealed class WalletEntryDto
    {
        public Guid TransactionId { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; } = string.Empty;
        public WalletType WalletType { get; set; }
        public bool IsFinally { get; set; }
        public DateTime? FinallyDate { get; set; }
        public string? Reference { get; set; }
    }
}
