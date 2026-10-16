using Common.Query;
using Common.Query.Pagination;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Query.Security;
using Shop.Query.Shared;

namespace Shop.Query.Customers.Users
{
    public sealed record GetUsersQuery(int Page=1,int Take=20,string? Text=null) : IQuery<PagedResult<UserSummaryDto>>;
    public sealed record UserSummaryDto(long Id,string? Name,string? Family,string Email,string? PhoneNumber);
    public sealed class GetUsersQueryHandler : IQueryHandler<GetUsersQuery,PagedResult<UserSummaryDto>>
    {
        private readonly ShopContext _context; private readonly QueryAccess _access;
        public GetUsersQueryHandler(ShopContext context,QueryAccess access) { _context=context; _access=access; }
        public Task<PagedResult<UserSummaryDto>> Handle(GetUsersQuery request,CancellationToken cancellationToken)
        {
            _access.RequireAdministrator(); QueryInput.Text(request.Text);
            var query=_context.Users.AsQueryable();
            if (!string.IsNullOrWhiteSpace(request.Text)) query=query.Where(x => x.Email.Contains(request.Text) || (x.Name!=null && x.Name.Contains(request.Text)) || (x.Family!=null && x.Family.Contains(request.Text)));
            return ReadPaging.Read(query.OrderBy(x => x.Id).Select(x => new UserSummaryDto(x.Id,x.Name,x.Family,x.Email,x.PhoneNumber)),request.Page,request.Take,cancellationToken);
        }
    }

}
