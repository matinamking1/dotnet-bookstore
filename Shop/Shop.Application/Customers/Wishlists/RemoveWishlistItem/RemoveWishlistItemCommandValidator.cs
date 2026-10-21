using FluentValidation;

namespace Shop.Application.Customers.Wishlists.RemoveWishlistItem
{
    public class RemoveWishlistItemCommandValidator : AbstractValidator<RemoveWishlistItemCommand>
    {
        public RemoveWishlistItemCommandValidator()
        {
            RuleFor(x => x.UserId).GreaterThan(0);
            RuleFor(x => x.ItemId).GreaterThan(0);
        }
    }
}