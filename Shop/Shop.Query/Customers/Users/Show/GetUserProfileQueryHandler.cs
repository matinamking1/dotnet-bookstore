using Shop.Query.Customers.Users.Show.DTOs;
using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Query.Security;

namespace Shop.Query.Customers.Users.Show
{
    public sealed class GetUserProfileQueryHandler : IQueryHandler<GetUserProfileQuery, UserProfileDto?>
    {
        private readonly ShopContext _context;
        private readonly QueryAccess _access;

        public GetUserProfileQueryHandler(ShopContext context, QueryAccess access)
        {
            _context = context;
            _access = access;
        }

        public Task<UserProfileDto?> Handle(GetUserProfileQuery request, CancellationToken cancellationToken)
        {
            _access.RequireUser(request.UserId, Shop.Domain.Identity.Roles.Enums.Permission.ManageUsers);
            cancellationToken.ThrowIfCancellationRequested();
            return _context.Users.AsSplitQuery().Where(x => x.Id == request.UserId).Select(x => new UserProfileDto
            {
                Id = x.Id,
                Name = x.Name,
                Family = x.Family,
                Email = x.Email,
                PhoneNumber = x.PhoneNumber,
                AvatarName = x.AvatarName,
                Gender = x.Gender,
                RoleIds = x.Roles.OrderBy(r => r.RoleId).Select(r => r.RoleId).ToList(),
                Addresses = x.Addresses.OrderBy(a => a.Id).Select(a => new UserAddressDto(a.Id, a.CityId, a.PostalCode,
                    a.PostalAddress, a.PhoneNumber, a.Name, a.Family, a.NationalCode, a.ActiveAddress)).ToList()
            }).SingleOrDefaultAsync(cancellationToken);
        }
    }
}