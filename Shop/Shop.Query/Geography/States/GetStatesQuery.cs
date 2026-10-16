using Common.Query;
using Common.Query.Pagination;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Query.Security;
using Shop.Query.Shared;

namespace Shop.Query.Geography.States
{
    public sealed record StateDto(long Id,string Name);
    public sealed record GetStatesQuery(int Page=1,int Take=20) : IQuery<PagedResult<StateDto>>;
    public sealed record GetStateByIdQuery(long Id) : IQuery<StateDto?>;
    public sealed class GetStatesQueryHandler : IQueryHandler<GetStatesQuery, PagedResult<StateDto>>
    {
        private readonly ShopContext _context;
        private readonly QueryAccess _access;
        
        public GetStatesQueryHandler(ShopContext context, QueryAccess access) { _context = context; _access = access; }
        public async Task<PagedResult<StateDto>> Handle(GetStatesQuery request, CancellationToken cancellationToken)
        {
            var query=_context.States.AsQueryable();
            return await ReadPaging.Read(query.OrderBy(x => x.Id).Select(x => new StateDto(x.Id,x.Name)),request.Page,request.Take,cancellationToken);
        }
    }
    public sealed class GetStateByIdQueryHandler : IQueryHandler<GetStateByIdQuery, StateDto?>
    {
        private readonly ShopContext _context;
        private readonly QueryAccess _access;
        
        public GetStateByIdQueryHandler(ShopContext context, QueryAccess access) { _context = context; _access = access; }
        public async Task<StateDto?> Handle(GetStateByIdQuery request, CancellationToken cancellationToken)
        {
            QueryInput.Id(request.Id); cancellationToken.ThrowIfCancellationRequested();
            return await _context.States.Where(x => x.Id==request.Id).Select(x => new StateDto(x.Id,x.Name)).SingleOrDefaultAsync(cancellationToken);
        }
    }
}
