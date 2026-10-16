using FluentValidation;

namespace Shop.Application.Customers.Users.RemoveAddress
{
    public class RemoveAddressUserCommandInputValidator : AbstractValidator<RemoveAddressUserCommand>
    {
        public RemoveAddressUserCommandInputValidator()
        {
            RuleFor(x => x.UserId).GreaterThan(0);
            RuleFor(x => x.GeneralInformationId).GreaterThan(0);
        }
    }
}
