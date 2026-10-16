using Common.Query;
using Common.Query.Pagination;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Query.Security;
using Shop.Query.Shared;

namespace Shop.Query.Customers.Users
{
    public sealed record GetUserProfileQuery(long UserId) : IQuery<UserProfileDto?>;
    public sealed class UserProfileDto
    {
        public long Id { get; set; }
        public string? Name { get; set; }
        public string? Family { get; set; }
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string AvatarName { get; set; } = string.Empty;
        public Shop.Domain.Customers.Users.Enums.Gender Gender { get; set; }
        public List<UserAddressDto> Addresses { get; set; } = new();
        public List<long> RoleIds { get; set; } = new();
    }
    public sealed record UserAddressDto(long Id,long CityId,string PostalCode,string PostalAddress,string PhoneNumber,string Name,string Family,string NationalCode,bool ActiveAddress);
    public sealed class GetUserProfileQueryHandler : IQueryHandler<GetUserProfileQuery,UserProfileDto?>
    {
        private readonly ShopContext _context; private readonly QueryAccess _access;
        public GetUserProfileQueryHandler(ShopContext context,QueryAccess access) { _context=context; _access=access; }
        public Task<UserProfileDto?> Handle(GetUserProfileQuery request,CancellationToken cancellationToken)
        {
            _access.RequireUser(request.UserId); cancellationToken.ThrowIfCancellationRequested();
            return _context.Users.AsSplitQuery().Where(x => x.Id==request.UserId).Select(x => new UserProfileDto
            {
                Id=x.Id,Name=x.Name,Family=x.Family,Email=x.Email,PhoneNumber=x.PhoneNumber,AvatarName=x.AvatarName,Gender=x.Gender,
                RoleIds=x.Roles.OrderBy(r => r.RoleId).Select(r => r.RoleId).ToList(),
                Addresses=x.Addresses.OrderBy(a => a.Id).Select(a => new UserAddressDto(a.Id,a.CityId,a.PostalCode,a.PostalAddress,a.PhoneNumber,a.Name,a.Family,a.NationalCode,a.ActiveAddress)).ToList()
            }).SingleOrDefaultAsync(cancellationToken);
        }
    }

}
