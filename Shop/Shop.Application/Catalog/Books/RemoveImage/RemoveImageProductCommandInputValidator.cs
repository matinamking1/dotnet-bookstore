using FluentValidation;

namespace Shop.Application.Catalog.Books.RemoveImage
{
    public class RemoveImageProductCommandInputValidator : AbstractValidator<RemoveImageProductCommand>
    {
        public RemoveImageProductCommandInputValidator()
        {
            RuleFor(x => x.BookId).GreaterThan(0);
            RuleFor(x => x.BookImageId).GreaterThan(0);
        }
    }
}
