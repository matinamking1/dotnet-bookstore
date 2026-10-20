using FluentValidation;

namespace Shop.Application.Customers.Wishlists
{
    public class RemoveWishlistItemCommandInputValidator : AbstractValidator<RemoveWishlistItemCommand>
    {
        public RemoveWishlistItemCommandInputValidator()
        {
            RuleFor(x => x.UserId).GreaterThan(0);
            RuleFor(x => x.ItemId).GreaterThan(0);
        }
    }
}
