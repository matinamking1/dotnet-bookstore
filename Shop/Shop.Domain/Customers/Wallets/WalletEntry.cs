using Shop.Domain.Customers.Wallets.Enums;

namespace Shop.Domain.Customers.Wallets
{
    public sealed class WalletEntry
    {
        public long WalletAccountId { get; private set; }
        public Guid TransactionId { get; private set; }
        public decimal Price { get; private set; }
        public string Description { get; private set; } = string.Empty;
        public WalletType WalletType { get; private set; }
        public bool IsFinally { get; private set; }
        public DateTime? FinallyDate { get; private set; }
        public string? Reference { get; private set; }

        private WalletEntry()
        {
        }

        internal WalletEntry(long walletAccountId, decimal price, string description, WalletType type)
        {
            WalletAccountId = walletAccountId;
            TransactionId = Guid.NewGuid();
            Price = DomainGuard.Amount(price, nameof(Price));
            Description = DomainGuard.Text(description, nameof(Description), 500);
            WalletType = type;
        }

        internal void Confirm(string reference, DateTime now)
        {
            Reference = reference;
            FinallyDate = now;
            IsFinally = true;
        }
    }
}