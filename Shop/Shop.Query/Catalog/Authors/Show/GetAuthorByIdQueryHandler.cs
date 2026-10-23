using Shop.Infrastructure.Persistence;
using Common.Query;
using Dapper;
using Shop.Infrastructure.Persistent.Dapper;
using Shop.Query.Catalog.Authors.Show.DTOs;
using Shop.Query.Shared;

namespace Shop.Query.Catalog.Authors.Show
{
    public class GetAuthorByIdQueryHandler : IQueryHandler<GetAuthorByIdQuery, AuthorDetailsDto?>
    {
        private readonly DapperContext _dapperContext;
        public GetAuthorByIdQueryHandler(DapperContext dapperContext) => _dapperContext = dapperContext;

        public async Task<AuthorDetailsDto?> Handle(GetAuthorByIdQuery request, CancellationToken cancellationToken)
        {
            QueryInput.Id(request.AuthorId);
            cancellationToken.ThrowIfCancellationRequested();
            var query = $"""
                         SELECT
                             a.Id,
                             a.Name,
                             a.Slug,
                             a.Biography,
                             COUNT(ba.BookId) AS BookCount
                         FROM {DatabaseTables.Authors.QualifiedName} AS a
                         LEFT JOIN {DatabaseTables.BookAuthors.QualifiedName} AS ba
                             ON ba.AuthorId = a.Id
                         WHERE a.Id = @AuthorId
                         GROUP BY
                             a.Id,
                             a.Name,
                             a.Slug,
                             a.Biography;
                         """;

            var command = new CommandDefinition(
                commandText: query,
                parameters: new { AuthorId = request.AuthorId },
                cancellationToken: cancellationToken
            );

            using var connection = _dapperContext.CreateConnection();

            return await connection
                .QuerySingleOrDefaultAsync<AuthorDetailsDto>(command);
        }
    }
}