using Common.Application;
using FluentValidation;
using Shop.Domain.Marketplace.Sellers.Enums;
using Shop.Domain.Marketplace.Sellers.Repository;

namespace Shop.Application.Marketplace.Sellers.ChangeStatus
{
    // Administrative command: the host must authorize the caller before dispatching it.
    public record ChangeSellerStatusCommand(long SellerId, SellerStatus Status) : IBaseCommand;

    public class ChangeSellerStatusCommandValidator : AbstractValidator<ChangeSellerStatusCommand>
    {
        public ChangeSellerStatusCommandValidator()
        {
            RuleFor(x => x.SellerId).GreaterThan(0);
            RuleFor(x => x.Status).IsInEnum();
        }
    }

    public class ChangeSellerStatusCommandHandler : IBaseCommandHandler<ChangeSellerStatusCommand>
    {
        private readonly ISellerRepository _sellers;
        public ChangeSellerStatusCommandHandler(ISellerRepository sellers) => _sellers = sellers;

        public async Task<OperationResult> Handle(ChangeSellerStatusCommand request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var seller = await _sellers.GetTracking(request.SellerId, cancellationToken);
            if (seller == null) return OperationResult.NotFound();
            seller.ChangeStatus(request.Status);
            cancellationToken.ThrowIfCancellationRequested();
            await _sellers.Save(cancellationToken);
            return OperationResult.Success();
        }
    }
}
