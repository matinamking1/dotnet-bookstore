using Common.Domain;
using Shop.Domain.UserAgg.Enums;

namespace Shop.Domain.UserAgg
{
    public class Wallet : BaseEntity
    {
        public long UserId { get; internal set; }
        public double Price { get; private set; }
        public string Description { get; private set; }
        public bool IsFinally { get; private set; }
        public DateTime? FinallyDate { get; private set; }
        public WalletType WalletType { get; private set; }

        public Wallet(int price, string description, bool isFinally, DateTime? finallyDate, WalletType walletType)
        {
            Price = price;
            Description = description;
            IsFinally = isFinally;
            FinallyDate = finallyDate;
            WalletType = walletType;
        }

        public void Finally(string refCode)
        {
            IsFinally = true;
            FinallyDate = DateTime.Now;
            Description += $"کد پیگیری : {refCode}";
        }

        public void Finally()
        {
            IsFinally = true;
            FinallyDate = DateTime.Now;
        }
    }
}