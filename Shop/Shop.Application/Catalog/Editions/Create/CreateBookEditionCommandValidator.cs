using Shop.Application.Catalog.Editions.Validation;
using FluentValidation;

namespace Shop.Application.Catalog.Editions.Create
{
    public class CreateBookEditionCommandValidator : AbstractValidator<CreateBookEditionCommand>
    {
        public CreateBookEditionCommandValidator()
        {
            RuleFor(x => x.PublicationYear).InclusiveBetween(1, 9999);
            RuleFor(x => x.EditionNumber).GreaterThan(0);
            RuleFor(x => x.PageCount).GreaterThan(0);
            RuleFor(x => x.Translator).NotEmpty()
                .Must(translator => translator == null || translator.Trim().Length <= 200)
                .WithMessage("نام مترجم نباید بیش از ۲۰۰ نویسه باشد")
                .When(x => x.Translator != null);
            RuleFor(x => x.BookId).GreaterThan(0);
            RuleFor(x => x.Publisher).NotEmpty()
                .Must(publisher => publisher == null || publisher.Trim().Length <= 200)
                .WithMessage("نام ناشر نباید بیش از ۲۰۰ نویسه باشد");
            RuleFor(x => x.Language).NotEmpty()
                .Must(language => language == null || language.Trim().Length <= 50)
                .WithMessage("زبان نباید بیش از ۵۰ نویسه باشد");
            RuleFor(x => x.Format).IsInEnum();
            RuleFor(x => x.Isbn).ValidIsbn();
        }
    }
}