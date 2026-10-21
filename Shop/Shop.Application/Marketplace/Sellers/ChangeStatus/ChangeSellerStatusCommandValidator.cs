using FluentValidation;

namespace Shop.Application.Marketplace.Sellers.ChangeStatus
{
    public class ChangeSellerStatusCommandValidator : AbstractValidator<ChangeSellerStatusCommand>
    {
        public ChangeSellerStatusCommandValidator()
        {
            RuleFor(x => x.SellerId).GreaterThan(0);
            RuleFor(x => x.Status).IsInEnum();
        }
    }
}