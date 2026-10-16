using Common.Application;
using Shop.Domain.Marketplace.Sellers.Repository;
using Shop.Domain.Marketplace.Sellers.Services;

namespace Shop.Application.Sellers.Edit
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
            var seller = await _sellerRepository.GetTracking(request.SellerId);

            if (seller == null)
            {
                return OperationResult.NotFound();
            }

            seller.Edit(request.NationalCode, request.ShopName, _sellerDomainService);
            seller.ChangeStatus(request.SellerStatus);

            await _sellerRepository.Save();

            return OperationResult.Success();
        }
    }
}