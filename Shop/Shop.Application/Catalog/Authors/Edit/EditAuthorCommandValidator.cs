using Shop.Application.Shared.Validation;
using Common.Application;
using FluentValidation;
using Shop.Domain.Catalog.Authors.Repository;
using Shop.Domain.Catalog.Authors.Services;

namespace Shop.Application.Catalog.Authors.Edit
{
    public class EditAuthorCommandValidator : AbstractValidator<EditAuthorCommand>
    {
        public EditAuthorCommandValidator()
        {
            RuleFor(x => x.AuthorId).GreaterThan(0);
            RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
            RuleFor(x => x.Slug).ValidSlug();
            RuleFor(x => x.Biography).NotEmpty().MaximumLength(20000).When(x => x.Biography != null);
        }
    }
}
