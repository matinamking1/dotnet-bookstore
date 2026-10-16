using Common.Query;
using Common.Query.Pagination;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Query.Security;
using Shop.Query.Shared;

namespace Shop.Query.Catalog.Editions
{
    public sealed record BookEditionDto(long Id,long BookId,string? Isbn,string Publisher,string? Translator,string Language,int PublicationYear,int EditionNumber,int PageCount,Shop.Domain.Catalog.Editions.Enums.BookFormat Format);
    public sealed record GetBookEditionsQuery(long BookId,int Page=1,int Take=20) : IQuery<PagedResult<BookEditionDto>>;
    public sealed record GetBookEditionByIdQuery(long EditionId) : IQuery<BookEditionDto?>;
    internal static class EditionRead
    {
        public static IQueryable<BookEditionDto> Query(ShopContext context,long? bookId=null,long? editionId=null)
        {
            var query=context.BookEditions.AsQueryable();
            if (bookId.HasValue) query=query.Where(x => x.BookId==bookId);
            if (editionId.HasValue) query=query.Where(x => x.Id==editionId);
            return query.OrderBy(x => x.Id).Select(x => new BookEditionDto(x.Id,x.BookId,x.Isbn,x.Publisher,x.Translator,x.Language,x.PublicationYear,x.EditionNumber,x.PageCount,x.Format));
        }
    }
    public sealed class GetBookEditionsQueryHandler : IQueryHandler<GetBookEditionsQuery, PagedResult<BookEditionDto>>
    {
        private readonly ShopContext _context;
        private readonly QueryAccess _access;
        
        public GetBookEditionsQueryHandler(ShopContext context, QueryAccess access) { _context = context; _access = access; }
        public async Task<PagedResult<BookEditionDto>> Handle(GetBookEditionsQuery request, CancellationToken cancellationToken)
        {
            QueryInput.Id(request.BookId);
            return await ReadPaging.Read(EditionRead.Query(_context,bookId:request.BookId),request.Page,request.Take,cancellationToken);
        }
    }
    public sealed class GetBookEditionByIdQueryHandler : IQueryHandler<GetBookEditionByIdQuery, BookEditionDto?>
    {
        private readonly ShopContext _context;
        private readonly QueryAccess _access;
        
        public GetBookEditionByIdQueryHandler(ShopContext context, QueryAccess access) { _context = context; _access = access; }
        public async Task<BookEditionDto?> Handle(GetBookEditionByIdQuery request, CancellationToken cancellationToken)
        {
            QueryInput.Id(request.EditionId); cancellationToken.ThrowIfCancellationRequested();
            return await EditionRead.Query(_context,editionId:request.EditionId).SingleOrDefaultAsync(cancellationToken);
        }
    }
}
