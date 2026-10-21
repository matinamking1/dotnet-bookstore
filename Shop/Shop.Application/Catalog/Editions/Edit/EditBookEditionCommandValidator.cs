using FluentValidation;

namespace Shop.Application.Catalog.Editions.Edit
{
    public class EditBookEditionCommandValidator : AbstractValidator<EditBookEditionCommand>
    {
        public EditBookEditionCommandValidator()
        {
            RuleFor(x => x.PublicationYear).InclusiveBetween(1, 9999);
            RuleFor(x => x.EditionNumber).GreaterThan(0);
            RuleFor(x => x.PageCount).GreaterThan(0);
            RuleFor(x => x.Translator).MaximumLength(200);
            RuleFor(x => x.Id).GreaterThan(0);
            RuleFor(x => x.Publisher).NotEmpty().MaximumLength(200);
            RuleFor(x => x.Language).NotEmpty().MaximumLength(50);
            RuleFor(x => x.Format).IsInEnum();
        }
    }
}