using FluentValidation;

namespace Shop.Application.Customers.Users.RemoveAddress
{
    public class RemoveUserAddressCommandValidator : AbstractValidator<RemoveUserAddressCommand>
    {
        public RemoveUserAddressCommandValidator()
        {
            RuleFor(x => x.UserId).GreaterThan(0);
            RuleFor(x => x.GeneralInformationId).GreaterThan(0);
        }
    }
}