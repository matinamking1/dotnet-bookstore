using Common.Application;
using Shop.Domain.SellerAgg;
using Shop.Domain.SellerAgg.Repository;

namespace Shop.Application.Sellers.AddInventory
{
    public class AddInventorySellerCommandHandler : IBaseCommandHandler<AddInventorySellerCommand>
    {
        private readonly ISellerRepository _sellerRepository;

        public AddInventorySellerCommandHandler(ISellerRepository sellerRepository)
        {
            _sellerRepository = sellerRepository;
        }

        public async Task<OperationResult> Handle(AddInventorySellerCommand request,
            CancellationToken cancellationToken)
        {
            var seller = await _sellerRepository.GetTracking(request.SellerId);

            if (seller == null)
            {
                return OperationResult.NotFound();
            }

            var sellerInventory = new SellerInventory(request.SellerId, request.ProductId, request.Count, request.Price,
                request.DiscountPercentage);

            seller.AddInventory(sellerInventory);

            await _sellerRepository.Save();

            return OperationResult.Success();
        }
    }
}