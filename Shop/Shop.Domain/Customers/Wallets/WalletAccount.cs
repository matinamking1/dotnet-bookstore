using Shop.Domain.Customers.Wallets.Exceptions;
using Common.Domain;
using Common.Domain.Exceptions;
using Common.Domain.Repository;
using Shop.Domain.Customers.Users.Enums;

namespace Shop.Domain.Customers.Wallets
{
    public sealed class WalletAccount : AggregateRoot
    {
        public const decimal MinimumDeposit = 10000m; // Preserve the existing 1,000-toman minimum, expressed in IRR.
        public long UserId { get; private set; }
        public decimal Balance { get; private set; }
        public long Version { get; private set; }
        private readonly List<WalletEntry> _entries = new();
        public IReadOnlyList<WalletEntry> Entries => _entries.AsReadOnly();
        private WalletAccount() { }
        public WalletAccount(long userId) => UserId = DomainGuard.Id(userId, nameof(UserId));

        public Guid RequestDeposit(decimal amount, string description)
        {
            if (amount < MinimumDeposit) throw new InvalidDomainException("حداقل شارژ هزار تومان، معادل ده هزار ریال است");
            var entry = new WalletEntry(Id, amount, description, WalletType.Deposit);
            _entries.Add(entry);
            Version++;
            return entry.TransactionId;
        }

        // Called only after server-side verification of a payment, never from an IsFinally client flag.
        public void ConfirmDeposit(Guid transactionId, string reference, DateTime now)
        {
            reference = DomainGuard.Text(reference, nameof(reference), 150);
            var entry = _entries.FirstOrDefault(x => x.TransactionId == transactionId)
                ?? throw new WalletTransactionNotFoundDomainException("تراکنش وجود ندارد");
            if (entry.WalletType != WalletType.Deposit) throw new InvalidDomainException("نوع تراکنش نامعتبر است");
            if (entry.IsFinally)
            {
                if (entry.Reference == reference) return;
                throw new WalletReferenceConflictDomainException("تراکنش با مرجع دیگری نهایی شده است");
            }
            if (_entries.Any(x => x.Reference == reference)) throw new WalletReferenceConflictDomainException("مرجع پرداخت تکراری است");
            var balance = DomainGuard.Amount(Balance + entry.Price, nameof(Balance), true);
            entry.Confirm(reference, now);
            Balance = balance;
            Version++;
        }

        public void Withdraw(decimal amount, string reference, string description, DateTime now)
        {
            DomainGuard.Amount(amount, nameof(amount));
            reference = DomainGuard.Text(reference, nameof(reference), 150);
            var existing = _entries.FirstOrDefault(x => x.Reference == reference);
            if (existing != null)
            {
                if (existing.WalletType == WalletType.Withdrawal && existing.Price == amount) return;
                throw new WalletReferenceConflictDomainException("مرجع تراکنش تکراری است");
            }
            if (amount > Balance) throw new InsufficientWalletBalanceDomainException("اعتبار کافی نیست");
            var entry = new WalletEntry(Id, amount, description, WalletType.Withdrawal);
            entry.Confirm(reference, now);
            _entries.Add(entry);
            Balance -= amount;
            Version++;
        }
    }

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
        private WalletEntry() { }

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

    public interface IWalletAccountRepository : IBaseRepository<WalletAccount>
    {
        Task<WalletAccount?> GetByUser(long userId, CancellationToken cancellationToken = default);
    }
}
