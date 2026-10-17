using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Query.Shared;

namespace Shop.Query.Catalog.Authors
{
    public record GetAuthorByIdQuery(long AuthorId) : IQuery<AuthorDetailsDto?>;
    public record AuthorDetailsDto(long Id, string Name, string Slug, string? Biography, int BookCount);

    public class GetAuthorByIdQueryHandler : IQueryHandler<GetAuthorByIdQuery, AuthorDetailsDto?>
    {
        private readonly ShopContext _context;
        public GetAuthorByIdQueryHandler(ShopContext context) => _context = context;

        public Task<AuthorDetailsDto?> Handle(GetAuthorByIdQuery request, CancellationToken cancellationToken)
        {
            QueryInput.Id(request.AuthorId);
            cancellationToken.ThrowIfCancellationRequested();
            return _context.Authors.Where(x => x.Id == request.AuthorId)
                .Select(x => new AuthorDetailsDto(x.Id, x.Name, x.Slug.Value, x.Biography,
                    _context.Books.Count(b => b.Authors.Any(link => link.AuthorId == x.Id))))
                .SingleOrDefaultAsync(cancellationToken);
        }
    }
}
