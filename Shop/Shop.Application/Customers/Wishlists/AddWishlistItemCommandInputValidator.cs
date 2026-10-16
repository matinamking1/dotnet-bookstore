using FluentValidation;

namespace Shop.Application.Customers.Wishlists
{
    public class AddWishlistItemCommandInputValidator : AbstractValidator<AddWishlistItemCommand>
    {
        public AddWishlistItemCommandInputValidator()
        {
            RuleFor(x => x.UserId).GreaterThan(0);
            RuleFor(x => x.BookId).GreaterThan(0);
            RuleFor(x => x.BookEditionId).GreaterThan(0).When(x => x.BookEditionId.HasValue);
            RuleFor(x => x.MaximumPrice).GreaterThan(0).PrecisionScale(18, 2, true).When(x => x.MaximumPrice.HasValue);
            RuleFor(x => x.WorstAcceptableCondition).IsInEnum().When(x => x.WorstAcceptableCondition.HasValue);
        }
    }
}
