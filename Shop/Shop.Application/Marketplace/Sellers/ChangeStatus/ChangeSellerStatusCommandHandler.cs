using Common.Application;
using Shop.Domain.Marketplace.Sellers.Repository;

namespace Shop.Application.Marketplace.Sellers.ChangeStatus
{
    public class ChangeSellerStatusCommandHandler : IBaseCommandHandler<ChangeSellerStatusCommand>
    {
        private readonly ISellerRepository _sellers;
        public ChangeSellerStatusCommandHandler(ISellerRepository sellers) => _sellers = sellers;

        public async Task<OperationResult> Handle(ChangeSellerStatusCommand request,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var seller = await _sellers.GetTracking(request.SellerId, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            if (seller == null) return OperationResult.NotFound();
            seller.ChangeStatus(request.Status);
            cancellationToken.ThrowIfCancellationRequested();
            await _sellers.Save(cancellationToken);
            return OperationResult.Success();
        }
    }
}