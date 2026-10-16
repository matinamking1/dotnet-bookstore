using Common.Application.Validation;
using FluentValidation;

namespace Shop.Application.Identity.Roles.Create
{
    public class CreateRoleCommandValidator : AbstractValidator<CreateRoleCommand>
    {
        public CreateRoleCommandValidator()
        {
            RuleFor(x => x.Title).MaximumLength(60);

            RuleFor(x => x.Title)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.RequiredField("عنوان"));

            RuleFor(x => x.Permission)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.RequiredField("دسترسی"));
        }
    }
}