using Common.Application.Validation;
using FluentValidation;

namespace Shop.Application.Identity.Roles.Edit
{
    public class EditRoleCommandValidator : AbstractValidator<EditRoleCommand>
    {
        public EditRoleCommandValidator()
        {
            RuleFor(x => x.RoleId).GreaterThan(0);
            RuleFor(x => x.Title).Must(title => title == null || title.Trim().Length <= 60)
                .WithMessage("حداکثر طول عنوان نقش ۶۰ نویسه است");

            RuleFor(x => x.Title)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.RequiredField("عنوان"));

            RuleFor(x => x.Permission)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.RequiredField("دسترسی"));

            RuleForEach(x => x.Permission).IsInEnum();
            RuleFor(x => x.Permission)
                .Must(permissions => permissions == null || permissions.Distinct().Count() == permissions.Count)
                .WithMessage("دسترسی تکراری است");
        }
    }
}