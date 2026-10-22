using FluentValidation;
using Shop.Application.Customers.Users.Validation;
using Common.Application.Validation;

namespace Shop.Application.Customers.Users.Edit
{
    public class EditUserCommandValidator : AbstractValidator<EditUserCommand>
    {
        public EditUserCommandValidator(Common.Application.Files.IFileContentValidator fileContentValidator)
        {
            RuleFor(x => x.UserId).GreaterThan(0);
            RuleFor(x => x.Name).NotEmpty()
                .Must(value => value == null || value.Trim().Length <= 80)
                .WithMessage("نام نباید بیش از ۸۰ نویسه باشد");
            RuleFor(x => x.Family).NotEmpty()
                .Must(value => value == null || value.Trim().Length <= 80)
                .WithMessage("نام خانوادگی نباید بیش از ۸۰ نویسه باشد");
            RuleFor(x => x.PhoneNumber).NotEmpty().ValidUserPhone();
            RuleFor(x => x.Gender).IsInEnum();
            RuleFor(x => x.Email).NotEmpty().ValidUserEmail();
            RuleFor(x => x.AvatarName).ValidImageFile(fileContentValidator);
        }
    }
}
