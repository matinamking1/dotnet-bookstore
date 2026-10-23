using Shop.Query.Catalog.Editions.Shared;
using Shop.Query.Catalog.Editions.Shared.DTOs;
using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Query.Shared;

namespace Shop.Query.Catalog.Editions.Show
{
    public sealed class GetBookEditionByIdQueryHandler : IQueryHandler<GetBookEditionByIdQuery, BookEditionDto?>
    {
        private readonly ShopContext _context;


        public GetBookEditionByIdQueryHandler(ShopContext context)
        {
            _context = context;
        }

        public async Task<BookEditionDto?> Handle(GetBookEditionByIdQuery request, CancellationToken cancellationToken)
        {
            QueryInput.Id(request.EditionId);
            cancellationToken.ThrowIfCancellationRequested();
            return await EditionRead.Query(_context, editionId: request.EditionId)
                .SingleOrDefaultAsync(cancellationToken);
        }
    }
}