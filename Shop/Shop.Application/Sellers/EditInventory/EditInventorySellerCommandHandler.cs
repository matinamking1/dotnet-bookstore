using Common.Application;
using Shop.Domain.SellerAgg.Repository;

namespace Shop.Application.Sellers.EditInventory
{
    public class EditInventorySellerCommandHandler : IBaseCommandHandler<EditInventorySellerCommand>
    {
        private readonly ISellerRepository _sellerRepository;

        public EditInventorySellerCommandHandler(ISellerRepository sellerRepository)
        {
            _sellerRepository = sellerRepository;
        }

        public async Task<OperationResult> Handle(EditInventorySellerCommand request,
            CancellationToken cancellationToken)
        {
            var seller = await _sellerRepository.GetTracking(request.SellerId);

            if (seller == null)
            {
                return OperationResult.NotFound();
            }

            seller.EditInventory(request.InventoryId, request.Count, request.Price, request.DiscountPercentage);

            await _sellerRepository.Save();

            return OperationResult.Success();
        }
    }
}