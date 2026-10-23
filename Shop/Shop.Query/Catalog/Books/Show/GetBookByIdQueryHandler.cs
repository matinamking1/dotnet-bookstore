using Common.Query;
using Dapper;
using Shop.Infrastructure.Persistence;
using Shop.Infrastructure.Persistent.Dapper;
using Shop.Query.Catalog.Books.Show.DTOs;
using Shop.Query.Shared;

namespace Shop.Query.Catalog.Books.Show
{
    public sealed class GetBookByIdQueryHandler : IQueryHandler<GetBookByIdQuery, BookDetailsDto?>
    {
        private readonly DapperContext _dapperContext;

        public GetBookByIdQueryHandler(DapperContext dapperContext) => _dapperContext = dapperContext;

        public async Task<BookDetailsDto?> Handle(GetBookByIdQuery request, CancellationToken cancellationToken)
        {
            QueryInput.Id(request.BookId);
            cancellationToken.ThrowIfCancellationRequested();

            var query = $"""
                         SELECT
                             b.Id,
                             b.Title,
                             b.Slug,
                             b.Description,
                             b.ImageName,
                             b.CategoryId,
                             b.SubCategoryId,
                             b.SecondarySubCategoryId,
                             b.SeoData_MetaTitle AS MetaTitle,
                             b.SeoData_MetaDescription AS MetaDescription,
                             b.SeoData_MetaKeyWords AS MetaKeyWords,
                             b.SeoData_IndexPage AS IndexPage,
                             b.SeoData_Canonical AS Canonical,
                             b.SeoData_Schema AS [Schema]
                         FROM {DatabaseTables.Books.QualifiedName} AS b
                         WHERE b.Id = @BookId;

                         SELECT
                             a.Id,
                             a.Name,
                             a.Slug
                         FROM {DatabaseTables.Authors.QualifiedName} AS a
                         INNER JOIN {DatabaseTables.BookAuthors.QualifiedName} AS ba
                             ON ba.AuthorId = a.Id
                         WHERE ba.BookId = @BookId
                         ORDER BY a.Name, a.Id;

                         SELECT
                             i.Id,
                             i.ImageName,
                             i.Sequence
                         FROM {DatabaseTables.BookImages.QualifiedName} AS i
                         WHERE i.BookId = @BookId
                         ORDER BY i.Sequence, i.Id;

                         SELECT
                             s.[Key],
                             s.[Value]
                         FROM {DatabaseTables.BookSpecifications.QualifiedName} AS s
                         WHERE s.BookId = @BookId
                         ORDER BY s.[Key];
                         """;

            var command = new CommandDefinition(
                commandText: query,
                parameters: new { BookId = request.BookId },
                cancellationToken: cancellationToken
            );

            using var connection = _dapperContext.CreateConnection();

            using var results = await connection.QueryMultipleAsync(command);

            var row = await results.ReadSingleOrDefaultAsync<BookRow>();

            if (row == null) return null;

            return new BookDetailsDto
            {
                Id = row.Id,
                Title = row.Title,
                Slug = row.Slug,
                Description = row.Description,
                ImageName = row.ImageName,
                CategoryId = row.CategoryId,
                SubCategoryId = row.SubCategoryId,
                SecondarySubCategoryId = row.SecondarySubCategoryId,
                SeoData = new SeoDataDto
                {
                    MetaTitle = row.MetaTitle,
                    MetaDescription = row.MetaDescription,
                    MetaKeyWords = row.MetaKeyWords,
                    IndexPage = row.IndexPage,
                    Canonical = row.Canonical,
                    Schema = row.Schema
                },
                Authors = (await results.ReadAsync<BookAuthorDto>()).ToList(),
                Images = (await results.ReadAsync<BookImageDto>()).ToList(),
                Specifications = (await results.ReadAsync<BookSpecificationDto>()).ToList()
            };
        }

        private sealed record BookRow(
            long Id,
            string Title,
            string Slug,
            string Description,
            string ImageName,
            long CategoryId,
            long SubCategoryId,
            long SecondarySubCategoryId,
            string MetaTitle,
            string MetaDescription,
            string MetaKeyWords,
            bool IndexPage,
            string Canonical,
            string Schema);
    }
}