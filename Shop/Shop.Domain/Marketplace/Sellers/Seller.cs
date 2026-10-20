using Common.Domain;
using Common.Domain.Exceptions;
using Shop.Domain.Marketplace.Sellers.Enums;
using Shop.Domain.Marketplace.Sellers.Services;

namespace Shop.Domain.Marketplace.Sellers
{
    public sealed class Seller : AggregateRoot
    {
        public long UserId { get; private set; }
        public string ShopName { get; private set; } = string.Empty;
        public string NationalCode { get; private set; } = string.Empty;
        public SellerStatus SellerStatus { get; private set; }
        public DateTime UpdatedAt { get; private set; }
        public long Version { get; private set; }

        private Seller()
        {
        }

        public Seller(string nationalCode, long userId, string shopName, ISellerDomainService service)
        {
            var validCode = DomainGuard.NationalCode(nationalCode);
            var validName = DomainGuard.Text(shopName, nameof(ShopName), 200);
            DomainGuard.Id(userId, nameof(UserId));
            NationalCode = validCode;
            ShopName = validName;
            UserId = userId;
            SellerStatus = SellerStatus.Now;
            if (!service.CheckSellerInfo(this))
                throw new InvalidDomainException("اطلاعات فروشنده نامعتبر یا تکراری است");
        }

        public void Edit(string nationalCode, string shopName, ISellerDomainService service)
        {
            var validCode = DomainGuard.NationalCode(nationalCode);
            var validName = DomainGuard.Text(shopName, nameof(ShopName), 200);
            if (NationalCode != validCode && service.NationalCodeIsExist(validCode))
                throw new InvalidDomainException("کد ملی متعلق به فروشنده دیگری است");
            NationalCode = validCode;
            ShopName = validName;
            UpdatedAt = DateTime.UtcNow;
            Version++;
        }

        public void ChangeStatus(SellerStatus status)
        {
            DomainGuard.EnumValue(status);
            SellerStatus = status;
            UpdatedAt = DateTime.UtcNow;
            Version++;
        }

        public void EnsureCanSell()
        {
            if (SellerStatus != SellerStatus.Accepted) throw new InvalidDomainException("فروشنده تأیید نشده است");
        }

        public void ParticipateInSale()
        {
            EnsureCanSell();
            Version++;
        }
    }
}