using Shop.Query.Customers.Users.Show.DTOs;
using Common.Query;

namespace Shop.Query.Customers.Users.Show
{
    public sealed record GetUserProfileQuery(long UserId) : IQuery<UserProfileDto?>;
}