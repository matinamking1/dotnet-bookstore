using Common.Domain;
using Common.Domain.Exceptions;
using Shop.Domain.SellerAgg.Enums;
using Shop.Domain.SellerAgg.Services;

namespace Shop.Domain.SellerAgg
{
    public class Seller : AggregateRoot
    {
        public long UserId { get; private set; }
        private string _shopName;

        public string ShopName
        {
            get => _shopName;
            private set
            {
                NullOrEmptyDomainException.CheckString(value, nameof(ShopName));
                _shopName = value;
            }
        }

        private string _nationalCode;

        public string NationalCode
        {
            get => _nationalCode;
            private set
            {
                if (!NationalCode.IsValidNationalCode())
                {
                    throw new InvalidDomainException("کد ملی نامعتبر است");
                }

                _nationalCode = value;
            }
        }

        public SellerStatus SellerStatus { get; private set; }
        private readonly List<SellerInventory> _sellerInventory = new();
        public IReadOnlyList<SellerInventory> SellerInventories => _sellerInventory;
        public DateTime UpdatedAt { get; private set; }

        private Seller()
        {
        }

        public Seller(string nationalCode, long userId, string shopName, ISellerDomainService sellerDomainService)
        {
            NationalCode = nationalCode;
            UserId = userId;
            ShopName = shopName;
            SellerStatus = SellerStatus.Now;

            if (sellerDomainService.CheckSellerInfo(this) == false)
            {
                throw new InvalidDomainException("اطلاعات نامعتبر است");
            }
        }

        public void Edit(string nationalCode, string shopName, ISellerDomainService sellerDomainService)
        {
            if (nationalCode != NationalCode)
            {
                if (sellerDomainService.NationalCodeIsExist(nationalCode))
                {
                    throw new InvalidDomainException("کد ملی متعلق به شخص دیگریست");
                }
            }

            NationalCode = nationalCode;
            ShopName = shopName;
        }

        public void ChangeStatus(SellerStatus sellerStatus)
        {
            SellerStatus = sellerStatus;
            UpdatedAt = DateTime.Now;
        }

        public void AddInventory(SellerInventory sellerInventory)
        {
            if (_sellerInventory.Any(x => x.ProductId == sellerInventory.ProductId))
            {
                throw new InvalidDomainException("همچین کالایی قبلا اضافه شده است");
            }

            _sellerInventory.Add(sellerInventory);
        }

        public void EditInventory(long sellerInventoryId, int count, double price, int? discountPercentage)
        {
            var sellerInventory = _sellerInventory.FirstOrDefault(x => x.Id == sellerInventoryId);

            if (sellerInventory == null)
            {
                throw new InvalidDomainException("محصول یافت نشد");
            }

            sellerInventory.Edit(count, price, discountPercentage);
        }

        public void RemoveInventory(long sellerInventoryId)
        {
            var sellerInventory = CheckInventory(sellerInventoryId);

            _sellerInventory.Remove(sellerInventory);
        }

        private SellerInventory CheckInventory(long sellerInventoryId)
        {
            var sellerInventory = SellerInventories.FirstOrDefault(x => x.Id == sellerInventoryId);

            if (sellerInventory == null)
            {
                throw new NullOrEmptyDomainException("این محصول وجود ندارد");
            }

            return sellerInventory;
        }
    }
}