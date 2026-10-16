using Common.Query;
using Common.Query.Pagination;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Query.Security;
using Shop.Query.Shared;

namespace Shop.Query.Catalog.Books
{
    public sealed record GetBookByIdQuery(long BookId) : IQuery<BookDetailsDto?>;
    public sealed class BookDetailsDto
    {
        public long Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageName { get; set; } = string.Empty;
        public long CategoryId { get; set; }
        public long SubCategoryId { get; set; }
        public long SecondarySubCategoryId { get; set; }
        public SeoDataDto SeoData { get; set; } = new();
        public List<string> Authors { get; set; } = new();
        public List<BookImageDto> Images { get; set; } = new();
        public List<BookSpecificationDto> Specifications { get; set; } = new();
    }
    public sealed record BookImageDto(long Id, string ImageName, int Sequence);
    public sealed record BookSpecificationDto(string Key, string Value);
    public sealed class GetBookByIdQueryHandler : IQueryHandler<GetBookByIdQuery, BookDetailsDto?>
    {
        private readonly ShopContext _context;
        private readonly QueryAccess _access;
        
        public GetBookByIdQueryHandler(ShopContext context, QueryAccess access) { _context = context; _access = access; }
        public async Task<BookDetailsDto?> Handle(GetBookByIdQuery request, CancellationToken cancellationToken)
        {
            QueryInput.Id(request.BookId); cancellationToken.ThrowIfCancellationRequested();
            return await _context.Books.AsSplitQuery().Where(x => x.Id == request.BookId).Select(x => new BookDetailsDto
            {
                Id=x.Id, Title=x.Title, Slug=x.Slug, Description=x.Description, ImageName=x.ImageName,
                CategoryId=x.CategoryId, SubCategoryId=x.SubCategoryId, SecondarySubCategoryId=x.SecondarySubCategoryId,
                SeoData=new SeoDataDto { MetaTitle=x.SeoData.MetaTitle, MetaDescription=x.SeoData.MetaDescription,
                    MetaKeyWords=x.SeoData.MetaKeyWords, IndexPage=x.SeoData.IndexPage, Canonical=x.SeoData.Canonical, Schema=x.SeoData.Schema },
                Authors=x.Authors.OrderBy(a => a.Name).Select(a => a.Name).ToList(),
                Images=x.ProductImages.OrderBy(i => i.Sequence).ThenBy(i => i.Id).Select(i => new BookImageDto(i.Id,i.ImageName,i.Sequence)).ToList(),
                Specifications=x.ProductSpecifications.OrderBy(s => s.Key).Select(s => new BookSpecificationDto(s.Key,s.Value)).ToList()
            }).SingleOrDefaultAsync(cancellationToken);
        }
    }
}
