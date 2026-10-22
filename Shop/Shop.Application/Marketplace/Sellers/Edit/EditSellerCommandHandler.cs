using Common.Application;
using Shop.Domain.Marketplace.Sellers.Repository;
using Shop.Domain.Marketplace.Sellers.Services;

namespace Shop.Application.Marketplace.Sellers.Edit
{
    public class EditSellerCommandHandler : IBaseCommandHandler<EditSellerCommand>
    {
        private readonly ISellerRepository _sellerRepository;
        private readonly ISellerDomainService _sellerDomainService;

        public EditSellerCommandHandler(ISellerRepository sellerRepository, ISellerDomainService sellerDomainService)
        {
            _sellerRepository = sellerRepository;
            _sellerDomainService = sellerDomainService;
        }

        public async Task<OperationResult> Handle(EditSellerCommand request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var seller = await _sellerRepository.GetTracking(request.SellerId, cancellationToken);

            cancellationToken.ThrowIfCancellationRequested();
            if (seller == null || seller.UserId != request.UserId)
            {
                return OperationResult.NotFound();
            }

            if (seller.SellerStatus != request.SellerStatus)
                return OperationResult.Error("تغییر وضعیت فروشنده فقط از مسیر مدیریتی مجاز است");
            seller.Edit(request.NationalCode, request.ShopName, _sellerDomainService);

            cancellationToken.ThrowIfCancellationRequested();

            await _sellerRepository.Save(cancellationToken);

            return OperationResult.Success();
        }
    }
}