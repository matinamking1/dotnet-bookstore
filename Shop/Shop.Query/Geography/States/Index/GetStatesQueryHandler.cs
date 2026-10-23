using Shop.Query.Geography.States.Shared.DTOs;
using Common.Query;
using Common.Query.Pagination;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Query.Shared;

namespace Shop.Query.Geography.States.Index
{
    public sealed class GetStatesQueryHandler : IQueryHandler<GetStatesQuery, PagedResult<StateDto>>
    {
        private readonly ShopContext _context;

        public GetStatesQueryHandler(ShopContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<StateDto>> Handle(GetStatesQuery request, CancellationToken cancellationToken)
        {
            var query = _context.States.AsQueryable();
            return await ReadPaging.Read(query.OrderBy(x => x.Id).Select(x => new StateDto(x.Id, x.Name)), request.Page,
                request.Take, cancellationToken);
        }
    }
}