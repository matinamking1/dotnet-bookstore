using FluentValidation;
using Shop.Domain.Marketplace.Listings.Enums;

namespace Shop.Application.Marketplace.Listings.Create
{
    public class CreateListingCommandValidator : AbstractValidator<CreateListingCommand>
    {
        public CreateListingCommandValidator()
        {
            RuleFor(x => x.SellerId).GreaterThan(0);
            RuleFor(x => x.BookEditionId).GreaterThan(0);
            RuleFor(x => x.Price).PrecisionScale(18, 2, true);
            RuleFor(x => x.ConditionDescription).Must(value => value == null || value.Trim().Length <= 2000)
                .WithMessage("حداکثر طول توضیح وضعیت ۲۰۰۰ نویسه است");
            RuleFor(x => x.ActualImageName).Must(value => value == null || value.Trim().Length <= 120)
                .WithMessage("حداکثر طول نام تصویر ۱۲۰ نویسه است");
            RuleFor(x => x.ActualImageName).NotEmpty().When(x => x.ActualImageName != null || x.Condition != BookCondition.New);

            RuleFor(x => x.Price).GreaterThan(0);
            RuleFor(x => x.Count).GreaterThanOrEqualTo(0);
            RuleFor(x => x.DiscountPercentage).InclusiveBetween(0, 99).When(x => x.DiscountPercentage.HasValue);
            RuleFor(x => x.Condition).IsInEnum();
            RuleFor(x => x.ConditionDescription).NotEmpty();
            RuleFor(x => x.Price)
                .Must((command, price) => decimal.Round(price * (100 - (command.DiscountPercentage ?? 0)) / 100m,
                    2, MidpointRounding.AwayFromZero) > 0)
                .When(x => x.Price > 0 && x.Price <= 9999999999999999.99m &&
                           (!x.DiscountPercentage.HasValue || x.DiscountPercentage.Value is >= 0 and <= 99))
                .WithMessage("قیمت پس از تخفیف باید مثبت باشد");
        }
    }
}