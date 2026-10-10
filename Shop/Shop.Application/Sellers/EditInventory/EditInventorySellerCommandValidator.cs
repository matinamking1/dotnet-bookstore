using FluentValidation;

namespace Shop.Application.Sellers.EditInventory
{
    public class EditInventorySellerCommandValidator : AbstractValidator<EditInventorySellerCommand>
    {
        public EditInventorySellerCommandValidator()
        {
            RuleFor(x => x.Price)
                .GreaterThanOrEqualTo(0)
                .WithMessage("باید بزرگتر از 0 باشد");

            RuleFor(x => x.Count)
                .GreaterThanOrEqualTo(0)
                .WithMessage("باید بزرگتر از 0 باشد");

            RuleFor(x => x.Count)
                .Null()
                .GreaterThanOrEqualTo(0)
                .WithMessage("باید بزرگتر از 0 باشد");
        }
    }
}