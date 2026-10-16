using FluentValidation;
namespace Shop.Application.Sellers.AddInventory
{
    public class AddInventorySellerCommandValidator : AbstractValidator<AddInventorySellerCommand>
    {
        public AddInventorySellerCommandValidator()
        {
            RuleFor(x => x.Price).GreaterThan(0);
            RuleFor(x => x.Count).GreaterThanOrEqualTo(0);
            RuleFor(x => x.DiscountPercentage).InclusiveBetween(0, 99).When(x => x.DiscountPercentage.HasValue);
            RuleFor(x => x.Condition).IsInEnum();
            RuleFor(x => x.ConditionDescription).NotEmpty().MaximumLength(2000);
        }
    }
}
