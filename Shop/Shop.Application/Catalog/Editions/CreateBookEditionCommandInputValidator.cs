using FluentValidation;

namespace Shop.Application.Catalog.Editions
{
    public class CreateBookEditionCommandInputValidator : AbstractValidator<CreateBookEditionCommand>
    {
        public CreateBookEditionCommandInputValidator()
        {
            RuleFor(x => x.PublicationYear).InclusiveBetween(1, 9999);
            RuleFor(x => x.EditionNumber).GreaterThan(0);
            RuleFor(x => x.PageCount).GreaterThan(0);
            RuleFor(x => x.Translator).MaximumLength(200);
            RuleFor(x => x.BookId).GreaterThan(0);
            RuleFor(x => x.Publisher).NotEmpty().MaximumLength(200);
            RuleFor(x => x.Language).NotEmpty().MaximumLength(50);
            RuleFor(x => x.Format).IsInEnum();
        }
    }
}
