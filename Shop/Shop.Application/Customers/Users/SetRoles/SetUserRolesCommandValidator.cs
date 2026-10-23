using FluentValidation;
namespace Shop.Application.Customers.Users.SetRoles
{
    public sealed class SetUserRolesCommandValidator : AbstractValidator<SetUserRolesCommand>
    {
        public SetUserRolesCommandValidator()
        {
            RuleFor(x => x.UserId).GreaterThan(0);
            RuleFor(x => x.RoleIds).Cascade(CascadeMode.Stop).NotNull()
                .Must(ids => ids.Count <= 50 && ids.Distinct().Count() == ids.Count);
            RuleForEach(x => x.RoleIds).GreaterThan(0);
        }
    }
}
