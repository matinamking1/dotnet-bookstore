using FluentValidation;

namespace Shop.Application.Catalog.Books.RemoveImage
{
    public class RemoveBookImageCommandValidator : AbstractValidator<RemoveBookImageCommand>
    {
        public RemoveBookImageCommandValidator()
        {
            RuleFor(x => x.BookId).GreaterThan(0);
            RuleFor(x => x.BookImageId).GreaterThan(0);
        }
    }
}