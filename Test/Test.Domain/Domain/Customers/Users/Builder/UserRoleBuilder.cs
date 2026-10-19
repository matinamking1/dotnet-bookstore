using Shop.Domain.Customers.Users;

namespace Test.Domain.Domain.Customers.Users.Builder
{
    internal sealed class UserRoleBuilder
    {
        private long _roleId = 1;

        public UserRoleBuilder SetRoleId(long roleId)
        {
            _roleId = roleId;
            return this;
        }

        public UserRole Build()
        {
            return new UserRole(_roleId);
        }
    }
}