using Common.Application;
using Shop.Domain.Marketplace.Sellers;
using Shop.Domain.Marketplace.Sellers.Repository;
using Shop.Domain.Marketplace.Sellers.Services;

namespace Shop.Application.Marketplace.Sellers.Create
{
    public class CreateSellerCommandHandler : IBaseCommandHandler<CreateSellerCommand>
    {
        private readonly ISellerRepository _sellerRepository;
        private readonly ISellerDomainService _sellerDomainService;

        public CreateSellerCommandHandler(ISellerRepository sellerRepository, ISellerDomainService sellerDomainService)
        {
            _sellerRepository = sellerRepository;
            _sellerDomainService = sellerDomainService;
        }

        public async Task<OperationResult> Handle(CreateSellerCommand request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var seller = new Seller(request.NationalCode, request.UserId, request.ShopName, _sellerDomainService);

            cancellationToken.ThrowIfCancellationRequested();
            _sellerRepository.Add(seller);

            cancellationToken.ThrowIfCancellationRequested();

            await _sellerRepository.Save(cancellationToken);

            return OperationResult.Success();
        }
    }
}