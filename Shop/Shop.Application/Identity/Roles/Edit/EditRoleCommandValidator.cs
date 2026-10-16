using Common.Application.Validation;
using FluentValidation;

namespace Shop.Application.Identity.Roles.Edit
{
    public class EditRoleCommandValidator : AbstractValidator<EditRoleCommand>
    {
        public EditRoleCommandValidator()
        {
            RuleFor(x => x.RoleId).GreaterThan(0);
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