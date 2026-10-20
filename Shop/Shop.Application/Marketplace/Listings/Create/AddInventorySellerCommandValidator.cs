using FluentValidation;
using Shop.Domain.Marketplace.Listings.Enums;
namespace Shop.Application.Marketplace.Listings.Create
{
    public class AddInventorySellerCommandValidator : AbstractValidator<AddInventorySellerCommand>
    {
        public AddInventorySellerCommandValidator()
        {
            RuleFor(x => x.SellerId).GreaterThan(0);
            RuleFor(x => x.BookEditionId).GreaterThan(0);
            RuleFor(x => x.Price).PrecisionScale(18, 2, true);
            RuleFor(x => x.ConditionDescription).MaximumLength(2000);
            RuleFor(x => x.ActualImageName).MaximumLength(120);
            RuleFor(x => x.ActualImageName).NotEmpty().When(x => x.Condition != BookCondition.New);

            RuleFor(x => x.Price).GreaterThan(0);
            RuleFor(x => x.Count).GreaterThanOrEqualTo(0);
            RuleFor(x => x.DiscountPercentage).InclusiveBetween(0, 99).When(x => x.DiscountPercentage.HasValue);
            RuleFor(x => x.Condition).IsInEnum();
            RuleFor(x => x.ConditionDescription).NotEmpty().MaximumLength(2000);
        }
    }
}
