using Shop.Query.Geography.States.Shared.DTOs;
using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Query.Shared;

namespace Shop.Query.Geography.States.Show
{
    public sealed class GetStateByIdQueryHandler : IQueryHandler<GetStateByIdQuery, StateDto?>
    {
        private readonly ShopContext _context;

        public GetStateByIdQueryHandler(ShopContext context)
        {
            _context = context;
        }

        public async Task<StateDto?> Handle(GetStateByIdQuery request, CancellationToken cancellationToken)
        {
            QueryInput.Id(request.Id);
            cancellationToken.ThrowIfCancellationRequested();
            return await _context.States.Where(x => x.Id == request.Id).Select(x => new StateDto(x.Id, x.Name))
                .SingleOrDefaultAsync(cancellationToken);
        }
    }
}